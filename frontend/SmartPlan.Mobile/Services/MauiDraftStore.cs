using System.Diagnostics;
using System.Text.Json;
using SmartPlan.Core.Models;
using SmartPlan.Core.Services;

namespace SmartPlan.Mobile.Services;

/// <summary>
/// Lab 2: Implements persistent draft storage using MAUI Preferences.
/// </summary>
// [Lab 2] التنفيذ الفعلي لحفظ المسودات على الهاتف/الكمبيوتر باستخدام Preferences من MAUI.
// نحوّل سجل DraftSnapshot إلى نص JSON ونخزنه بمفتاح ثابت حتى يبقى حياً حتى بعد إغلاق التطبيق تماماً.
public class MauiDraftStore : IDraftStore
{
    private const string DraftKey = "smartplan_task_draft_v1";

    // حفظ المسودة: تحويل الكائن إلى JSON وتخزينه في Preferences
    public Task SaveDraftAsync(DraftSnapshot draft)
    {
        string json = JsonSerializer.Serialize(draft);
        Preferences.Default.Set(DraftKey, json);
        Log($"saved ({json.Length} chars)");
        return Task.CompletedTask;
    }

    // قراءة المسودة مع التحقق من سلامة الـ JSON وتطابق رقم الإصدار (Version)
    public Task<DraftSnapshot?> LoadDraftAsync()
    {
        string? json = Preferences.Default.Get<string?>(DraftKey, null);
        if (string.IsNullOrWhiteSpace(json))
        {
            return Task.FromResult<DraftSnapshot?>(null);
        }

        try
        {
            var draft = JsonSerializer.Deserialize<DraftSnapshot>(json);
            if (draft?.Version == DraftSnapshot.CurrentVersion)
            {
                Log("loaded");
                return Task.FromResult<DraftSnapshot?>(draft);
            }
            // تجاهل أي مسودة من إصدار قديم غير متوافق
            Log($"ignored snapshot with version {draft?.Version}");
            return Task.FromResult<DraftSnapshot?>(null);
        }
        catch (JsonException ex)
        {
            // تجاهل المسودة لو كانت تالفة بدون ما يتوقف التطبيق
            Log($"corrupt draft ignored ({ex.Message})");
            return Task.FromResult<DraftSnapshot?>(null);
        }
    }

    // حذف المسودة من الجهاز
    public Task ClearDraftAsync()
    {
        Preferences.Default.Remove(DraftKey);
        Log("draft cleared");
        return Task.CompletedTask;
    }

    // الطباعة في Debug و Console (تصل لـ Android Logcat حتى بدون Debugger)
    private static void Log(string message)
    {
        var line = $"[Store] {DateTime.Now:HH:mm:ss.fff} {message}";
        Debug.WriteLine(line);
        Console.WriteLine(line);
    }
}
