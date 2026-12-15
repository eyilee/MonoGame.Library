namespace Eycraft.Framework.DesktopGL;

public class EycraftGame : Framework.EycraftGame
{
    public EycraftGame (string title, int width, int height, bool isFullScreen)
        : base (title, width, height, isFullScreen)
    {
        Resource.ResourceProvider = new ResourceProvider ();
    }
}
