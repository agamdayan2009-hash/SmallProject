using System.Collections.ObjectModel;
using System.Windows.Input;
using SmallProject.Models;
using SmallProject.Services;

namespace SmallProject.ViewModels;

public class ProfileViewModel : BaseViewModel
{
    private readonly AppDatabase _db;

    public ProfileViewModel(AppDatabase db)
    {
        _db = db;
        SaveCommand = new Command(async () => await SaveAsync());
        LogoutCommand = new Command(async () => await LogoutAsync());
        ToggleLockCommand = new Command<User>(async user => await ToggleLockAsync(user));
        DeleteUserCommand = new Command<User>(async user => await DeleteUserAsync(user));
    }

    public ObservableCollection<User> Users { get; } = [];

    private string _fullName = string.Empty;
    public string FullName { get => _fullName; set => Set(ref _fullName, value); }

    private string _password = string.Empty;
    public string Password { get => _password; set => Set(ref _password, value); }

    private string _area = string.Empty;
    public string Area { get => _area; set => Set(ref _area, value); }

    private string _message = string.Empty;
    public string Message { get => _message; set => Set(ref _message, value); }

    public ICommand SaveCommand { get; }
    public ICommand LogoutCommand { get; }
    public ICommand ToggleLockCommand { get; }
    public ICommand DeleteUserCommand { get; }

    private bool IsAdmin => _db.CurrentUser?.Role == "Admin";

    public async Task LoadAsync()
    {
        Message = string.Empty;
        FullName = _db.CurrentUser?.FullName ?? string.Empty;
        Password = _db.CurrentUser?.Password ?? string.Empty;
        Area = _db.CurrentUser?.Area ?? string.Empty;

        var users = IsAdmin ? await _db.GetUsersAsync() : new List<User>();
        Users.Clear();
        foreach (var user in users)
            Users.Add(user);
    }

    private async Task SaveAsync()
    {
        if (_db.CurrentUser == null)
            return;

        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Area))
        {
            Message = "יש להזין שם מלא ואזור מגורים.";
            return;
        }

        // בודקים רק סיסמה חדשה, כדי לא לחסום משתמשים עם סיסמה ישנה וקצרה
        var passwordChanged = Password != _db.CurrentUser.Password;
        if (passwordChanged && (string.IsNullOrWhiteSpace(Password) || Password.Length < 6))
        {
            Message = "הסיסמה חייבת להכיל לפחות 6 תווים.";
            return;
        }

        _db.CurrentUser.FullName = FullName.Trim();
        _db.CurrentUser.Area = Area.Trim();
        _db.CurrentUser.Password = Password;

        await _db.UpdateUserAsync(_db.CurrentUser);
        Message = "הפרטים נשמרו.";
    }

    private async Task LogoutAsync()
    {
        _db.CurrentUser = null;
        await Shell.Current.GoToAsync("//LoginPage");
    }

    private async Task ToggleLockAsync(User? user)
    {
        if (user == null || !IsAdmin || user.Id == _db.CurrentUser?.Id)
            return;

        user.IsLocked = !user.IsLocked;
        await _db.UpdateUserAsync(user);
        await LoadAsync();
    }

    private async Task DeleteUserAsync(User? user)
    {
        if (user == null || !IsAdmin || user.Id == _db.CurrentUser?.Id)
            return;

        await _db.DeleteUserAsync(user);
        await LoadAsync();
    }
}