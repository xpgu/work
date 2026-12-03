using Core.Text;

namespace Infra.Data;

internal static class DocumentMapper
{
    public static ElementDto ToDto(TextElement element) => element switch
    {
        Heading h => new ElementDto
        {
            Type = "heading",
            Value = h.Title,
            Level = h.Level,
            Children = h.Children.Select(ToDto).ToList()
        },
        Paragraph p => new ElementDto { Type = "paragraph", Value = p.Content },
        Link l => new ElementDto { Type = "link", Value = l.Caption, Extra = l.Url },
        Image i => new ElementDto { Type = "image", Value = i.Description, Extra = i.Path },
        _ => throw new InvalidOperationException($"Cannot save element type {element.GetType().Name}.")
    };

    /// <summary>The elements are made by the given Abstract Factory, so a document can be loaded in any representation.</summary>
    public static Text ToDocument(IEnumerable<ElementDto> elements, ITextFactory factory)
    {
        var text = factory.CreateText();
        foreach (var dto in elements)
            text.Add(FromDto(dto, factory));
        return text;
    }

    private static TextElement FromDto(ElementDto dto, ITextFactory factory)
    {
        switch (dto.Type)
        {
            case "heading":
                {
                    var heading = factory.CreateHeading(dto.Value ?? "", dto.Level);
                    foreach (var child in dto.Children)
                        heading.Add(FromDto(child, factory));
                    return heading;
                }
            case "paragraph": return factory.CreateParagraph(dto.Value ?? "");
            case "link": return factory.CreateLink(dto.Value ?? "", dto.Extra ?? "");
            case "image": return factory.CreateImage(dto.Value ?? "", dto.Extra ?? "");
            default: throw new InvalidOperationException($"Unknown element type '{dto.Type}'.");
        }
    }
}