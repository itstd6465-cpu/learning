using System.Diagnostics;
using SmartPlan.Core;
using SmartPlan.Core.Services;

namespace SmartPlan.Mobile.Services;

/// <summary>Lab 4: the only file in the app that touches Shell.Current.</summary>
// [Lab 4 و Lab 6] هذا هو الملف الوحيد في التطبيق الذي يتعامل مع Shell.Current.
// أي كود تنقل في الـ ViewModels يمر من هنا فقط عبر واجهة INavigationService.
public class ShellNavigation : INavigationService
{
    public async Task GoToAsync(string route)
    {
        await Shell.Current.GoToAsync(route);
        // طباعة مسار التنقل الحالي في نافذة Output للمتابعة
        Debug.WriteLine($"[Nav] {route} -> {Shell.Current.CurrentState.Location}");
    }

    // الرجوع للصفحة السابقة باستخدام المسار الثابت ".."
    public Task GoBackAsync() => GoToAsync(Routes.Back);
}
