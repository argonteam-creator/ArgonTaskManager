using Avalonia;

namespace ArgonTaskManager;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .ConfigureFonts(fontManager => fontManager.AddFontCollection(new FiveKaFontCollection()))
            .LogToTrace();
    }
}
