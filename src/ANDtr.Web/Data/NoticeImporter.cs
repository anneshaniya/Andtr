using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using ANDtr.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace ANDtr.Web.Data;
public sealed class NoticeImportInput
{
    [Required, StringLength(100)] public string Reference { get; set; } = "";
    [Required, StringLength(250)] public string Title { get; set; } = "";
    [Required, StringLength(10000)] public string Description { get; set; } = "";
    [Required, StringLength(150)] public string Manufacturer { get; set; } = "";
    [Required, StringLength(100)] public string EquipmentType { get; set; } = "";
    [StringLength(4000)] public string HazardRisk { get; set; } = "";
    [StringLength(4000)] public string RecommendedAction { get; set; } = "";
    [StringLength(150)] public string Model { get; set; } = "";
    [StringLength(1000)] public string SerialNumbers { get; set; } = "";
    [Url, StringLength(2000)] public string? SourceUrl { get; set; }
    [EnumDataType(typeof(Severity))] public Severity Severity { get; set; }
    public DateTime NoticeDate { get; set; }
}
public static class NoticeImporter
{
    public static async Task<int> ImportAsync(ApplicationDbContext db, string path)
    {
        if (new FileInfo(path).Length > 10_000_000) throw new InvalidOperationException("Import is limited to 10 MB.");
        var rows = JsonSerializer.Deserialize<List<NoticeImportInput>>(await File.ReadAllTextAsync(path), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new ValidationException("Expected a JSON array.");
        if (rows.Count is 0 or > 10000) throw new ValidationException("Import 1–10,000 notices per batch.");
        foreach (var row in rows) {
            Validator.ValidateObject(row, new ValidationContext(row), true);
            if (row.NoticeDate == default) throw new ValidationException("NoticeDate is required.");
            if (row.SourceUrl is not null && (!Uri.TryCreate(row.SourceUrl, UriKind.Absolute, out var url) || url.Scheme is not ("http" or "https")))
                throw new ValidationException("SourceUrl must use HTTP or HTTPS.");
        }
        var references = rows.Select(r => r.Reference.Trim()).ToArray();
        if (references.Distinct(StringComparer.OrdinalIgnoreCase).Count() != rows.Count) throw new ValidationException("Duplicate references in import.");
        if (await db.Notices.AnyAsync(n => references.Contains(n.Reference))) throw new ValidationException("A reference already exists. No rows imported.");
        var makers = (await db.Manufacturers.ToListAsync()).ToDictionary(m => m.Name, StringComparer.OrdinalIgnoreCase);
        var types = (await db.EquipmentTypes.ToListAsync()).ToDictionary(t => t.Name, StringComparer.OrdinalIgnoreCase);
        foreach (var row in rows) {
            var makerName = row.Manufacturer.Trim(); var typeName = row.EquipmentType.Trim();
            if (!makers.TryGetValue(makerName, out var maker)) makers[makerName] = maker = new() { Name = makerName };
            if (!types.TryGetValue(typeName, out var type)) types[typeName] = type = new() { Name = typeName };
            db.Notices.Add(new() { Reference = row.Reference.Trim(), Title = row.Title.Trim(), Description = row.Description,
                Manufacturer = maker, EquipmentType = type, NoticeDate = row.NoticeDate.Date, Severity = row.Severity,
                HazardRisk = row.HazardRisk ?? "", RecommendedAction = row.RecommendedAction ?? "", Model = row.Model ?? "", SerialNumbers = row.SerialNumbers ?? "", SourceUrl = row.SourceUrl });
        }
        // EF wraps this batch in one transaction. Validation failures never partially import rows.
        await db.SaveChangesAsync(); return rows.Count;
    }
}
