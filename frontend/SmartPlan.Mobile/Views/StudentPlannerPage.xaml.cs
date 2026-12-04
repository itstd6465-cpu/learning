using SmartPlan.Core.Models;
using SmartPlan.Core.ViewModels;

namespace SmartPlan.Mobile.Views;

// [Lab 4 و Lab 7] شاشة المخطط (Planner): تبحث عن المواد، تولّد الجدول، وتنقل لصفحة التفاصيل عند الضغط على مادة.
public partial class StudentPlannerPage : ContentPage
{
    private readonly StudentPlannerViewModel _vm;

    public StudentPlannerPage(StudentPlannerViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    // عند ظهور الصفحة: تحميل قائمة المواد (مرة واحدة فقط حتى لا تضيع نتائج البحث لو رجعت من التفاصيل)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.InitializeAsync();
    }

    // [Lab 7] عند مغادرة الصفحة نلغي أي بحث أو جدولة جارية في الخلفية
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _vm.OnLeaving();
    }

    // [Lab 4] عند اختيار مادة من القائمة:
    private async void OnCourseSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is CourseItem selected)
        {
            // نلغي التحديد البصري حتى نقدر نضغط نفس المادة لاحقاً لو رجعنا
            ((CollectionView)sender).SelectedItem = null;

            // نرسل رمز المادة فقط (selected.Code) للـ ViewModel ليفتح صفحة التفاصيل.
            // فحص CanExecute يمنع فتح نفس الصفحة مرتين لو ضغطت الطالبة بسرعة مرتين.
            if (_vm.OpenCourseCommand.CanExecute(selected.Code))
                await _vm.OpenCourseCommand.ExecuteAsync(selected.Code);
        }
    }
}
