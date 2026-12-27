using System.Collections.ObjectModel;
using System.Windows.Input;
using SmallProject.Models;
using SmallProject.Services;

namespace SmallProject.ViewModels;

public class DayCell : BaseViewModel
{
    public DateTime Date { get; set; }
    public string Day => Date.Day.ToString();
    public bool HasRequests { get; set; }

    private bool _isSelected;
    public bool IsSelected { get => _isSelected; set => Set(ref _isSelected, value); }
}

public class RequestItem
{
    public required HelpRequest Request { get; init; }
    public required string Header { get; init; }
    public required string Area { get; init; }
    public bool CanJoin { get; init; }
    public bool CanComplete { get; init; }
    public bool CanEdit { get; init; }
    public bool CanDelete { get; init; }
}

public class CalendarViewModel : BaseViewModel
{
    private readonly AppDatabase _db;
    private readonly SemaphoreSlim _loadLock = new(1, 1);
    private DateTime _month = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private HelpRequest? _editing;

    public CalendarViewModel(AppDatabase db)
    {
        _db = db;

        PrevMonthCommand = new Command(async () =>
        {
            _month = _month.AddMonths(-1);
            await LoadAsync();
        });

        NextMonthCommand = new Command(async () =>
        {
            _month = _month.AddMonths(1);
            await LoadAsync();
        });

        SelectDayCommand = new Command<DayCell>(async day =>
        {
            if (day == null) return;
            SelectedDate = day.Date;
            await LoadAsync();
        });

        SaveRequestCommand = new Command(async () => await SaveRequestAsync());
        EditCommand = new Command<RequestItem>(async item => await EditAsync(item));
        CancelEditCommand = new Command(CancelEdit);
        JoinCommand = new Command<RequestItem>(async item => await JoinAsync(item));
        CompleteCommand = new Command<RequestItem>(async item => await CompleteAsync(item));
        DeleteCommand = new Command<RequestItem>(async item => await DeleteAsync(item));
    }

    public ObservableCollection<DayCell> Days { get; } = [];
    public ObservableCollection<RequestItem> Requests { get; } = [];
    public ObservableCollection<string> Categories { get; } = [];

    public string MonthTitle => _month.ToString("MMMM yyyy");

    public bool IsEditing => _editing != null;
    public string FormTitle => IsEditing ? "עריכת הבקשה שלי" : "הבקשה שלי";
    public string SaveButtonText => IsEditing ? "שמור שינויים" : "הוסף בקשה";

    private DateTime _selectedDate = DateTime.Today;
    public DateTime SelectedDate
    {
        get => _selectedDate;
        set
        {
            Set(ref _selectedDate, value.Date);
            OnPropertyChanged(nameof(SelectedDateTitle));
        }
    }

    public string SelectedDateTitle => $"תאריך נבחר: {SelectedDate:dd/MM/yyyy}";

    private string _myArea = string.Empty;
    public string MyArea { get => _myArea; set => Set(ref _myArea, value); }

    private string? _category;
    public string? Category { get => _category; set => Set(ref _category, value); }

    private string _title = string.Empty;
    public string Title { get => _title; set => Set(ref _title, value); }

    private string _notes = string.Empty;
    public string Notes { get => _notes; set => Set(ref _notes, value); }

    public ICommand PrevMonthCommand { get; }
    public ICommand NextMonthCommand { get; }
    public ICommand SelectDayCommand { get; }
    public ICommand SaveRequestCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand CancelEditCommand { get; }
    public ICommand JoinCommand { get; }
    public ICommand CompleteCommand { get; }
    public ICommand DeleteCommand { get; }

    private static string AreaText(string? area)
        => $"אזור מגורים: {(string.IsNullOrWhiteSpace(area) ? "לא צוין" : area)}";

    private void RefreshForm()
    {
        OnPropertyChanged(nameof(IsEditing));
        OnPropertyChanged(nameof(FormTitle));
        OnPropertyChanged(nameof(SaveButtonText));
    }

    private void CancelEdit()
    {
        _editing = null;
        Title = string.Empty;
        Notes = string.Empty;
        Category = Categories.FirstOrDefault();
        RefreshForm();
    }

    public async Task LoadAsync()
    {
        await _loadLock.WaitAsync();
        try
        {
            if (Categories.Count == 0)
            {
                foreach (var c in await _db.GetCategoriesAsync())
                    Categories.Add(c.Name);
                Category = Categories.FirstOrDefault();
            }

            var month = _month;
            var markedDates = await _db.GetDatesWithRequestsInMonthAsync(month);
            var dayRequests = await _db.GetRequestsByDateAsync(SelectedDate);
            var users = (await _db.GetUsersAsync()).ToDictionary(u => u.Id);
            var me = _db.CurrentUser;

            // אם התחלף משתמש, לא ממשיכים לערוך בקשה של הקודם
            if (_editing != null && _editing.CreatorUserId != me?.Id)
                CancelEdit();

            MyArea = AreaText(me?.Area);
            OnPropertyChanged(nameof(MonthTitle));
            Days.Clear();
            Requests.Clear();

            var start = month.AddDays(-(int)month.DayOfWeek);
            for (int i = 0; i < 42; i++)
            {
                var date = start.AddDays(i);
                Days.Add(new DayCell
                {
                    Date = date,
                    HasRequests = markedDates.Contains(date),
                    IsSelected = date == SelectedDate
                });
            }

            foreach (var req in dayRequests)
            {
                users.TryGetValue(req.CreatorUserId, out var creator);
                var isMine = me != null && me.Id == req.CreatorUserId;
                var isAdmin = me?.Role == "Admin";

                Requests.Add(new RequestItem
                {
                    Request = req,
                    Header = isMine ? "הבקשה שלי" : creator?.FullName ?? req.CreatorName,
                    Area = AreaText(creator?.Area),
                    CanJoin = me != null && !isMine && req.Status == "פתוח",
                    CanComplete = req.Status != "הושלם" && me != null &&
                        (isAdmin || isMine || me.Id == req.AssignedVolunteerId),
                    CanEdit = isMine && req.Status != "הושלם",
                    CanDelete = isAdmin || isMine
                });
            }
        }
        finally
        {
            _loadLock.Release();
        }
    }

    private async Task EditAsync(RequestItem? item)
    {
        if (item == null || !item.CanEdit)
            return;

        _editing = item.Request;
        Category = item.Request.Category;
        Title = item.Request.Title;
        Notes = item.Request.Notes;
        RefreshForm();
        await LoadAsync();
    }

    private async Task SaveRequestAsync()
    {
        var current = _db.CurrentUser;
        if (current == null || Category == null || string.IsNullOrWhiteSpace(Title))
            return;

        var editing = _editing;
        var request = editing ?? new HelpRequest
        {
            CreatorUserId = current.Id,
            CreatorName = current.FullName,
            Status = "פתוח"
        };

        request.Category = Category;
        request.Title = Title.Trim();
        request.Notes = (Notes ?? string.Empty).Trim();
        request.ScheduledDate = SelectedDate;

        // מנקים לפני השמירה כדי שלחיצה כפולה לא תוסיף פעמיים
        CancelEdit();

        if (editing == null)
            await _db.AddRequestAsync(request);
        else
            await _db.UpdateRequestAsync(request);

        await LoadAsync();
    }

    private async Task JoinAsync(RequestItem? item)
    {
        var user = _db.CurrentUser;
        if (item == null || user == null || !item.CanJoin)
            return;

        var req = item.Request;
        req.AssignedVolunteerId = user.Id;
        req.AssignedVolunteerName = user.FullName;
        req.Status = "בטיפול";

        await _db.UpdateRequestAsync(req);
        await LoadAsync();
    }

    private async Task CompleteAsync(RequestItem? item)
    {
        if (item == null || !item.CanComplete)
            return;

        if (_editing?.Id == item.Request.Id)
            CancelEdit();

        item.Request.Status = "הושלם";
        await _db.UpdateRequestAsync(item.Request);
        await LoadAsync();
    }

    private async Task DeleteAsync(RequestItem? item)
    {
        if (item == null || !item.CanDelete)
            return;

        if (_editing?.Id == item.Request.Id)
            CancelEdit();

        await _db.DeleteRequestAsync(item.Request);
        await LoadAsync();
    }
}