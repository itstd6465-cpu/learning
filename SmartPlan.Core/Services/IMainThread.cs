namespace SmartPlan.Core.Services;

/// <summary>
/// Lab 7: UI Thread marshaling abstraction.
/// Decouples view models from platform-specific MainThread invocation.
/// </summary>
// [Lab 7 و Lab 6] واجهة تعزل تحديث الواجهة عبر خيط الواجهة الرئيسي (Main Thread).
// عندما يشتغل كود ثقيل في الخلفية (Task.Run)، نرجع نحدّث الشاشة بأمان عبر InvokeAsync.
public interface IMainThread
{
    Task InvokeAsync(Action action); // تنفيذ أمر على خيط الواجهة الرئيسي
}
