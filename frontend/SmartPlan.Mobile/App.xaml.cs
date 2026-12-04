using System.Diagnostics;
using SmartPlan.Core.ViewModels;

namespace SmartPlan.Mobile;

/// <summary>
/// Lab 1: Hooks and logs the six window lifecycle events.
/// Implements draft save point on Stopped/Deactivated.
/// </summary>
// [Lab 1] هنا تبدأ نافذة التطبيق وتُسجّل أحداث دورة الحياة الستة (Lifecycle Events).
// الفكرة الأساسية في Lab 1: تطبيق الموبايل يمكن أن يوقفه نظام أندرويد أو يقتله في أي لحظة لتوفير الذاكرة أو البطارية.
public partial class App : Application
{
    private readonly IServiceProvider _services; // مزوّد الخدمات (DI) لنصل منه إلى AddTaskViewModel عند الحفظ التلقائي

    public App(IServiceProvider services)
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light; // تثبيت الثيم الفاتح لوضوح التصميم
        _services = services;
    }

    // هذه الدالة تُنشئ نافذة التطبيق الرئيسية وتربطها بـ AppShell
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell())
        {
            Title = "SmartPlan — Smart Student Planner (Labs 1-7)"
        };

#if WINDOWS
        // تحديد مقاس قريب من شاشة الهاتف عند التشغيل على ويندوز
        window.Width = 440;
        window.Height = 860;
#endif

        // [Lab 1] ربط الأحداث الستة لدورة حياة النافذة:
        window.Created += (s, e) => LogLifecycle("Created");     // 1. عند إنشاء النافذة أول مرة
        window.Activated += (s, e) => LogLifecycle("Activated"); // 2. عندما تصبح النافذة نشطة أمام المستخدم
        window.Deactivated += (s, e) =>                          // 3. عندما تفقد التركيز (بداية الخروج أو إشعار)
        {
            LogLifecycle("Deactivated");
            AutoSaveDraftOnBackground(); // [Lab 1 و Lab 2] نقطة حفظ آمنة أولى للمسودة
        };
        window.Stopped += (s, e) =>                              // 4. عندما يختفي التطبيق تماماً في الخلفية
        {
            LogLifecycle("Stopped");
            AutoSaveDraftOnBackground(); // [Lab 1 و Lab 2] نقطة حفظ آمنة مضمونة قبل أن يقتل النظام التطبيق
        };
        window.Resumed += (s, e) => LogLifecycle("Resumed");     // 5. عند رجوع الطالبة للتطبيق من الخلفية
        window.Destroying += (s, e) => LogLifecycle("Destroying"); // 6. عند التدمير — لكن لا نعتمد عليه للحفظ لأن النظام قد يقتل العملية بدونه!

        return window;
    }

    // طباعة الوقت الدقيق واسم الحدث في نافذة Output -> Debug
    private static void LogLifecycle(string eventName)
    {
        Debug.WriteLine($"[Lifecycle] {DateTime.Now:HH:mm:ss.fff} {eventName}");
    }

    // استدعاء حفظ المسودة تلقائياً من AddTaskViewModel (المسجل كـ Singleton في MauiProgram)
    private void AutoSaveDraftOnBackground()
    {
        try
        {
            var addTaskVm = _services.GetService<AddTaskViewModel>();
            if (addTaskVm is not null)
            {
                _ = addTaskVm.SaveDraftNowAsync();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Lifecycle] AutoSave draft warning: {ex.Message}");
        }
    }
}
