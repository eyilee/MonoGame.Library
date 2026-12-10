using Microsoft.Xna.Framework.Graphics;

namespace Eycraft.Framework.Graphics;

public static class RenderBatchers
{
    public static RenderBatcher Standard
    {
        get
        {
            _standard ??= new StandardBatcher<VertexPositionColorTexture> (EycraftGame.GraphicsDevice, "Standard", new StandardBatchEncoder ());

            return _standard;
        }
    }

    public static RenderBatcher Sprite
    {
        get
        {
            _sprite ??= new QuadBatcher<VertexPositionColorTexture> (EycraftGame.GraphicsDevice, "Sprite", new SpriteBatchEncoder ());

            return _sprite;
        }
    }

    public static RenderBatcher SdfInstance
    {
        get
        {
            _sdfInstance ??= new QuadInstanceBatcher<VertexSdfInstance> (EycraftGame.GraphicsDevice, "SdfInstance", new SdfInstanceBatchEncoder ());

            return _sdfInstance;
        }
    }

    private static RenderBatcher? _standard;

    private static RenderBatcher? _sprite;

    private static RenderBatcher? _sdfInstance;
}
