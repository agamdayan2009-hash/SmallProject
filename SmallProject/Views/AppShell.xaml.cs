using SmallProject.Services;

namespace SmallProject.Views;

public partial class AppShell : Shell
{
    private readonly AppDatabase _db;

    public AppShell(AppDatabase db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);
        AdminTab.IsVisible = _db.CurrentUser?.Role == "Admin";
    }
}
//