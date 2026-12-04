namespace SmartPlan.Core.Models;

// كلاس يمثّل بيانات المادة الدراسية الواحدة (يُستخدم في شاشة المخطط وصفحة تفاصيل المادة).
public class CourseItem
{
    public int Id { get; set; } // المعرّف الرقمي للمادة
    public string Code { get; set; } = string.Empty; // رمز المادة مثل CS342 (هو اللي ينرسل في التنقل بـ Lab 4)
    public string Title { get; set; } = string.Empty; // اسم المادة
    public string Instructor { get; set; } = string.Empty; // اسم أستاذ المادة
    public string Room { get; set; } = string.Empty; // القاعة الدراسية
    public string Schedule { get; set; } = string.Empty; // مواعيد المحاضرات
    public int Difficulty { get; set; } = 3; // مستوى صعوبة المادة من 1 إلى 5 (يؤثر على أولوية الجدولة)
    public string ColorHex { get; set; } = "#4F46E5"; // لون الشريط الجانبي لتمييز المادة في القائمة
    public int EnrolledStudents { get; set; } = 95; // عدد الطلبة المسجلين في المادة
}
