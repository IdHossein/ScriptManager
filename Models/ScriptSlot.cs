namespace ScriptManager.Models;

public class ScriptSlot
{
    public Script? Script      { get; set; }
    public bool    IsEmpty     => Script == null;
    public string  DisplayName => Script?.Name ?? "No Script";
    public string  TileColor   => Script?.Color ?? "#2E3A48";
}
