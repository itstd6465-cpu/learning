using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartPlan.Core.Models;
using SmartPlan.Core.Services;

namespace SmartPlan.Core.ViewModels;

/// <summary>
/// Lab 2 &amp; Lab 5: Handles task creation with persistent draft restoration
/// and MVVM command validation (CanExecute).
/// </summary>
// [Lab 2 و Lab 5] هذا الـ ViewModel يدير شاشة "إضافة مهمة جديدة":
// 1) يحفظ المسودة ويستعيدها لو خرجت الطالبة أو أغلق النظام التطبيق (Lab 2).
// 2) يتحقق من الحقول ويعطّل زر الحفظ تلقائياً إذا كانت فارغة (Lab 5 و Lab 6).
public partial class AddTaskViewModel : ObservableObject
{
    private readonly ISmartPlanService _service; // خدمة حفظ المهمة النهائية
    private readonly IDraftStore _draftStore;    // خدمة حفظ/قراءة المسودة من ذاكرة الجهاز
    private CancellationTokenSource? _bannerCts; // توكن لإلغاء مؤقّت إخفاء شريط النجاح لو تكرر الحفظ بسرعة
    private bool _restoreAttempted;              // يضمن أن استعادة المسودة تحصل مرة واحدة فقط عند فتح الصفحة أول مرة

    // كلما تغيّر العنوان:
    // - نبلغ الخاصية المحسوبة CanSaveTask أنها تغيّرت ([NotifyPropertyChangedFor])
    // - ونعيد فحص زر الحفظ SaveTaskCommand هل يتفعل أو يتعطل ([NotifyCanExecuteChangedFor])
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSaveTask))]
    [NotifyCanExecuteChangedFor(nameof(SaveTaskCommand))]
    private string _title = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSaveTask))]
    [NotifyCanExecuteChangedFor(nameof(SaveTaskCommand))]
    private string _courseCode = "CS342";

    // رسائل الخطأ تعيش في الـ ViewModel (Lab 6) لكي نختبرها بالـ Unit Tests بدون الحاجة للواجهة
    [ObservableProperty]
    private string _titleError = string.Empty;

    [ObservableProperty]
    private string _courseCodeError = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private DateTime _dueDate = DateTime.Today.AddDays(7);

    [ObservableProperty]
    private int _difficulty = 3;

    // يظهر الشريط الأصفر "Draft restored" عندما تكون هذه الخاصية true
    [ObservableProperty]
    private bool _hasRestoredDraft;

    // يظهر الشريط الأخضر "Task saved successfully" عندما تكون هذه الخاصية true
    [ObservableProperty]
    private bool _hasSavedSuccess;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    // [Lab 5 & Lab 6] دوال partial يولّدها CommunityToolkit.Mvvm وتشتغل تلقائياً عند تغيير رمز المادة أو العنوان.
    // لاحظ: عند أول فتح للنموذج ما تظهرش أخطاء؛ الخطأ يظهر فقط بعد ما الطالبة تعدّل الحقل وتتركه فاضي.
    partial void OnCourseCodeChanged(string value) =>
        CourseCodeError = string.IsNullOrWhiteSpace(value) ? "Course code is required" : string.Empty;

    partial void OnTitleChanged(string value)
    {
        TitleError = string.IsNullOrWhiteSpace(value) ? "Title is required" : string.Empty;
        if (!string.IsNullOrWhiteSpace(value))
        {
            // أول ما تبدأ تكتب عنواناً جديداً، نخفي شريط النجاح القديم
            HasSavedSuccess = false;
        }
    }

    // شرط السماح بالحفظ: لازم العنوان ورمز المادة ما يكونوش فاضيين
    public bool CanSaveTask =>
        !string.IsNullOrWhiteSpace(Title) && !string.IsNullOrWhiteSpace(CourseCode);

    public AddTaskViewModel(ISmartPlanService service, IDraftStore draftStore)
    {
        _service = service;
        _draftStore = draftStore;
    }

    // [Lab 2] استرجاع المسودة المحفوظة مرة واحدة فقط في الجلسة عند أول زيارة للصفحة.
    // لو رجعت للصفحة لاحقاً، تبقى البيانات الحالية اللي في الذاكرة زي ما هي.
    public async Task RestoreDraftAsync()
    {
        if (_restoreAttempted) return;
        _restoreAttempted = true;

        var draft = await _draftStore.LoadDraftAsync();
        // لا نستعيد إلا المسودة التي يطابق رقم إصدارها CurrentVersion
        if (draft?.Version == DraftSnapshot.CurrentVersion)
        {
            Title = draft.Title ?? string.Empty;
            CourseCode = draft.CourseCode ?? string.Empty;
            Description = draft.Description ?? string.Empty;
            TitleError = string.Empty; // مسودة مستعادة لا تعني خطأ إدخال
            CourseCodeError = string.Empty;
            DueDate = draft.DueDate;
            Difficulty = draft.Difficulty;
            HasRestoredDraft = true;
            HasSavedSuccess = false;
            StatusMessage = $"Draft restored from {draft.SavedAtUtc.ToLocalTime():HH:mm:ss}";
        }
    }

    // [Lab 1 & Lab 2] تُستدعى عند ذهاب التطبيق للخلفية (Stopped/Deactivated) أو عند مغادرة الصفحة (OnDisappearing)
    public async Task SaveDraftNowAsync()
    {
        if (string.IsNullOrWhiteSpace(Title) && string.IsNullOrWhiteSpace(Description))
        {
            // إذا مسحت الطالبة كل الحقول بعد فتح الصفحة، نحذف المسودة القديمة من الجهاز حتى ما ترجعش بالغلط.
            // أما لو لم تُفتح الصفحة أصلاً (_restoreAttempted = false)، نترك المسودة المحفوظة سليمة.
            if (_restoreAttempted)
            {
                await _draftStore.ClearDraftAsync();
                HasRestoredDraft = false;
            }
            return;
        }

        // نلتقط نسخة حالية من النموذج ونحفظها
        var snapshot = new DraftSnapshot(
            DraftSnapshot.CurrentVersion,
            Title,
            CourseCode,
            Description,
            DueDate,
            Difficulty,
            DateTime.UtcNow);

        await _draftStore.SaveDraftAsync(snapshot);
    }

    // [Lab 2] زر Discard في الشريط الأصفر: يمسح المسودة من الذاكرة ومن الشاشة
    [RelayCommand]
    public async Task DiscardDraftAsync()
    {
        await _draftStore.ClearDraftAsync();
        Title = string.Empty;
        Description = string.Empty;
        TitleError = string.Empty;
        HasRestoredDraft = false;
        HasSavedSuccess = false;
        StatusMessage = "Draft discarded.";
    }

    // [Lab 5] أمر الحفظ المربوط بالزر: يتفعل تلقائياً فقط عندما CanSaveTask ترجع true
    [RelayCommand(CanExecute = nameof(CanSaveTask))]
    private async Task SaveTaskAsync()
    {
        if (!CanSaveTask) return; // حماية إضافية لأن الكود قد يستدعي ExecuteAsync مباشرة في الاختبارات

        var savedTitle = Title.Trim();
        var newTask = new AcademicTaskItem
        {
            Title = savedTitle,
            CourseCode = CourseCode.Trim(),
            Description = Description.Trim(),
            DueDate = DueDate,
            Difficulty = Difficulty,
            Priority = Difficulty >= 4 ? "High" : "Medium",
            IsCompleted = false
        };

        // نحفظ المهمة ثم نمسح المسودة لأن المهمة اكتملت خلاص
        await _service.AddTaskAsync(newTask);
        await _draftStore.ClearDraftAsync();

        // نظهر شريط النجاح الأخضر ونفرّغ النموذج للاستخدام التالي بدون إظهار رسالة خطأ
        HasRestoredDraft = false;
        HasSavedSuccess = true;
        StatusMessage = $"Task \"{savedTitle}\" saved successfully!";
        Title = string.Empty;
        Description = string.Empty;
        TitleError = string.Empty; // تفريغ الحقل بعد الحفظ ليس خطأ من الطالبة

        // نخفي شريط النجاح الأخضر تلقائياً بعد 3 ثوانٍ بدون تعطيل الأمر
        _ = AutoHideSuccessBannerAsync();
    }

    private async Task AutoHideSuccessBannerAsync()
    {
        _bannerCts?.Cancel();
        _bannerCts = new CancellationTokenSource();
        var ct = _bannerCts.Token;

        try
        {
            await Task.Delay(3000, ct);
            HasSavedSuccess = false;
        }
        catch (OperationCanceledException)
        {
            // متوقع إذا ضغطت الطالبة حفظاً جديداً قبل مرور 3 ثوانٍ
        }
    }
}
