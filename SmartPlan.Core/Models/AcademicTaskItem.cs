namespace SmartPlan.Core.Models;

// كلاس يمثّل المهمة أو الامتحان الذي يضيفه الطالب في شاشة New Task.
public class AcademicTaskItem
{
    public int Id { get; set; } // المعرّف الرقمي للمهمة
    public string CourseCode { get; set; } = string.Empty; // رمز المادة التابعة لها المهمة مثل CS342
    public string Title { get; set; } = string.Empty; // عنوان المهمة أو الامتحان (حقل مطلوب)
    public string Description { get; set; } = string.Empty; // وصف وملاحظات إضافية
    public string ItemType { get; set; } = "Assignment"; // نوع العنصر: Assignment (واجب) أو Exam (امتحان) أو Quiz
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7); // تاريخ التسليم أو الموعد النهائي
    public int Difficulty { get; set; } = 3; // درجة الصعوبة من 1 إلى 5
    public string Priority { get; set; } = "Medium"; // الأولوية: High إذا كانت الصعوبة 4 فأكثر، وإلا Medium
    public bool IsCompleted { get; set; } // هل تم إنجاز المهمة أم لا
}
