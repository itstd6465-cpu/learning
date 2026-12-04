using SmartPlan.Core.ViewModels;

namespace SmartPlan.Tests;

/// <summary>
/// Lab 5: MVVM State validation and CanExecute command verification.
/// </summary>
// [Lab 5 و Lab 6] اختبارات التحقق من حالة النموذج وزر الحفظ ورسائل الخطأ في ViewModel.
public class ValidationMvvmTests
{
    // 1. زر الحفظ معطّل عندما يكون العنوان فارغاً
    [Fact]
    public void SaveTaskCommand_DisabledWhenTitleIsEmpty()
    {
        var store = new FakeDraftStore();
        var service = new ScriptedSmartPlanService();
        var vm = new AddTaskViewModel(service, store)
        {
            Title = "",
            CourseCode = "CS342"
        };

        Assert.False(vm.CanSaveTask);
        Assert.False(vm.SaveTaskCommand.CanExecute(null));
    }

    // 2. زر الحفظ مفعّل عندما يمتلئ العنوان ورمز المادة
    [Fact]
    public void SaveTaskCommand_EnabledWhenTitleAndCourseProvided()
    {
        var store = new FakeDraftStore();
        var service = new ScriptedSmartPlanService();
        var vm = new AddTaskViewModel(service, store)
        {
            Title = "Complete Lab 07",
            CourseCode = "CS342"
        };

        Assert.True(vm.CanSaveTask);
        Assert.True(vm.SaveTaskCommand.CanExecute(null));
    }

    // 3. مسح العنوان يظهر "Title is required" وكتابة حرف يمسح الرسالة
    [Fact]
    public void Title_Cleared_ShowsMessage_AndTypingClearsIt()
    {
        var vm = new AddTaskViewModel(new ScriptedSmartPlanService(), new FakeDraftStore());
        Assert.Empty(vm.TitleError); // النموذج قبل التعديل لا يظهر أخطاء

        vm.Title = "x";
        vm.Title = "";
        Assert.Equal("Title is required", vm.TitleError);

        vm.Title = "y";
        Assert.Empty(vm.TitleError);
    }

    // 4. تغيير العنوان يُبلّغ الواجهة بتغيّر CanSaveTask وحالة زر SaveTaskCommand
    [Fact]
    public void Title_Changed_NotifiesCanSaveTaskAndCommand()
    {
        var vm = new AddTaskViewModel(new ScriptedSmartPlanService(), new FakeDraftStore());
        bool property = false, command = false;
        vm.PropertyChanged += (_, e) => property |= e.PropertyName == nameof(vm.CanSaveTask);
        vm.SaveTaskCommand.CanExecuteChanged += (_, _) => command = true;

        vm.Title = "x";

        Assert.True(property);
        Assert.True(command);
    }

    // 5. تنفيذ الأمر مباشرة والنموذج غير صالح لا يحفظ أي شيء
    [Fact]
    public async Task SaveTaskCommand_InvalidForm_StoresNothing()
    {
        var service = new ScriptedSmartPlanService();
        var vm = new AddTaskViewModel(service, new FakeDraftStore());

        await vm.SaveTaskCommand.ExecuteAsync(null);

        Assert.Empty(service.Added);
        Assert.False(vm.HasSavedSuccess);
    }

    // 6. عند الحفظ الصحيح: تُحفظ المهمة، يظهر شريط النجاح، ويُفرّغ النموذج بدون رسالة خطأ
    [Fact]
    public async Task SaveTaskCommand_SavesTaskClearsFormAndSetsSuccessBanner()
    {
        var store = new FakeDraftStore();
        var service = new ScriptedSmartPlanService();
        var vm = new AddTaskViewModel(service, store)
        {
            Title = "Midterm Review",
            CourseCode = "CS342"
        };

        await vm.SaveTaskCommand.ExecuteAsync(null);

        Assert.True(vm.HasSavedSuccess);
        Assert.False(vm.HasRestoredDraft);
        Assert.Contains("Midterm Review", vm.StatusMessage);
        Assert.Empty(vm.Title);
        Assert.Empty(vm.TitleError);
        Assert.Equal("Midterm Review", service.Added.Single().Title);
    }
}
