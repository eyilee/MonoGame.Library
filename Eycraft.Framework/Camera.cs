using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Eycraft.Framework;

public class Camera
{
    public static Camera Main
    {
        get => EycraftGame.MainCamera;
        set => EycraftGame.MainCamera = value;
    }

    private readonly GraphicsDevice _graphicsDevice;

    public int Width => _graphicsDevice.Viewport.Width;

    public int Height => _graphicsDevice.Viewport.Height;

    private Vector2 _position = Vector2.Zero;

    public Vector2 Position
    {
        get => _position;
        set
        {
            if (_position != value)
            {
                _position = value;

                if (WorldBoundsEnabled)
                {
                    ClampPositionToWorldBounds ();
                }

                _dirty = true;
            }
        }
    }

    private Vector2 _origin = Vector2.Zero;

    public Vector2 Origin
    {
        get => _origin;
        set
        {
            if (_origin != value)
            {
                _origin = value;
                _dirty = true;
            }
        }
    }

    private float _rotation = 0f;

    public float Rotation
    {
        get => _rotation;
        set
        {
            if (_rotation != value)
            {
                _rotation = value;
                _dirty = true;
            }
        }
    }

    private float _zoom = 1f;

    public float Zoom
    {
        get => _zoom;
        set
        {
            value = float.Clamp (value, _minZoom, _maxZoom);

            if (_zoom != value)
            {
                _zoom = value;
                _dirty = true;
            }
        }
    }

    private float _minZoom = 1f;

    public float MinZoom
    {
        get => _minZoom;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero (value, nameof (value));
            _minZoom = float.Min (value, _maxZoom);
            Zoom = _zoom;
        }
    }

    private float _maxZoom = float.MaxValue;

    public float MaxZoom
    {
        get => _maxZoom;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero (value, nameof (value));
            _maxZoom = float.Max (value, _minZoom);
            Zoom = _zoom;
        }
    }

    private Matrix _viewMatrix = Matrix.Identity;

    public Matrix ViewMatrix
    {
        get
        {
            UpdateMatrices ();
            return _viewMatrix;
        }
    }

    private Matrix _inverseViewMatrix = Matrix.Identity;

    public Matrix InverseViewMatrix
    {
        get
        {
            UpdateMatrices ();
            return _inverseViewMatrix;
        }
    }

    private void UpdateMatrices ()
    {
        if (!_dirty)
        {
            return;
        }

        _dirty = false;

        _viewMatrix = GetViewMatrix ();
        _inverseViewMatrix = Matrix.Invert (_viewMatrix);
    }

    public bool WorldBoundsEnabled { get; private set; }

    public Rectangle WorldBounds { get; private set; } = Rectangle.Empty;

    private bool _dirty = true;

    public Camera (GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;

        Origin = new Vector2 (Width / 2f, Height / 2f);
    }

    public void LookAt (Vector2 target)
    {
        Position = target - Origin;
    }

    public void Translate (Vector2 offset)
    {
        Position += offset;
    }

    public void ZoomIn (float amount)
    {
        Zoom += amount;
    }

    public Matrix GetViewMatrix ()
    {
        return Matrix.CreateTranslation (-Position.X, -Position.Y, 0f) *
            Matrix.CreateTranslation (-Origin.X, -Origin.Y, 0f) *
            Matrix.CreateRotationZ (Rotation) *
            Matrix.CreateScale (Zoom, Zoom, 1f) *
            Matrix.CreateTranslation (Origin.X, Origin.Y, 0f);
    }

    public Matrix GetProjectionMatrix ()
    {
        return Matrix.CreateOrthographicOffCenter (0, Width, Height, 0, 0, 1);
    }

    public Matrix GetViewProjectionMatrix () => GetViewMatrix () * GetProjectionMatrix ();

    public void EnableWorldBounds (Rectangle worldBounds)
    {
        WorldBoundsEnabled = true;
        WorldBounds = worldBounds;

        ClampPositionToWorldBounds ();
    }

    public void DisableWorldBounds ()
    {
        WorldBoundsEnabled = false;
        WorldBounds = Rectangle.Empty;
    }

    private void ClampPositionToWorldBounds ()
    {
        Vector2 cameraSize = new (Width / Zoom, Height / Zoom);

        if (WorldBounds.Width < cameraSize.X || WorldBounds.Height < cameraSize.Y)
        {
            _position = WorldBounds.Center.ToVector2 () - cameraSize / 2f;
            return;
        }

        Matrix viewMatrix = Matrix.CreateTranslation (-Position.X, -Position.Y, 0f) *
            Matrix.CreateTranslation (-Origin.X, -Origin.Y, 0f) *
            Matrix.CreateScale (Zoom, Zoom, 1f) *
            Matrix.CreateTranslation (Origin.X, Origin.Y, 0f);

        Vector2 cameraWorldMin = Vector2.Transform (Vector2.Zero, Matrix.Invert (viewMatrix));

        Vector2 worldBoundsMin = new (WorldBounds.Left, WorldBounds.Top);
        Vector2 worldBoundsMax = new (WorldBounds.Right, WorldBounds.Bottom);

        _position = Vector2.Clamp (cameraWorldMin, worldBoundsMin, worldBoundsMax - cameraSize);
    }

    public Vector2 ScreenToWorld (Vector2 screenPosition)
    {
        return Vector2.Transform (screenPosition, InverseViewMatrix);
    }

    public Vector2 WorldToScreen (Vector2 worldPosition)
    {
        return Vector2.Transform (worldPosition, ViewMatrix);
    }
}
