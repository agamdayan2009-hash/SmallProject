using System.Windows.Input;
using SmallProject.Models;
using SmallProject.Services;

namespace SmallProject.ViewModels;

public class AuthViewModel : BaseViewModel
{
    private readonly AppDatabase _db;

    public AuthViewModel(AppDatabase db)
    {
        _db = db;
        LoginCommand = new Command(async () => await LoginAsync());
        RegisterCommand = new Command(async () => await RegisterAsync());
    }

    private string _fullName = string.Empty;
    public string FullName { get => _fullName; set => Set(ref _fullName, value); }

    private string _email = string.Empty;
    public string Email { get => _email; set => Set(ref _email, value); }

    private string _password = string.Empty;
    public string Password { get => _password; set => Set(ref _password, value); }

    private string _role = "Volunteer";
    public string Role { get => _role; set => Set(ref _role, value); }

    public List<string> Roles { get; } = ["Volunteer", "Recipient", "Organization"];

    private string _message = string.Empty;
    public string Message { get => _message; set => Set(ref _message, value); }

    public ICommand LoginCommand { get; }
    public ICommand RegisterCommand { get; }

    public void Clear()
    {
        FullName = string.Empty;
        Email = string.Empty;
        Password = string.Empty;
        Message = string.Empty;
        Role = "Volunteer";
    }

    private async Task LoginAsync()
    {
        Message = string.Empty;

        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            Message = "יש להזין אימייל וסיסמה.";
            return;
        }

        var user = await _db.LoginAsync(Email, Password);
        if (user == null)
        {
            Message = "פרטי ההתחברות שגויים.";
            return;
        }

        if (user.IsLocked)
        {
            Message = "המשתמש נעול על ידי מנהל המערכת.";
            return;
        }

        _db.CurrentUser = user;
        await Shell.Current.GoToAsync("//CalendarPage");
    }

    private async Task RegisterAsync()
    {
        Message = string.Empty;

        if (string.IsNullOrWhiteSpace(FullName) ||
            string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Password))
        {
            Message = "יש למלא שם מלא, אימייל וסיסמה.";
            return;
        }

        var newUser = new User
        {
            FullName = FullName.Trim(),
            Email = Email.Trim(),
            Password = Password,
            Role = Role,
            IsLocked = false
        };

        var (ok, error) = await _db.RegisterAsync(newUser);
        if (!ok)
        {
            Message = error;
            return;
        }

        _db.CurrentUser = newUser;
        await Shell.Current.GoToAsync("//CalendarPage");
    }
}
//