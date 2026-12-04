using SmartPlan.Core.ViewModels;

namespace SmartPlan.Mobile.Views;

/// <summary>
/// Lab 4: Demonstrates Navigation Architecture and receiving parameters
/// via [QueryProperty].
/// </summary>
// [Lab 4] صفحة تفاصيل المادة: تستقبل معامل "courseCode" القادم من مسار التنقل وتضعه في CourseCode
[QueryProperty(nameof(CourseCode), "courseCode")]
public partial class CourseDetailPage : ContentPage
{
    private readonly CourseDetailViewModel _vm;

    // عندما يمرر Shell المعامل من الرابط (?courseCode=CS342)، يضعه هنا فيُرسل فوراً إلى _vm.CourseCode
    public string CourseCode
    {
        get => _vm.CourseCode;
        set => _vm.CourseCode = value;
    }

    public CourseDetailPage(CourseDetailViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    // عند ظهور الصفحة نحمّل تفاصيل المادة كاملة بناءً على الرمز المستلم
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
