using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartPlan.Core.Models;
using SmartPlan.Core.Services;

namespace SmartPlan.Core.ViewModels;

/// <summary>
/// Lab 5 &amp; Lab 7: Search and Smart Schedule generation.
/// Implements CancellationToken cancellation, "Latest Only" race-condition guard,
/// and heavy Task.Run computation with IMainThread progress reporting.
/// </summary>
// [Lab 5 و Lab 7] يدير شاشة المخطط (Planner): البحث في المواد + توليد جدول المذاكرة + الانتقال لتفاصيل المادة.
public partial class StudentPlannerViewModel : ObservableObject
{
    private readonly ISmartPlanService _service;
    private readonly IMainThread _mainThread;
    private readonly INavigationService _nav;
    private CancellationTokenSource? _cts; // للتحكم بإلغاء البحث أو الجدولة الجارية
    private bool _loaded;                  // حتى لا نعيد تحميل القائمة الأصلية ونمسح نتائج البحث عند الرجوع من صفحة التفاصيل

    [ObservableProperty]
    private string _query = string.Empty; // نص البحث المكتوب في SearchBar

    [ObservableProperty]
    private IReadOnlyList<CourseItem> _courses = []; // قائمة المواد المعروضة

    [ObservableProperty]
    private IReadOnlyList<StudySessionItem> _smartSessions = []; // جلسات الجدول الذكي المولّدة

    [ObservableProperty]
    private bool _isBusy; // لتشغيل وإيقاف دائرة التحميل (ActivityIndicator)

    [ObservableProperty]
    private string _status = "Ready"; // رسالة الحالة الحالية

    [ObservableProperty]
    private string _progress = string.Empty; // نسبة التقدم مثل Building schedule: 50%

    [ObservableProperty]
    private double _dailyHours = 3.0; // ساعات الدراسة اليومية المستخدمة في حساب الجدول

    public StudentPlannerViewModel(ISmartPlanService service, IMainThread mainThread, INavigationService nav)
    {
        _nav = nav;
        _service = service;
        _mainThread = mainThread;
    }

    // [Lab 7] بمجرد ما الطالبة تغيّر كلمة البحث، نلغي أي طلب بحث قديم ما زال يشتغل في الخلفية
    partial void OnQueryChanged(string value)
    {
        _cts?.Cancel();
    }

    // [Lab 7] تُستدعى عند مغادرة الصفحة (OnDisappearing) لإلغاء أي عملية جارية وتوفير البطارية والمعالج
    public void OnLeaving()
    {
        _cts?.Cancel();
    }

    // تحميل القائمة أول مرة فقط
    public async Task InitializeAsync()
    {
        if (_loaded) return; // يحافظ على نتائج البحث لو رجعت الطالبة من صفحة تفاصيل المادة
        Courses = await _service.GetCoursesAsync();
        _loaded = true;
    }

    // [Lab 4] عند الضغط على مادة: نمرر رمز المادة فقط في المسار، ولا نمرر الكائن كاملاً
    [RelayCommand]
    private Task OpenCourseAsync(string code) =>
        _nav.GoToAsync($"{Routes.CourseDetail}?courseCode={Uri.EscapeDataString(code)}");

    // [Lab 7] AllowConcurrentExecutions = true يسمح ببدء بحث جديد فوراً بدون انتظار انتهاء البحث القديم
    [RelayCommand(AllowConcurrentExecutions = true)]
    public async Task SearchAsync()
    {
        // نلغي البحث السابق إن وُجد وننشئ توكن جديداً لهذا البحث
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var cts = _cts; // نحتفظ بنسخة محلية من مرجع هذا الطلب لنقارن بها لاحقاً
        var ct = cts.Token;

        IsBusy = true;
        Status = "Searching courses...";
        Progress = string.Empty;

        try
        {
            var results = await _service.SearchCoursesAsync(Query, ct);

            // [Lab 7 - Latest Only Pattern]
            // نتأكد أن هذا الرد يخص أحدث طلب فعلاً (cts == _cts)، فلو رجع رد قديم متأخر نتجاهله ولا نستبدل الشاشة!
            if (cts == _cts)
            {
                Courses = results;
                Status = $"Found {results.Count} courses";
            }
        }
        catch (OperationCanceledException)
        {
            // إذا تم إلغاء أحدث طلب (مثلاً عند المغادرة أو كتابة حرف جديد)، نحدّث الحالة بأمان
            if (cts == _cts)
            {
                Status = "Search canceled";
            }
        }
        catch (Exception ex)
        {
            if (cts == _cts)
            {
                Status = $"Error: {ex.Message}";
            }
        }
        finally
        {
            // نوقف مؤشر التحميل فقط لو هذا الطلب هو الأحدث
            if (cts == _cts)
            {
                IsBusy = false;
            }
        }
    }

    // [Lab 7] توليد جدول المذاكرة: الحساب يتم في الخلفية (Task.Run) وتحديثات النسبة ترجع للواجهة عبر IMainThread
    [RelayCommand]
    public async Task GenerateScheduleAsync()
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var cts = _cts;
        var ct = cts.Token;

        IsBusy = true;
        Status = "Generating study plan...";
        Progress = "Starting...";

        try
        {
            var sessions = await _service.GenerateSmartScheduleAsync(
                DailyHours,
                ct,
                pct => _mainThread.InvokeAsync(() =>
                {
                    // نمرر Func<int, Task> حتى ينتظر الـ Task في الخلفية انتهاء تحديث الشاشة على الـ MainThread بدون async void
                    if (cts == _cts) Progress = $"Building schedule: {pct}%";
                }));

            if (cts == _cts)
            {
                SmartSessions = sessions;
                Status = $"Generated {sessions.Count} revision sessions";
            }
        }
        catch (OperationCanceledException)
        {
            if (cts == _cts)
            {
                Status = "Generation canceled";
            }
        }
        catch (Exception ex)
        {
            if (cts == _cts)
            {
                Status = $"Error: {ex.Message}";
            }
        }
        finally
        {
            if (cts == _cts)
            {
                IsBusy = false;
                Progress = string.Empty;
            }
        }
    }
}
