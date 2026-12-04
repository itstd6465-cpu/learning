using SmartPlan.Core.ViewModels;

namespace SmartPlan.Tests;

/// <summary>
/// Lab 4: navigation is tested with a fake navigator; no Shell is needed.
/// </summary>
// [Lab 4] اختبارات التنقل باستخدام FakeNavigationService بدون تشغيل Shell أو محاكي.
public class NavigationTests
{
    // 1. التأكد أن فتح المادة يرسل مسار coursedetail مع رمز المادة فقط
    [Fact]
    public async Task OpenCourse_GoesToDetail_PassingOnlyTheCode()
    {
        var nav = new FakeNavigationService();
        var vm = new StudentPlannerViewModel(new ScriptedSmartPlanService(), new InlineMainThread(), nav);

        await vm.OpenCourseCommand.ExecuteAsync("CS342");

        // نتحقق من الصيغة الحرفية للمسار حتى نكتشف أي تغيير غير مقصود في اسم المسار
        Assert.Equal("coursedetail?courseCode=CS342", nav.Routes.Single());
    }

    // 2. التأكد أن صفحة التفاصيل تحمّل بيانات المادة حسب الرمز ثم تنفذ الرجوع للخلف ".."
    [Fact]
    public async Task CourseDetail_LoadsByCode_ThenGoesBack()
    {
        var nav = new FakeNavigationService();
        var vm = new CourseDetailViewModel(new ScriptedSmartPlanService(), nav) { CourseCode = "CS355" };

        await vm.LoadAsync();
        await vm.GoBackCommand.ExecuteAsync(null);

        Assert.Equal("Database Systems", vm.Title);
        Assert.Equal("..", nav.Routes.Single());
    }
}
