using Microsoft.Extensions.Logging;
using SmartPlan.Core.Services;
using SmartPlan.Core.ViewModels;
using SmartPlan.Mobile.Services;
using SmartPlan.Mobile.Views;

namespace SmartPlan.Mobile;

// [Lab 6] نقطة انطلاق التطبيق ومكان تسجيل جميع الخدمات والـ ViewModels والصفحات في حاوية حقن الاعتماديات (DI Container).
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>() // ربط التطبيق الرئيسي بكلاس App
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // [Lab 6] تسجيل الاعتماديات:
        // AddSingleton = نسخة واحدة مشتركة طوال عمر التطبيق
        // AddTransient = نسخة جديدة في كل مرة تُطلب فيها الصفحة

        // 1) الخدمات الأساسية (ربط كل واجهة من Core بتنفيذها في Mobile)
        builder.Services.AddSingleton<IDraftStore, MauiDraftStore>();
        builder.Services.AddSingleton<IMainThread, MauiMainThread>();
        builder.Services.AddSingleton<INavigationService, ShellNavigation>();
        builder.Services.AddSingleton<ISmartPlanService, LocalSmartPlanService>();

        // 2) الـ ViewModels
        builder.Services.AddTransient<StudentHomeViewModel>();
        builder.Services.AddTransient<StudentPlannerViewModel>();
        // [Lab 2] مهم جداً: AddTaskViewModel مسجل Singleton لتشترك الصفحة مع App.xaml.cs في نفس النسخة عند الحفظ التلقائي
        builder.Services.AddSingleton<AddTaskViewModel>();
        builder.Services.AddTransient<CourseDetailViewModel>();

        // 3) الصفحات (Views)
        builder.Services.AddTransient<StudentHomePage>();
        builder.Services.AddTransient<StudentPlannerPage>();
        builder.Services.AddTransient<AddTaskModalPage>();
        builder.Services.AddTransient<CourseDetailPage>();
        builder.Services.AddTransient<BenchmarkPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
