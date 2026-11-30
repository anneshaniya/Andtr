using ANDtr.Web.Models;
using ANDtr.Web.Services;
using ANDtr.Web.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace ANDtr.Tests;
public class FeatureTests
{
    [Theory]
    [InlineData("battery", 1)] [InlineData("PACEMAKER", 1)] [InlineData("N2", 1)]
    [InlineData("nothing", 0)] [InlineData("' OR 1=1 --", 0)]
    public async Task KeywordSearchMatchesContentWithoutSqlInjection(string term, int expected)
    {
        await using var s = await Scenario.CreateAsync();
        Assert.Equal(expected, (await s.Search.SearchAsync(new() { Keyword = term })).Total);
    }
    [Fact] public async Task NoticeDetailsContainsRelatedInformation()
    {
        await using var s = await Scenario.CreateAsync(); var n = await s.Search.DetailsAsync(1);
        Assert.Equal("A Maker", n!.Manufacturer.Name); Assert.Equal("Pacemaker", n.EquipmentType.Name);
        Assert.Null(await s.Search.DetailsAsync(999));
    }
    [Fact] public async Task FiltersCombineAndSortBySeverityAndDate()
    {
        await using var s = await Scenario.CreateAsync();
        var f = await s.Search.SearchAsync(new() { ManufacturerId = 1, EquipmentTypeId = 1, Severity = Severity.High, From = new(2026, 1, 1), To = new(2026, 1, 1) });
        Assert.Single(f.Results); Assert.Equal(1, f.Results[0].Id);
        Assert.Equal(2, (await s.Search.SearchAsync(new() { Sort = "severity" })).Results[0].Id);
        Assert.Equal(1, (await s.Search.SearchAsync(new() { Sort = "oldest" })).Results[0].Id);
    }
    [Fact] public async Task ReviewPersistsAndReopensWithGroupsPriorityAndAnalysis()
    {
        await using var s = await Scenario.CreateAsync();
        var review = await s.Reviews.CreateAsync("employee", new() { Title = "Risk review", Description = "Purpose" });
        Assert.True(await s.Reviews.AddAsync(review.Id, "employee", [1, 2, 1]));
        var row = review.Notices.First();
        Assert.True(await s.Reviews.SaveAnalysisAsync(row.Id, "employee", new() { GroupName = "Battery", Priority = Priority.High, EmployeeNote = "Comment", AnalysisFinding = "Finding" }));
        Assert.True(await s.Reviews.UpdateAsync(review.Id, "employee", new() { Title = "Updated", Status = ReviewStatus.Active }));
        s.Db.ChangeTracker.Clear(); var reopened = await s.Reviews.GetAsync(review.Id, "employee");
        Assert.Equal("Updated", reopened!.Title); Assert.Equal(2, reopened.Notices.Count);
        var saved = reopened.Notices.Single(n => n.Id == row.Id);
        Assert.Equal(Priority.High, saved.Priority); Assert.Equal("Battery", saved.GroupName); Assert.Equal("Finding", saved.AnalysisFinding);
        Assert.Single(await s.Reviews.ListAsync("employee")); Assert.Empty(await s.Reviews.ListAsync("other-employee"));
    }
    [Fact] public async Task OtherEmployeeCannotReadOrModifyReview()
    {
        await using var s = await Scenario.CreateAsync(); var r = await s.Reviews.CreateAsync("employee", new() { Title = "Private" });
        await s.Reviews.AddAsync(r.Id, "employee", [1]); var row = r.Notices.Single();
        Assert.Null(await s.Reviews.GetAsync(r.Id, "other-employee"));
        Assert.False(await s.Reviews.UpdateAsync(r.Id, "other-employee", new() { Title = "Stolen" }));
        Assert.False(await s.Reviews.AddAsync(r.Id, "other-employee", [2]));
        Assert.False(await s.Reviews.SaveAnalysisAsync(row.Id, "other-employee", new() { EmployeeNote = "Stolen" }));
        Assert.False(await s.Reviews.AddAsync(r.Id, "employee", [999]));
    }
    [Fact] public async Task SharingRejectsForeignNoticesAndEmployeeRecipients()
    {
        await using var s = await Scenario.CreateAsync(); var r = await s.Reviews.CreateAsync("employee", new() { Title = "Private" });
        await s.Reviews.AddAsync(r.Id, "employee", [1]); var row = r.Notices.Single();
        Assert.Null(await s.Sharing.ShareAsync("other-employee", new() { ReviewId = r.Id, CustomerId = "customer", SelectedIds = [row.Id] }));
        Assert.Null(await s.Sharing.ShareAsync("employee", new() { ReviewId = r.Id, CustomerId = "employee", SelectedIds = [row.Id] }));
        Assert.Null(await s.Sharing.ShareAsync("employee", new() { ReviewId = r.Id, CustomerId = "customer", SelectedIds = [999] }));
    }
    [Fact] public async Task CustomerSeesOnlySelectedSnapshotAndOwnComments()
    {
        await using var s = await Scenario.CreateAsync(); var r = await s.Reviews.CreateAsync("employee", new() { Title = "Private" });
        await s.Reviews.AddAsync(r.Id, "employee", [1, 2]); var row = r.Notices.First();
        await s.Reviews.SaveAnalysisAsync(row.Id, "employee", new() { EmployeeNote = "Published", AnalysisFinding = "Public analysis" });
        var id = (await s.Sharing.ShareAsync("employee", new() { ReviewId = r.Id, CustomerId = "customer", SelectedIds = [row.Id] }))!.Value;
        await s.Reviews.SaveAnalysisAsync(row.Id, "employee", new() { EmployeeNote = "PRIVATE REVISION" });
        var f = await s.Customers.GetAsync(id, "customer"); Assert.Single(f!.Notices);
        Assert.Equal("Published", f.Notices[0].EmployeeNote); Assert.Equal("employee", f.Notices[0].AuthorName);
        Assert.Null(await s.Customers.GetAsync(id, "other-customer")); Assert.Empty(await s.Customers.ListAsync("other-customer"));
        Assert.False(await s.Customers.CommentAsync(id, "other-customer", "Intrusion"));
        Assert.True(await s.Customers.CommentAsync(id, "customer", "Question"));
        Assert.False(await s.Sharing.ReplyAsync(id, "other-employee", "Intrusion"));
        Assert.True(await s.Sharing.ReplyAsync(id, "employee", "Response"));
        s.Db.ChangeTracker.Clear(); f = await s.Customers.GetAsync(id, "customer");
        Assert.Equal(2, f!.Comments.Count); Assert.Contains(f.Comments, c => c.AuthorName == "customer");
    }
    [Fact] public async Task RevokingAccessPreventsLaterCustomerReadsAndComments()
    {
        await using var s = await Scenario.CreateAsync(); var r = await s.Reviews.CreateAsync("employee", new() { Title = "Private" });
        await s.Reviews.AddAsync(r.Id, "employee", [1]);
        var id = (await s.Sharing.ShareAsync("employee", new() { ReviewId = r.Id, CustomerId = "customer", SelectedIds = [r.Notices[0].Id] }))!.Value;
        Assert.False(await s.Sharing.RevokeAsync(id, "other-employee")); Assert.True(await s.Sharing.RevokeAsync(id, "employee"));
        Assert.Null(await s.Customers.GetAsync(id, "customer")); Assert.False(await s.Customers.CommentAsync(id, "customer", "Later"));
    }
    [Fact] public async Task SmartSearchOffersSynonymsAndTypoSuggestions()
    {
        await using var s = await Scenario.CreateAsync(); s.Db.SearchSynonyms.Add(new() { Term = "pacer", Equivalent = "pacemaker" }); await s.Db.SaveChangesAsync();
        var smart = new SmartSearchService(s.Db);
        Assert.Contains("pacemaker", await smart.SuggestAsync("pacer")); Assert.Contains("Pacemaker", await smart.SuggestAsync("pacemakr"));
    }
}
