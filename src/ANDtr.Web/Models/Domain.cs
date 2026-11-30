using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace ANDtr.Web.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(120)] public string DisplayName { get; set; } = "";
}
public class Manufacturer
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Name { get; set; } = "";
}
public class EquipmentType
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
}
public enum Severity { Low = 1, Medium, High, Critical }
public enum Priority { Low = 1, Medium, High }
public enum ReviewStatus { Draft, Active, Complete }
public class Notice
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Reference { get; set; } = "";
    [Required, StringLength(250)] public string Title { get; set; } = "";
    [Required, StringLength(10000)] public string Description { get; set; } = "";
    [StringLength(4000)] public string HazardRisk { get; set; } = "";
    [StringLength(4000)] public string RecommendedAction { get; set; } = "";
    [StringLength(150)] public string Model { get; set; } = "";
    [StringLength(1000)] public string SerialNumbers { get; set; } = "";
    [Url, StringLength(2000)] public string? SourceUrl { get; set; }
    public DateTime NoticeDate { get; set; }
    public Severity Severity { get; set; }
    public int ManufacturerId { get; set; }
    public Manufacturer Manufacturer { get; set; } = null!;
    public int EquipmentTypeId { get; set; }
    public EquipmentType EquipmentType { get; set; } = null!;
}
public class Review
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Title { get; set; } = "";
    [StringLength(4000)] public string Description { get; set; } = "";
    public ReviewStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string EmployeeId { get; set; } = "";
    public ApplicationUser Employee { get; set; } = null!;
    public List<ReviewNotice> Notices { get; set; } = [];
}
public class ReviewNotice
{
    public int Id { get; set; }
    public int ReviewId { get; set; }
    public Review Review { get; set; } = null!;
    public int NoticeId { get; set; }
    public Notice Notice { get; set; } = null!;
    [StringLength(4000)] public string EmployeeNote { get; set; } = "";
    [StringLength(8000)] public string AnalysisFinding { get; set; } = "";
    [StringLength(100)] public string GroupName { get; set; } = "";
    public Priority Priority { get; set; } = Priority.Medium;
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    // Sharing is derived from SharedNotice records; no conflicting IsShared flag.
}
public class SharedFinding
{
    public int Id { get; set; }
    public int ReviewId { get; set; }
    public Review Review { get; set; } = null!;
    public string CustomerId { get; set; } = "";
    public ApplicationUser Customer { get; set; } = null!;
    [Required, StringLength(150)] public string Title { get; set; } = "";
    public DateTime SharedAt { get; set; } = DateTime.UtcNow;
    public List<SharedNotice> Notices { get; set; } = [];
    public List<Comment> Comments { get; set; } = [];
}
public class SharedNotice
{
    public int Id { get; set; }
    public int SharedFindingId { get; set; }
    public SharedFinding SharedFinding { get; set; } = null!;
    public int ReviewNoticeId { get; set; }
    public ReviewNotice ReviewNotice { get; set; } = null!;
    // Snapshots prevent later private analysis edits leaking to the customer.
    [StringLength(4000)] public string EmployeeNote { get; set; } = "";
    [StringLength(8000)] public string AnalysisFinding { get; set; } = "";
    [Required, StringLength(120)] public string AuthorName { get; set; } = "";
    public DateTime AnalysisAt { get; set; }
}
public class Comment
{
    public int Id { get; set; }
    public int SharedFindingId { get; set; }
    public SharedFinding SharedFinding { get; set; } = null!;
    public int? SharedNoticeId { get; set; }
    public SharedNotice? SharedNotice { get; set; }
    public string AuthorId { get; set; } = "";
    public ApplicationUser Author { get; set; } = null!;
    [Required, StringLength(4000)] public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [System.ComponentModel.DataAnnotations.Schema.Column("Read_At")]
    public DateTime? ReadAt { get; set; }
}
public class SearchSynonym
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Term { get; set; } = "";
    [Required, StringLength(100)] public string Equivalent { get; set; } = "";
}
