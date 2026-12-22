using Eycraft.Framework;
using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;

namespace Playground.Game;

public class GrassFactory : IGameEntityFactory<Grass>
{
    private SpriteSheet? _milk_grass;

    private TextureRegion? _grass;

    public void LoadContent (ContentManager content)
    {
        _milk_grass = content.Load<SpriteSheet> ("milk_grass");
        ArgumentNullException.ThrowIfNull (_milk_grass, nameof (_milk_grass));

        _grass = _milk_grass.GetRegion ("grass");
        ArgumentNullException.ThrowIfNull (_grass, nameof (_grass));
    }

    public Grass Create (Vector2 position)
    {
        Grass grass = Entity.Create<Grass> ();
        grass.Transform.Position = position;
        grass.Sprite.Region = _grass;

        return grass;
    }
}
