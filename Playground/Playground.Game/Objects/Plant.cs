using Eycraft.Framework;
using Eycraft.Framework.Drawing;
using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Playground.Game.Content;
using Playground.Game.Data;
using System;

namespace Playground.Game.Objects;

public class Plant : WorldEntity
{
    private ContentManager _content = null!;

    public ContentManager Content => _content;

    private readonly SpriteRenderer _spriteRenderer;

    public SpriteRenderer SpriteRenderer => _spriteRenderer;

    private PlantQueryRow? _definition;

    private int _phaseIndex = 0;

    private TimeSpan _elapsedTime = TimeSpan.Zero;

    public Plant (Entity entity) : base (entity)
    {
        _spriteRenderer = AddComponent<SpriteRenderer> ();
        _spriteRenderer.PreferredSize = new Vector2 (24f, 24f);
        _spriteRenderer.OriginAlignment = OriginAlignment.Center;
    }

    public void SetContent (ContentManager content)
    {
        _content = content;
    }

    public void FromDefinition (int id)
    {
        _definition = GameData.Query<PlantQueryTable, PlantQueryRow> (id);
        _phaseIndex = 0;
        _elapsedTime = TimeSpan.Zero;

        UpdateSprite ();
    }

    private void UpdateSprite ()
    {
        if (_definition == null)
        {
            _spriteRenderer.Region = null;
        }
        else
        {
            if (_phaseIndex < _definition.Phases.Count)
            {
                _spriteRenderer.Region = Content.LoadSprite (_definition.Phases[_phaseIndex].SpritePath);
            }
        }
    }

    public override void Update (GameTime gameTime)
    {
        if (_definition == null)
        {
            return;
        }

        if (_phaseIndex >= _definition.Phases.Count - 1)
        {
            return;
        }

        PlantPhase phase = _definition.Phases[_phaseIndex];

        _elapsedTime += TimeSpan.FromSeconds (gameTime.ElapsedGameTime.TotalSeconds);

        if (_elapsedTime >= phase.Duration)
        {
            _elapsedTime -= phase.Duration;

            _phaseIndex++;

            UpdateSprite ();
        }
    }
}
