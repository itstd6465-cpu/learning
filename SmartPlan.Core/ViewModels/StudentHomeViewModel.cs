using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartPlan.Core.Models;
using SmartPlan.Core.Services;

namespace SmartPlan.Core.ViewModels;

/// <summary>
/// Lab 1 &amp; Lab 5: Student Home dashboard with daily metrics and Pomodoro focus.
/// </summary>
// [Lab 5] هذا الـ ViewModel مسؤول عن بيانات الشاشة الرئيسية (Dashboard).
// يرث من ObservableObject حتى تنبّه الواجهة تلقائياً عند تغيير أي خاصية.
public partial class StudentHomeViewModel : ObservableObject
{
    private readonly ISmartPlanService _service; // حقن خدمة البيانات (Lab 6)

    // خصائص بيانات الطالبة المعروضة في البطاقة الزرقاء أعلى الصفحة
    [ObservableProperty]
    private string _studentGreeting = "Welcome, Shahd";

    [ObservableProperty]
    private string _studentIdBadge = "ID: 6465";

    [ObservableProperty]
    private string _todayDateText = DateTime.Today.ToString("dddd, MMM dd");

    [ObservableProperty]
    private string _streakText = "🔥 7-Day Study Streak";

    // خصائص بطاقة الإحصائيات (نسبة الإنجاز وساعات الدراسة)
    [ObservableProperty]
    private double _todayProgressRatio = 0.65;

    [ObservableProperty]
    private string _todayProgressPercentage = "65%";

    [ObservableProperty]
    private string _tasksCompletedSummary = "5 / 8 Completed";

    [ObservableProperty]
    private string _studyHoursSummary = "3.2h / 4.0h";

    // خصائص مؤقّت البومودورو (Pomodoro)
    [ObservableProperty]
    private string _pomodoroDisplay = "25:00";

    [ObservableProperty]
    private bool _isPomodoroActive;

    // ObservableCollection: قائمة ذكية تُحدّث الشاشة تلقائياً كلما أضفنا أو حذفنا عنصراً
    public ObservableCollection<StudySessionItem> TodaySessions { get; } = new();

    public StudentHomeViewModel(ISmartPlanService service)
    {
        _service = service;
    }

    // تُستدعى عند فتح الشاشة (في OnAppearing) لتحميل جلسات اليوم والمهام الجديدة التي أضافتها الطالبة
    public async Task LoadAsync()
    {
        TodaySessions.Clear();

        // 3 جلسات أساسية افتراضية للعرض
        TodaySessions.Add(new StudySessionItem
        {
            Id = 1,
            CourseCode = "CS342",
            TopicTitle = "Mobile App Architecture & Lab 07",
            ScheduledDate = DateTime.Today,
            DurationMinutes = 50,
            IsCompleted = true
        });
        TodaySessions.Add(new StudySessionItem
        {
            Id = 2,
            CourseCode = "CS355",
            TopicTitle = "Database Indexing & B-Trees",
            ScheduledDate = DateTime.Today,
            DurationMinutes = 45,
            IsCompleted = false
        });
        TodaySessions.Add(new StudySessionItem
        {
            Id = 3,
            CourseCode = "MA210",
            TopicTitle = "Linear Algebra Eigenvalues Revision",
            ScheduledDate = DateTime.Today,
            DurationMinutes = 40,
            IsCompleted = false
        });

        // نجلب المهام التي أضيفت حديثاً من شاشة New Task (ما بعد أول 3 مهام افتراضية) ونعرضها في جدول اليوم
        var tasks = await _service.GetTasksAsync();
        foreach (var task in tasks.Skip(3))
        {
            TodaySessions.Add(new StudySessionItem
            {
                Id = 100 + task.Id,
                CourseCode = task.CourseCode,
                TopicTitle = task.Title,
                ScheduledDate = task.DueDate,
                DurationMinutes = 45,
                IsCompleted = task.IsCompleted
            });
        }
    }

    // [Lab 5] أمر مربوط بزر Start Focus في الشاشة يبدّل حالة التركيز ويغيّر النص
    [RelayCommand]
    private void TogglePomodoro()
    {
        IsPomodoroActive = !IsPomodoroActive;
        PomodoroDisplay = IsPomodoroActive ? "Focusing · 24:59" : "25:00";
    }
}
