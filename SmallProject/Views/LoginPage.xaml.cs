using SmallProject.ViewModels;

namespace SmallProject.Views;

public partial class LoginPage : ContentPage
{
    private readonly AuthViewModel _vm;

    public LoginPage(AuthViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Clear();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("//RegisterPage");
}