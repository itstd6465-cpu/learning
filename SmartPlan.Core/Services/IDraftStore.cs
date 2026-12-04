using SmartPlan.Core.Models;

namespace SmartPlan.Core.Services;

/// <summary>
/// Lab 2: Persistent draft store contract.
/// </summary>
// [Lab 2 و Lab 6] واجهة (Interface) تحدد عمليات حفظ واسترجاع وحذف المسودة.
// نستعمل واجهة هنا لأن SmartPlan.Core ما تعرفش MAUI، ففي التطبيق نربطها بـ Preferences وفي الاختبارات نربطها بنسخة وهمية FakeDraftStore.
public interface IDraftStore
{
    Task SaveDraftAsync(DraftSnapshot draft); // حفظ المسودة على الجهاز
    Task<DraftSnapshot?> LoadDraftAsync();    // قراءة المسودة لو موجودة (أو null لو مافيش)
    Task ClearDraftAsync();                   // مسح المسودة بعد الحفظ النهائي أو عند الضغط على Discard
}
