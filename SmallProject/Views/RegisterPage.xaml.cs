using SmallProject.ViewModels;

namespace SmallProject.Views;

public partial class RegisterPage : ContentPage
{
    private readonly AuthViewModel _vm;

    public RegisterPage(AuthViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Clear();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("//LoginPage");
}