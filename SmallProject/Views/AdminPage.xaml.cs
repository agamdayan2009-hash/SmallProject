using SmallProject.ViewModels;

namespace SmallProject.Views;

public partial class AdminPage : ContentPage
{
    private readonly ProfileViewModel _vm;

    public AdminPage(ProfileViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}