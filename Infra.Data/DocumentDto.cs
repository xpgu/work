namespace Infra.Data;

/// <summary>The whole document as it is written to a file.</summary>
public sealed class DocumentDto
{
    public List<ElementDto> Elements { get; set; } = new();
}