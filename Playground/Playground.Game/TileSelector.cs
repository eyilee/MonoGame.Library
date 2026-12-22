using Eycraft.Framework;
using Eycraft.Framework.Input;
using Eycraft.Framework.TileWorld;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Playground.Game;

public class TileSelector
{
    public InputManager? Input { get; set; }

    public IGridWorld? World { get; set; }

    private ITileInteractionHandler? _handler;

    private IGridCell? _hoveredTile;

    private IGridCell? _selectedTile;

    public void Update (GameTime gameTime)
    {
        if (Input == null || World == null)
        {
            return;
        }

        MouseState state = Input.Mouse.CurrentState;
        Vector2 worldPosition = Camera.Main.ScreenToWorld (state.Position.ToVector2 ());
        IGridCell? tile = World.GetCell (worldPosition);

        ProcessHover (tile);
        ProcessSelect (tile);
    }

    private void ProcessHover (IGridCell? tile)
    {
        if (_hoveredTile == tile)
        {
            return;
        }

        if (_hoveredTile != null)
        {
            _handler?.OnMouseLeave (_hoveredTile);
        }

        if (tile != null)
        {
            _handler?.OnMouseEnter (tile);
        }

        _hoveredTile = tile;
    }

    private void ProcessSelect (IGridCell? tile)
    {
        if (Input == null || !Input.Mouse.WasJustPressed (MouseButtons.Left))
        {
            return;
        }

        if (_selectedTile == tile)
        {
            return;
        }

        if (_selectedTile != null)
        {
            _handler?.OnDeselected (_selectedTile);
        }

        if (tile != null)
        {
            _handler?.OnSelected (tile);
        }

        _selectedTile = tile;
    }

    public void SetHandler (ITileInteractionHandler? handler)
    {
        if (handler == _handler)
        {
            return;
        }

        _handler?.OnDisable ();
        _handler = handler;
        _handler?.OnEnable ();
    }
}
