using Microsoft.Xna.Framework.Content.Pipeline;
using System.IO;
using System.Text.Json;

namespace Eycraft.Framework.Content.Pipeline.Importers;

[ContentImporter (".sprite", DisplayName = "Sprite JSON Importer", DefaultProcessor = "SpriteProcessor")]
public sealed class SpriteImporter : ContentImporter<SpriteDocument>
{
    public override string Version => "1";

    public override SpriteDocument Import (string filename, ContentImporterContext context)
    {
        Stream stream = File.OpenRead (filename);

        JsonDocumentOptions options = new ()
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = false
        };

        JsonDocument jsonDocument = JsonDocument.Parse (stream, options);

        return new SpriteDocument
        {
            Name = jsonDocument.RootElement.GetProperty ("name").GetString () ?? string.Empty
        };
    }
}
