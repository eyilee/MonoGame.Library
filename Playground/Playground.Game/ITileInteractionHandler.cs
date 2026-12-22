using Eycraft.Framework.TileWorld;

namespace Playground.Game;

public interface ITileInteractionHandler
{
    void OnEnable ();

    void OnDisable ();

    void OnMouseEnter (IGridCell tile);

    void OnMouseLeave (IGridCell tile);

    void OnSelected (IGridCell tile);

    void OnDeselected (IGridCell tile);
}
