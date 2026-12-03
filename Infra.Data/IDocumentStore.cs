using Core.Text;

namespace Infra.Data;

/// <summary>Saves and loads a text document. Any storage format can implement it.</summary>
public interface IDocumentStore
{
    void Save(Text document, string path);
    Text Load(string path);
}

/// <remarks>Strategy pattern: the way of saving is replaceable, JSON is one implementation.</remarks>