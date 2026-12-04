using SmartPlan.Core.Models;

namespace SmartPlan.Core.Services;

// [Lab 6 و Lab 7] واجهة الخدمة الرئيسية للتطبيق: توفر المواد والمهام والبحث والجدولة مع دعم CancellationToken للإلغاء.
public interface ISmartPlanService
{
    Task<IReadOnlyList<CourseItem>> GetCoursesAsync(CancellationToken ct = default); // جلب قائمة كل المواد
    Task<IReadOnlyList<CourseItem>> SearchCoursesAsync(string query, CancellationToken ct); // البحث في المواد مع دعم الإلغاء
    Task<IReadOnlyList<AcademicTaskItem>> GetTasksAsync(CancellationToken ct = default); // جلب المهام المضافة
    Task<AcademicTaskItem> AddTaskAsync(AcademicTaskItem task, CancellationToken ct = default); // إضافة مهمة جديدة

    // [Lab 7] توليد جدول المذاكرة في الخلفية، مع إرسال نسبة التقدم (0..100) عبر دالة غير متزامنة Func<int, Task>
    Task<IReadOnlyList<StudySessionItem>> GenerateSmartScheduleAsync(
        double dailyHours,
        CancellationToken ct,
        Func<int, Task>? onProgressPercent = null);
}
