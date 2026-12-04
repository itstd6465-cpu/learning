using SmartPlan.Core.Models;
using SmartPlan.Core.ViewModels;

namespace SmartPlan.Tests;

/// <summary>
/// Lab 2: Automated verification of State Restoration and Draft persistence.
/// </summary>
// [Lab 2] اختبارات وحدة (xUnit) للتأكد من حفظ واسترجاع وتجاهل وحذف المسودات في الذاكرة.
public class DraftStoreTests
{
    // 1. التأكد أن المخزن يحفظ المسودة ويسترجعها بنفس البيانات
    [Fact]
    public async Task SaveDraft_StoresSnapshotAccurately()
    {
        var store = new FakeDraftStore();
        var snapshot = new DraftSnapshot(
            Version: DraftSnapshot.CurrentVersion,
            Title: "Midterm Study Plan",
            CourseCode: "CS342",
            Description: "Review Chapters 1 to 7",
            DueDate: DateTime.Today.AddDays(4),
            Difficulty: 4,
            SavedAtUtc: DateTime.UtcNow);

        await store.SaveDraftAsync(snapshot);

        var loaded = await store.LoadDraftAsync();
        Assert.NotNull(loaded);
        Assert.Equal("Midterm Study Plan", loaded.Title);
        Assert.Equal("CS342", loaded.CourseCode);
        Assert.Equal(4, loaded.Difficulty);
    }

    // 2. التأكد أن ViewModel يملأ الحقول ويظهر شريط الاسترجاع عند تحميل مسودة سابقة
    [Fact]
    public async Task RestoreDraft_PopulatesViewModelFields()
    {
        var store = new FakeDraftStore();
        var service = new ScriptedSmartPlanService();
        var savedDate = DateTime.Today.AddDays(5);

        await store.SaveDraftAsync(new DraftSnapshot(
            Version: DraftSnapshot.CurrentVersion,
            Title: "Unfinished Lab Report",
            CourseCode: "CS355",
            Description: "Normalize schemas",
            DueDate: savedDate,
            Difficulty: 5,
            SavedAtUtc: DateTime.UtcNow));

        var vm = new AddTaskViewModel(service, store);
        await vm.RestoreDraftAsync();

        Assert.True(vm.HasRestoredDraft);
        Assert.Equal("Unfinished Lab Report", vm.Title);
        Assert.Equal("CS355", vm.CourseCode);
        Assert.Equal(5, vm.Difficulty);
    }

    // 3. التأكد أن أمر DiscardDraftCommand يمسح المسودة من الشاشة ومن المخزن معاً
    [Fact]
    public async Task DiscardDraft_ClearsStoreAndViewModel()
    {
        var store = new FakeDraftStore();
        var service = new ScriptedSmartPlanService();

        await store.SaveDraftAsync(new DraftSnapshot(
            DraftSnapshot.CurrentVersion, "Draft Title", "CS342", "Desc", DateTime.Today, 3, DateTime.UtcNow));

        var vm = new AddTaskViewModel(service, store);
        await vm.RestoreDraftAsync();

        await vm.DiscardDraftCommand.ExecuteAsync(null);

        Assert.False(vm.HasRestoredDraft);
        Assert.Empty(vm.Title);
        Assert.Null(await store.LoadDraftAsync());
    }

    // 4. التأكد من تجاهل أي مسودة تحمل رقم إصدار قديم غير متوافق
    [Fact]
    public async Task RestoreDraft_IgnoresOldVersion()
    {
        var store = new FakeDraftStore();
        await store.SaveDraftAsync(new DraftSnapshot(0, "Old", "CS1", "", DateTime.Today, 3, DateTime.UtcNow));
        var vm = new AddTaskViewModel(new ScriptedSmartPlanService(), store);

        await vm.RestoreDraftAsync();

        Assert.False(vm.HasRestoredDraft);
        Assert.Empty(vm.Title);
    }

    // 5. التأكد أن الاستعادة تتم مرة واحدة فقط، والزيارات اللاحقة تحفظ النص الجديد الذي في الذاكرة
    [Fact]
    public async Task RestoreDraft_RunsOnce_AndKeepsTypedText()
    {
        var store = new FakeDraftStore();
        var vm = new AddTaskViewModel(new ScriptedSmartPlanService(), store);
        await vm.RestoreDraftAsync();
        vm.Title = "First";
        await vm.SaveDraftNowAsync();
        vm.Title = "Second";

        await vm.RestoreDraftAsync();

        Assert.Equal("Second", vm.Title);
        Assert.False(vm.HasRestoredDraft);
    }

    // 6. إذا أفرغت الطالبة الحقول وخرجت، يجب حذف المسودة القديمة من المخزن
    [Fact]
    public async Task SaveDraft_AfterFieldsCleared_RemovesStaleDraft()
    {
        var store = new FakeDraftStore();
        var vm = new AddTaskViewModel(new ScriptedSmartPlanService(), store);
        await vm.RestoreDraftAsync();
        vm.Title = "Typed";
        await vm.SaveDraftNowAsync();
        vm.Title = "";

        await vm.SaveDraftNowAsync();

        Assert.Null(await store.LoadDraftAsync());
    }

    // 7. إذا ذهب التطبيق للخلفية من الشاشة الرئيسية قبل فتح New Task، لا تُحذف المسودة السابقة
    [Fact]
    public async Task SaveDraft_BeforePageWasOpened_KeepsStoredDraft()
    {
        var store = new FakeDraftStore();
        await store.SaveDraftAsync(new DraftSnapshot(
            DraftSnapshot.CurrentVersion, "Keep me", "CS342", "", DateTime.Today, 3, DateTime.UtcNow));
        var vm = new AddTaskViewModel(new ScriptedSmartPlanService(), store);

        await vm.SaveDraftNowAsync();

        Assert.Equal("Keep me", (await store.LoadDraftAsync())?.Title);
    }
}
