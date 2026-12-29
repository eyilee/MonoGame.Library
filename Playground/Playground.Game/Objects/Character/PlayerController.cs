using Eycraft.Framework;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Playground.Game.Objects.Character;

public class PlayerController (Entity entity) : EntityComponent (entity)
{
    private PlayerActor? _actor;

    public PlayerActor? Actor => _actor ??= GetComponent<PlayerActor> ();

    private PlayerIndicator? _indicator;

    public PlayerIndicator? Indicator => _indicator ??= GetComponent<PlayerIndicator> ();

    private float _inputX = 0f;

    private float _inputY = 0f;

    private float _forwardX = 0f;

    private float _forwardY = 1f;

    private readonly float _movingSpeed = 96f;

    public override void Update (GameTime gameTime)
    {
        ProcessInput ();
        ProcessPosition (gameTime);

        UpdateActor ();
        UpdateIndicator ();
    }

    private void ProcessInput ()
    {
        _inputX = 0f;
        _inputY = 0f;

        if (EycraftGame.Input.Keyboard.IsKeyDown (Keys.Up) || EycraftGame.Input.Keyboard.IsKeyDown (Keys.W))
        {
            _inputY -= 1f;
        }

        if (EycraftGame.Input.Keyboard.IsKeyDown (Keys.Down) || EycraftGame.Input.Keyboard.IsKeyDown (Keys.S))
        {
            _inputY += 1f;
        }

        if (EycraftGame.Input.Keyboard.IsKeyDown (Keys.Left) || EycraftGame.Input.Keyboard.IsKeyDown (Keys.A))
        {
            _inputX -= 1f;
        }

        if (EycraftGame.Input.Keyboard.IsKeyDown (Keys.Right) || EycraftGame.Input.Keyboard.IsKeyDown (Keys.D))
        {
            _inputX += 1f;
        }

        if (_inputX != 0f || _inputY != 0f)
        {
            _forwardX = _inputX;
            _forwardY = _inputY;
        }
    }

    private void ProcessPosition (GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        Transform.Position += new Vector2 (_inputX * _movingSpeed * deltaTime, _inputY * _movingSpeed * deltaTime);
    }

    private void UpdateIndicator ()
    {
        if (Indicator == null)
        {
            return;
        }

        Indicator.Rotation = float.Atan2 (_forwardY, _forwardX);
    }

    private void UpdateActor ()
    {
        if (Actor == null)
        {
            return;
        }

        float rotation = float.Atan2 (_forwardY, _forwardX);
        Direction direction = Direction.FromRotation (rotation);
        bool isMoving = _inputX != 0f || _inputY != 0f;

        Actor.UpdateActor (direction, isMoving);
    }
}
