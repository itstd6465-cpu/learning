using SmartPlan.Core.Services;

namespace SmartPlan.Mobile.Services;

/// <summary>
/// Lab 7: Platform UI-thread marshaling implementation for .NET MAUI.
/// </summary>
// [Lab 7] ينفذ واجهة IMainThread باستخدام MainThread.InvokeOnMainThreadAsync الخاصة بـ MAUI
// حتى نضمن أن أي تحديث على خصائص الشاشة من خيط الخلفية يتم إرساله لخيط الواجهة الرئيسي بأمان.
public class MauiMainThread : IMainThread
{
    public Task InvokeAsync(Action action) =>
        MainThread.InvokeOnMainThreadAsync(action);
}
