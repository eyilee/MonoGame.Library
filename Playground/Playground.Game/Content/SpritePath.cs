namespace Playground.Game.Content;

public readonly struct SpritePath
{
    public string FileName { get; }

    public string RegionName { get; }

    public bool IsSpriteSheet => !string.IsNullOrEmpty (RegionName);

    private SpritePath (string fileName, string regionName)
    {
        FileName = fileName;
        RegionName = regionName;
    }

    public static SpritePath Sprite (string fileName) => new (fileName, string.Empty);

    public static SpritePath SpriteSheet (string fileName, string regionName) => new (fileName, regionName);
}
