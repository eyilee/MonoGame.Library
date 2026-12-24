using Eycraft.Framework.Content.Readers;
using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler;

namespace Eycraft.Framework.Content.Pipeline.Writers;

[ContentTypeWriter]
public sealed class SpriteWriter : ContentTypeWriter<SpriteDocument>
{
    protected override void Write (ContentWriter output, SpriteDocument value)
    {
        output.Write (value.Name);
        output.WriteObject (value.Texture);
    }

    public override string GetRuntimeType (TargetPlatform targetPlatform)
    {
        return typeof (Sprite).AssemblyQualifiedName!;
    }

    public override string GetRuntimeReader (TargetPlatform targetPlatform)
    {
        return typeof (SpriteReader).AssemblyQualifiedName!;
    }
}
