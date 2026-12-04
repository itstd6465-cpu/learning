namespace SmartPlan.Core.Models;

// كلاس يمثّل جلسة مذاكرة واحدة تُعرض في الشاشة الرئيسية أو ينشئها المجدول الذكي.
public class StudySessionItem
{
    public int Id { get; set; } // رقم الجلسة
    public string CourseCode { get; set; } = string.Empty; // رمز المادة الخاصة بالجلسة
    public string TopicTitle { get; set; } = string.Empty; // عنوان موضوع الجلسة
    public DateTime ScheduledDate { get; set; } = DateTime.Today; // تاريخ الجلسة المقترح
    public int DurationMinutes { get; set; } = 45; // مدة الجلسة بالدقائق
    public bool IsCompleted { get; set; } // حالة إتمام الجلسة
}
