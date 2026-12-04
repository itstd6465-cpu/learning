using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartPlan.Core.Models;
using SmartPlan.Core.Services;

namespace SmartPlan.Core.ViewModels;

/// <summary>
/// Lab 4: Demonstrates Navigation Architecture and receiving parameters
/// via [QueryProperty].
/// </summary>
// [Lab 4] هذا الـ ViewModel مسؤول عن شاشة تفاصيل المادة.
// الفكرة الأساسية: شاشة Planner ترسل فقط رمز المادة (CourseCode) في الرابط، وهذه الشاشة تحمّل بقية التفاصيل بنفسها.
public partial class CourseDetailViewModel : ObservableObject
{
    private readonly ISmartPlanService _service; // خدمة جلب البيانات
    private readonly INavigationService _nav;    // خدمة التنقل (بدون لمس Shell مباشرة)

    // رمز المادة الذي تستقبله الصفحة عبر [QueryProperty]
    [ObservableProperty]
    private string _courseCode = string.Empty;

    // خصائص تفاصيل المادة المعروضة في البطاقة
    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _instructor = string.Empty;

    [ObservableProperty]
    private string _room = string.Empty;

    [ObservableProperty]
    private string _schedule = string.Empty;

    [ObservableProperty]
    private int _difficulty = 3;

    [ObservableProperty]
    private int _enrolledStudents = 95;

    [ObservableProperty]
    private string _colorHex = "#4F46E5";

    public CourseDetailViewModel(ISmartPlanService service, INavigationService nav)
    {
        _service = service;
        _nav = nav;
    }

    // [Lab 4] أمر زر الرجوع: يرجع خطوة واحدة للخلف عبر واجهة INavigationService
    [RelayCommand]
    private Task GoBackAsync() => _nav.GoBackAsync();

    // [Lab 4] الصفحة استلمت رمز المادة فقط، لذا تحمّل بيانات المادة الكاملة عند ظهور الصفحة (OnAppearing)
    public async Task LoadAsync()
    {
        var code = CourseCode;

        // نبحث عن المادة المطابقة للرمز (مع تجاهل حالة الأحرف الكبيرة/الصغيرة)
        var courses = await _service.GetCoursesAsync();
        var found = courses.FirstOrDefault(c => c.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
        if (found is not null)
        {
            Title = found.Title;
            Instructor = found.Instructor;
            Room = found.Room;
            Schedule = found.Schedule;
            Difficulty = found.Difficulty;
            EnrolledStudents = found.EnrolledStudents;
            ColorHex = found.ColorHex;
        }
        else
        {
            // في حال تم تمرير رمز مادة غير موجود، نعرض رسالة واضحة بدل ترك الشاشة فارغة
            Title = "Course not found";
        }
    }
}
