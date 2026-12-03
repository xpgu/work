namespace Infra.Data;

/// <summary>Flat description of one document element for serialization.</summary>
public sealed class ElementDto
{
    public string Type { get; set; } = "";
    public string? Value { get; set; }
    public string? Extra { get; set; }
    public int Level { get; set; }
    public List<ElementDto> Children { get; set; } = new();
}