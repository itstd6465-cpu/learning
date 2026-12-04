using SmartPlan.Core;
using SmartPlan.Mobile.Views;

namespace SmartPlan.Mobile;

/// <summary>
/// Lab 4: Shell navigation architecture and deep route registrations.
/// </summary>
// [Lab 4] هنا نسجّل الصفحات الفرعية التي ننتقل إليها برمجياً وليست ضمن شريط التبويبات السفلي.
public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // تسجيل مسار صفحة تفاصيل المادة (coursedetail) حتى ينجح GoToAsync("coursedetail?courseCode=...")
        Routing.RegisterRoute(Routes.CourseDetail, typeof(CourseDetailPage));
    }
}
