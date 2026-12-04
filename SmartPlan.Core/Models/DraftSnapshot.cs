namespace SmartPlan.Core.Models;

/// <summary>
/// Lab 2: small, versioned snapshot of the unfinished task form.
/// Survives process death. A snapshot from another version is ignored.
/// </summary>
// [Lab 2] سجل (record) يلتقط بيانات نموذج إضافة المهمة قبل إتمامها ليُحفظ في ذاكرة الجهاز.
// وجود رقم الإصدار (Version) يحمينا عند تحديث التطبيق لاحقاً: لو تغيّر شكل المسودة، نتجاهل النسخة القديمة بدل ما ينهار التطبيق.
public record DraftSnapshot(
    int Version,        // رقم إصدار صيغة المسودة
    string Title,       // العنوان اللي كتبته الطالبة قبل ما تطلع
    string CourseCode,  // رمز المادة
    string Description, // الوصف
    DateTime DueDate,   // تاريخ التسليم المختار
    int Difficulty,     // درجة الصعوبة المختارة
    DateTime SavedAtUtc)// وقت الحفظ بتوقيت UTC (نعرضه بالتنبيه بعد تحويله للتوقيت المحلي)
{
    // رقم الإصدار الحالي المعتمد لقراءة المسودات
    public const int CurrentVersion = 1;
}
