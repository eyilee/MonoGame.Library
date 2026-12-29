namespace Playground.Game.Data;

public struct SpritePath
{
    public bool IsSpriteSheet { get; set; } = false;

    public string FileName { get; set; } = string.Empty;

    public string RegionName { get; set; } = string.Empty;

    public SpritePath ()
    {
    }
}
