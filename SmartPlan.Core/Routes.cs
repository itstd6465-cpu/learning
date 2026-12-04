namespace SmartPlan.Core;

/// <summary>Lab 4: every route name in the app, in one place.</summary>
// [Lab 4] نجمع أسماء كل المسارات (Routes) في مكان واحد لتفادي الأخطاء الإملائية عند التنقل بين الصفحات.
public static class Routes
{
    // الصفحات الرئيسية المثبتة في شريط التبويبات السفلي داخل AppShell.xaml
    public const string Home = "home";
    public const string Planner = "planner";
    public const string AddTask = "addtask";
    public const string Benchmark = "benchmark";

    // صفحة فرعية ننتقل إليها برمجياً ومسجلة داخل AppShell.xaml.cs
    public const string CourseDetail = "coursedetail";

    // رمز الرجوع خطوة للخلف في مكدس التنقل (Back Stack)
    public const string Back = "..";
}
