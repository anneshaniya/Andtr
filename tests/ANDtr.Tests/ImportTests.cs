using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using ANDtr.Web.Data;
using ANDtr.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace ANDtr.Tests;
public class ImportTests
{
    [Fact] public async Task ImportValidatesBatchAndRejectsDuplicatesWithoutPartialWrites()
    {
        await using var s = await Scenario.CreateAsync(); var path = Path.GetTempFileName();
        try {
            var rows = new[] { new NoticeImportInput { Reference = "IMPORT-1", Title = "Imported", Description = "A supplied notice", Manufacturer = "A Maker", EquipmentType = "Pacemaker", Severity = Severity.High, NoticeDate = new(2026, 3, 1) } };
            await File.WriteAllTextAsync(path, JsonSerializer.Serialize(rows));
            Assert.Equal(1, await NoticeImporter.ImportAsync(s.Db, path));
            Assert.Equal(2, await s.Db.Manufacturers.CountAsync());
            await Assert.ThrowsAsync<ValidationException>(() => NoticeImporter.ImportAsync(s.Db, path));
            Assert.Equal(3, await s.Db.Notices.CountAsync());
            rows[0].Reference = "IMPORT-2"; rows[0].SourceUrl = "javascript:alert(1)";
            await File.WriteAllTextAsync(path, JsonSerializer.Serialize(rows));
            await Assert.ThrowsAsync<ValidationException>(() => NoticeImporter.ImportAsync(s.Db, path));
            Assert.Equal(3, await s.Db.Notices.CountAsync());
        } finally { File.Delete(path); }
    }
}
