using SmartPlan.Core.ViewModels;

namespace SmartPlan.Mobile.Views;

// [Lab 2 و Lab 3 و Lab 5] شاشة إضافة مهمة جديدة.
// لاحظ نظافة الـ Code-Behind: دورها فقط تمرير أحداث ظهور واختفاء الصفحة إلى الـ ViewModel، وكل التحقق والحفظ داخل AddTaskViewModel.
public partial class AddTaskModalPage : ContentPage
{
    private readonly AddTaskViewModel _vm;

    public AddTaskModalPage(AddTaskViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    // [Lab 2] عند فتح الصفحة: استرجاع المسودة المحفوظة إن وُجدت (مرة واحدة في الجلسة)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.RestoreDraftAsync();
    }

    // [Lab 2] عند مغادرة التبويب: نقطة حفظ إضافية للمسودة لو كانت الطالبة قد بدأت بالكتابة
    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        await _vm.SaveDraftNowAsync();
    }
}
