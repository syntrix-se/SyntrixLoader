using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;

namespace Pulsar.Interface;

internal class App : Application
{
    private InterfaceServer server;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

        // Syntrix-Loader: the loader passes -se1 or -se2 to pick the window icon.
        string game = Environment.GetCommandLineArgs().Contains("-se1") ? "se1" : "se2";
        using Stream icon = AssetLoader.Open(
            new Uri($"avares://Interface/Assets/logo-{game}.ico")
        );
        Resources["SyntrixIcon"] = new WindowIcon(icon);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
            throw new InvalidOperationException(
                "The Pulsar interface requires a desktop lifetime."
            );

        desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
        server = new InterfaceServer(new WindowManager(desktop));
        server.Start();

        base.OnFrameworkInitializationCompleted();
    }
}
