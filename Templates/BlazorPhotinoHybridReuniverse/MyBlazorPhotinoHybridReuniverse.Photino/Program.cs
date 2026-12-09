using Photino.Blazor;
using Photino.NET;

namespace MyBlazorPhotinoHybridReuniverse.Photino;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        var builder = PhotinoBlazorApp.CreateBuilder(args);

        // register root component
        builder.RootComponents.Add<App>("app");

        // customize window
        builder.ConfigureMainWindow(window => window
            .SetSize(1280, 720)
            .SetIconFile("favicon.ico")
            .SetTitle("MyBlazorPhotinoHybridReuniverse"));

        using var app = builder.Build();

        AppDomain.CurrentDomain.UnhandledException += (sender, error) =>
        {
            app.MainWindow.ShowMessage("Fatal exception", $"{error.ExceptionObject}", icon: PhotinoDialogIcon.Error);
        };

        return app.Run();
    }
}
