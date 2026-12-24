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

public class CalendarViewModel : BaseViewModel
{
    private readonly AppDatabase _db;
    private DateTime _month = new(DateTime.Today.Year, DateTime.Today.Month, 1);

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

        AddCommand = new Command(async () => await AddAsync());
        JoinCommand = new Command<HelpRequest>(async req => await JoinAsync(req));
        CompleteCommand = new Command<HelpRequest>(async req => await CompleteAsync(req));
        DeleteCommand = new Command<HelpRequest>(async req => await DeleteAsync(req));
    }

    public ObservableCollection<DayCell> Days { get; } = [];
    public ObservableCollection<HelpRequest> Requests { get; } = [];

    public List<string> Categories { get; } =
    [
        "אוכל חם",
        "עזרה למשפחות מילואים",
        "עזרה לניצולי שואה"
    ];

    public string MonthTitle => _month.ToString("MMMM yyyy");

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

    private string _category = "אוכל חם";
    public string Category { get => _category; set => Set(ref _category, value); }

    private string _title = string.Empty;
    public string Title { get => _title; set => Set(ref _title, value); }

    private string _notes = string.Empty;
    public string Notes { get => _notes; set => Set(ref _notes, value); }

    public ICommand PrevMonthCommand { get; }
    public ICommand NextMonthCommand { get; }
    public ICommand SelectDayCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand JoinCommand { get; }
    public ICommand CompleteCommand { get; }
    public ICommand DeleteCommand { get; }

    public async Task LoadAsync()
    {
        OnPropertyChanged(nameof(MonthTitle));
        Days.Clear();
        Requests.Clear();

        var markedDates = await _db.GetDatesWithRequestsInMonthAsync(_month);
        var start = _month.AddDays(-(int)_month.DayOfWeek);

        for (int i = 0; i < 42; i++)
        {
            var date = start.AddDays(i);
            Days.Add(new DayCell
            {
                Date = date,
                HasRequests = markedDates.Contains(date.Date),
                IsSelected = date.Date == SelectedDate.Date
            });
        }

        var dayRequests = await _db.GetRequestsByDateAsync(SelectedDate);
        foreach (var req in dayRequests)
            Requests.Add(req);
    }

    private async Task AddAsync()
    {
        if (string.IsNullOrWhiteSpace(Title))
            return;

        var current = _db.CurrentUser;
        await _db.AddRequestAsync(new HelpRequest
        {
            Category = Category,
            Title = Title.Trim(),
            Notes = Notes.Trim(),
            ScheduledDate = SelectedDate,
            CreatorUserId = current?.Id ?? 0,
            CreatorName = current?.FullName ?? "אורח",
            Status = "פתוח"
        });

        Title = string.Empty;
        Notes = string.Empty;
        await LoadAsync();
    }

    private async Task JoinAsync(HelpRequest? req)
    {
        if (req == null || _db.CurrentUser == null)
            return;

        req.AssignedVolunteerId = _db.CurrentUser.Id;
        req.AssignedVolunteerName = _db.CurrentUser.FullName;
        req.Status = "בטיפול";

        await _db.UpdateRequestAsync(req);
        await LoadAsync();
    }

    private async Task CompleteAsync(HelpRequest? req)
    {
        if (req == null)
            return;

        req.Status = "הושלם";
        await _db.UpdateRequestAsync(req);
        await LoadAsync();
    }

    private async Task DeleteAsync(HelpRequest? req)
    {
        if (req == null)
            return;

        await _db.DeleteRequestAsync(req);
        await LoadAsync();
    }
}