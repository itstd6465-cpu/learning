using SmartPlan.Core.Models;
using SmartPlan.Core.ViewModels;

namespace SmartPlan.Tests;

/// <summary>
/// Lab 7: Automated verification of Concurrency, Cancellation, and "Latest Only" pattern.
/// </summary>
// [Lab 7] اختبارات التزامن والإلغاء: تتحقق من عدم تداخل الردود المتأخرة، وإلغاء البحث، وتحديث التقدم.
public class PlannerConcurrencyTests
{
    // 1. اختبار سباق الطلبات (Latest Only): لو رجع رد طلب قديم متأخراً، لا يستبدل نتائج الطلب الأحدث
    [Fact]
    public async Task OutOfOrderResponses_LatestOnlyPattern_PreventsStaleOverwrite()
    {
        // تجهيز البيئة الوهمية
        var service = new ScriptedSmartPlanService();
        var mainThread = new InlineMainThread();
        var vm = new StudentPlannerViewModel(service, mainThread, new FakeNavigationService());

        // بدء البحث الأول البطيء ("slow")
        vm.Query = "slow";
        var firstSearch = vm.SearchCommand.ExecuteAsync(null);

        // بدء البحث الثاني السريع ("fast") قبل ما يرد الأول
        vm.Query = "fast";
        var secondSearch = vm.SearchCommand.ExecuteAsync(null);

        // وصول نتيجة البحث السريع أولاً
        var fastResults = new List<CourseItem> { new() { Id = 99, Code = "FAST", Title = "Fast Course" } };
        service.GateFor("fast").SetResult(fastResults);
        await secondSearch;

        Assert.Equal(fastResults, vm.Courses);

        // الآن يصل رد البحث البطيء القديم متأخراً!
        var slowResults = new List<CourseItem> { new() { Id = 1, Code = "SLOW", Title = "Slow Course" } };
        service.GateFor("slow").SetResult(slowResults);
        await firstSearch;

        // التحقق: يجب أن تظل الشاشة تعرض نتائج "fast" وتتجاهل الرد القديم تماماً
        Assert.Equal(fastResults, vm.Courses);
        Assert.Equal("Found 1 courses", vm.Status);
        Assert.False(vm.IsBusy);
    }

    // 2. اختبار مغادرة الصفحة: استدعاء OnLeaving يلغي البحث الجاري عبر CancellationToken
    [Fact]
    public async Task OnLeaving_CancelsInFlightSearch()
    {
        var service = new ScriptedSmartPlanService { HonorCancellation = true };
        var mainThread = new InlineMainThread();
        var vm = new StudentPlannerViewModel(service, mainThread, new FakeNavigationService())
        {
            Query = "pending"
        };

        var searchTask = vm.SearchCommand.ExecuteAsync(null);
        Assert.True(vm.IsBusy);

        // محاكاة خروج الطالبة من الصفحة
        vm.OnLeaving();

        // البوابة لم تُفتح يدوياً: التوكن وحده هو من أنهى البحث بالإلغاء
        await searchTask.WaitAsync(TimeSpan.FromSeconds(2));

        Assert.Equal("Search canceled", vm.Status);
        Assert.False(vm.IsBusy);
    }

    // 3. اختبار تغيير كلمة البحث: كتابة كلمة جديدة تلغي البحث السابق الجاري فوراً
    [Fact]
    public async Task TypingNewQuery_CancelsInFlightSearch()
    {
        var service = new ScriptedSmartPlanService { HonorCancellation = true };
        var vm = new StudentPlannerViewModel(service, new InlineMainThread(), new FakeNavigationService())
        {
            Query = "pending"
        };
        var searchTask = vm.SearchCommand.ExecuteAsync(null);

        vm.Query = "other";
        await searchTask.WaitAsync(TimeSpan.FromSeconds(2));

        Assert.Equal("Search canceled", vm.Status);
        Assert.False(vm.IsBusy);
    }

    // 4. اختبار توليد الجدول: يرسل نسب التقدم إلى Progress ويكمل الجلسات بنجاح
    [Fact]
    public async Task GenerateSchedule_ReportsProgressAndCompletes()
    {
        var service = new ScriptedSmartPlanService();
        var mainThread = new InlineMainThread();
        var vm = new StudentPlannerViewModel(service, mainThread, new FakeNavigationService());

        var seen = new List<string>();
        vm.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(vm.Progress)) seen.Add(vm.Progress); };

        await vm.GenerateScheduleCommand.ExecuteAsync(null);

        Assert.False(vm.IsBusy);
        Assert.Single(vm.SmartSessions);
        Assert.Contains("Building schedule: 50%", seen);
        Assert.Equal([50, 100], service.ReportedProgress);
        Assert.Contains("Generated 1 revision sessions", vm.Status);
    }
}
