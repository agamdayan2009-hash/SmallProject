using SmallProject.Services;
using SmallProject.ViewModels;
using SmallProject.Views;

namespace SmallProject;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<AppDatabase>();

        builder.Services.AddTransient<AuthViewModel>();
        builder.Services.AddTransient<CalendarViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<CalendarPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<AdminPage>();

        return builder.Build();
    }
}