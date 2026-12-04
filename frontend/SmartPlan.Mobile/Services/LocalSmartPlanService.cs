using SmartPlan.Core.Models;
using SmartPlan.Core.Services;

namespace SmartPlan.Mobile.Services;

/// <summary>
/// Lab 6 and Lab 7: Fully self-contained local smart planning service.
/// Eliminates the need for external API servers, running
/// study-block scheduling directly with cancellation support.
/// </summary>
// [Lab 6 و Lab 7] خدمة محلية متكاملة توفر بيانات المواد والمهام والبحث وحساب الجدول بدون سيرفر خارجي.
public class LocalSmartPlanService : ISmartPlanService
{
    // قائمة المواد التجريبية المخزنة محلياً
    private readonly List<CourseItem> _courses =
    [
        new() { Id = 1, Code = "CS342", Title = "Mobile Application Development", Instructor = "Dr. Salma Ben Ali", Room = "Hall B-204", Schedule = "Tue 14:00, Thu 18:20", Difficulty = 4, ColorHex = "#7C3AED", EnrolledStudents = 96 },
        new() { Id = 2, Code = "CS301", Title = "Data Structures & Algorithms", Instructor = "Dr. Omar Khalifa", Room = "Room A-101", Schedule = "Sun 08:30, Tue 08:30", Difficulty = 4, ColorHex = "#4F46E5", EnrolledStudents = 142 },
        new() { Id = 3, Code = "CS355", Title = "Database Systems & Design", Instructor = "Eng. Tarek Mansour", Room = "Lab 3", Schedule = "Mon 10:00, Wed 12:00", Difficulty = 5, ColorHex = "#D97706", EnrolledStudents = 121 },
        new() { Id = 4, Code = "MA210", Title = "Linear Algebra & Matrices", Instructor = "Dr. Hana Zuwawi", Room = "Room C-12", Schedule = "Sun 11:00, Wed 09:00", Difficulty = 3, ColorHex = "#10B981", EnrolledStudents = 188 },
        new() { Id = 5, Code = "EN201", Title = "Technical Writing & Research", Instructor = "Ms. Rania Sharif", Room = "Room D-05", Schedule = "Mon 13:30", Difficulty = 2, ColorHex = "#0284C7", EnrolledStudents = 110 }
    ];

    // قائمة المهام المبدئية (تُضاف إليها المهام الجديدة التي تحفظها الطالبة من شاشة New Task)
    private readonly List<AcademicTaskItem> _tasks =
    [
        new() { Id = 1, CourseCode = "CS342", Title = "Lab 07 UI Concurrency & MVVM", Description = "Implement 3-project architecture and thread safety", DueDate = DateTime.Today.AddDays(3), Difficulty = 4, Priority = "High", IsCompleted = false },
        new() { Id = 2, CourseCode = "CS355", Title = "Database Normalization Midterm", Description = "BCNF, 3NF and Functional Dependencies", DueDate = DateTime.Today.AddDays(5), Difficulty = 5, Priority = "High", IsCompleted = false },
        new() { Id = 3, CourseCode = "MA210", Title = "Eigenvalues Problem Set 4", Description = "Submit solutions on department portal", DueDate = DateTime.Today.AddDays(7), Difficulty = 3, Priority = "Medium", IsCompleted = false }
    ];

    public Task<IReadOnlyList<CourseItem>> GetCoursesAsync(CancellationToken ct = default)
    {
        return Task.FromResult<IReadOnlyList<CourseItem>>(_courses);
    }

    // [Lab 7] البحث في المواد: نحاكي تأخير الشبكة باستخدام Task.Delay مع تمرير CancellationToken حتى يتوقف فوراً عند الإلغاء (بدون حجب Thread.Sleep)
    public async Task<IReadOnlyList<CourseItem>> SearchCoursesAsync(string query, CancellationToken ct)
    {
        await Task.Delay(Random.Shared.Next(300, 600), ct);

        if (string.IsNullOrWhiteSpace(query))
        {
            return _courses;
        }

        return _courses
            .Where(c => c.Code.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.Instructor.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public Task<IReadOnlyList<AcademicTaskItem>> GetTasksAsync(CancellationToken ct = default)
    {
        return Task.FromResult<IReadOnlyList<AcademicTaskItem>>(_tasks);
    }

    public Task<AcademicTaskItem> AddTaskAsync(AcademicTaskItem task, CancellationToken ct = default)
    {
        task.Id = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;
        _tasks.Add(task);
        return Task.FromResult(task);
    }

    // [Lab 7] خوارزمية الجدولة الذكية: نعمل نسخة (Snapshot) من المهام ثم نشغل الحساب الثقيل في الخلفية عبر Task.Run
    public async Task<IReadOnlyList<StudySessionItem>> GenerateSmartScheduleAsync(
        double dailyHours,
        CancellationToken ct,
        Func<int, Task>? onProgressPercent = null)
    {
        var tasks = _tasks.ToList(); // أخذ نسخة لتفادي تعديل القائمة أثناء العمل في خيط الخلفية

        return await Task.Run(async () =>
        {
            var sessions = new List<StudySessionItem>();
            var today = DateTime.Today;

            // نقسم الشغل الثقيل إلى 100 خطوة مع فحص الإلغاء في كل خطوة حتى يستجيب فوراً لأمر الإلغاء
            for (int i = 1; i <= 100; i++)
            {
                ct.ThrowIfCancellationRequested();

                // محاكاة معالجة حسابية ثقيلة (CPU-bound) بدون تعطيل خيط الواجهة
                double load = 0;
                for (int k = 0; k < 25_000; k++)
                {
                    load += Math.Sqrt(k);
                }
                _ = load;

                // كل 10% نرسل التقدم للواجهة ونستنى لحظة صغيرة لملاحظة شريط التقدم
                if (i % 10 == 0)
                {
                    if (onProgressPercent is not null) await onProgressPercent(i);
                    await Task.Delay(30, ct);
                }
            }

            // ترتيب الجلسات حسب الأعلى صعوبة ثم الأقرب موعد تسليم
            int sessionId = 1;
            foreach (var task in tasks.OrderByDescending(t => t.Difficulty).ThenBy(t => t.DueDate))
            {
                sessions.Add(new StudySessionItem
                {
                    Id = sessionId++,
                    CourseCode = task.CourseCode,
                    TopicTitle = $"Focus: {task.Title} (Diff: {task.Difficulty}/5)",
                    ScheduledDate = today.AddDays(sessionId - 1),
                    DurationMinutes = (int)(Math.Min(dailyHours, 2.5) * 60 / 2),
                    IsCompleted = false
                });
            }

            return (IReadOnlyList<StudySessionItem>)sessions;
        }, ct);
    }
}
