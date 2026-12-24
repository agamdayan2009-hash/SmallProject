using SmallProject.ViewModels;

namespace SmallProject.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(AuthViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("//RegisterPage");
}