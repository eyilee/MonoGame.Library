using Eycraft.Framework;
using Eycraft.Framework.Graphics;
using Eycraft.Framework.Tilemap;
using Eycraft.Framework.TileWorld;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;

namespace Playground.Game;

public class GameWorld : BaseWorld<GameCell>
{
    private Tilemap? _tilemap;

    private HashSet<Entity> Entities { get; } = [];

    private readonly List<GenerateStep> _generateSteps = [];

    public void Initialize ()
    {
        Initialize (32, 32, 32, 32);

        _tilemap = new Tilemap (16, 16, 32, 32);

        _generateSteps.Add (new GenerateStep_Ground ());
        _generateSteps.Add (new GenerateStep_Objects ());

        foreach (GenerateStep generateStep in _generateSteps)
        {
            generateStep.Initialize (this);
        }
    }

    public void LoadContent (ContentManager content)
    {
        foreach (GenerateStep generateStep in _generateSteps)
        {
            generateStep.LoadContent (content);
        }
    }

    public void Run ()
    {
        foreach (GenerateStep generateStep in _generateSteps)
        {
            generateStep.Run ();
        }
    }

    public Tilemap? GetTilemap ()
    {
        return _tilemap;
    }

    public void Draw (RenderManager render)
    {
        _tilemap?.Draw (render);

        foreach (Entity entity in Entities)
        {
            entity.Draw (render);
        }
    }

    public void AddEntity (Entity entity)
    {
        Entities.Add (entity);
    }
}
