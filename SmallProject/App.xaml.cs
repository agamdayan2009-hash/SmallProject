using SmallProject.Services;
using SmallProject.Views;

namespace SmallProject;

public partial class App : Application
{
    private readonly AppDatabase _db;

    public App(AppDatabase db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override Window CreateWindow(IActivationState? activationState)
        => new Window(new AppShell(_db));
}