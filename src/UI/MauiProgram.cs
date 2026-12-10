using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using UI.Executors;
using UI.Executors.Interfaces;
using UI.Factories;
using UI.Factories.Interfaces;
using UI.Services;
using UI.Services.Interfaces;



#if WINDOWS
#endif

namespace UI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddMauiBlazorWebView();

            builder.Services.AddSingleton<SystemMetricsService>();
            builder.Services.AddSingleton<MediaService>();
            builder.Services.AddSingleton<VolumeService>();


            builder.Services.AddSingleton<IShortcutServices, ShortcutServices>();

            builder.Services.AddScoped<IShortcutFactory, ShortcutFactory>();

            builder.Services.AddScoped<IShortcutExecutor, ApplicationExecutor>();
            builder.Services.AddScoped<IShortcutExecutor, WebsiteExecutor>();
            builder.Services.AddScoped<IShortcutExecutor, CommandShortcutExecutor>();
#if WINDOWS
            //builder.ConfigureLifecycleEvents(events =>
            //{
            //    events.AddWindows(windows =>
            //    {
            //        windows.OnWindowCreated(window =>
            //        {
            //            var appWindow = window.AppWindow;

            //            appWindow.Changed += (sender, args) =>
            //            {
            //                if (sender.Presenter is OverlappedPresenter presenter &&
            //                    presenter.State == OverlappedPresenterState.Minimized &&
            //                    sender.IsVisible)
            //                {
            //                    sender.Hide();
            //                }
            //            };
            //        });
            //    });
            //});
#endif

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}