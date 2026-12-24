using SmallProject.ViewModels;

namespace SmallProject.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterPage(AuthViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("//LoginPage");
}