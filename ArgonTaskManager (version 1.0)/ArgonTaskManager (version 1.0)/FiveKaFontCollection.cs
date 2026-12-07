using Avalonia.Media.Fonts;

namespace ArgonTaskManager;

public sealed class FiveKaFontCollection : EmbeddedFontCollection
{
    public FiveKaFontCollection()
        : base(
            new Uri("fonts:FiveKa", UriKind.Absolute),
            new Uri("avares://ArgonTaskManager/Assets/Fonts", UriKind.Absolute))
    {
    }
}
