namespace ScriptManager.Models;

public class Script
{
    public int      Id          { get; set; }
    public string   Name        { get; set; } = string.Empty;
    public string   Description { get; set; } = string.Empty;
    public string   Code        { get; set; } = string.Empty;
    public string   Language    { get; set; } = "Other";
    public string   Tags        { get; set; } = string.Empty;
    public string   Color       { get; set; } = "#E53935";
    public DateTime CreatedAt   { get; set; } = DateTime.Now;
    public DateTime UpdatedAt   { get; set; } = DateTime.Now;
    public int      UsageCount  { get; set; }

    public IEnumerable<string> TagList =>
        Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
