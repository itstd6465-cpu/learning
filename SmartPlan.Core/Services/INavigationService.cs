namespace SmartPlan.Core.Services;

/// <summary>
/// Lab 4: ViewModels navigate through this interface, never through Shell.Current.
/// </summary>
// [Lab 4 و Lab 6] واجهة التنقل: الـ ViewModel يتنقل عبر هذه الواجهة ولا يلمس Shell.Current مباشرة حتى نقدر نختبره بدون شاشة.
public interface INavigationService
{
    Task GoToAsync(string route); // الانتقال لمسار صفحة معين (مع إمكانية تمرير معاملات مثل ?courseCode=CS342)
    Task GoBackAsync();           // الرجوع للصفحة السابقة
}
