using System.Diagnostics;

namespace SmartPlan.Mobile.Views;

// [Lab 3] صفحة قياس الأداء (Benchmark): تقارن سرعة بناء وعرض نموذج متداخل (Nested Stacks) مقابل نموذج مسطّح (Flat Grid).
public partial class BenchmarkPage : ContentPage
{
    public BenchmarkPage() => InitializeComponent();

    // قراءة عدد الصفوف المطلوب قياسها (الافتراضي 30 صفاً)
    int Rows => int.TryParse(RowsEntry.Text, out var n) && n > 0 ? n : 30;

    // دالة لحساب متوسط زمن بناء كائنات C# في الذاكرة (بدون عرض على الشاشة)
    static double MsPerBuild(Func<View> create, int runs = 200)
    {
        create(); // تشغيل أولي للإحماء (Warm-up للـ JIT)
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < runs; i++)
            create();
        sw.Stop();
        return sw.Elapsed.TotalMilliseconds / runs;
    }

    // زر قياس زمن بناء الواجهة في الذاكرة
    void OnTimeBuildClicked(object? sender, EventArgs e)
    {
        int rows = Rows;
        double nested = MsPerBuild(() => FormFactory.BuildNested(rows).Root);
        double flat = MsPerBuild(() => FormFactory.BuildFlat(rows).Root);
        Report($"Build {rows} rows: nested {nested:F3} ms, flat {flat:F3} ms");
    }

    // زر قياس زمن العرض والقياس الفعلي على الشاشة (وسيط 5 تشغيلات)
    async void OnTimeShowClicked(object? sender, EventArgs e)
    {
        int rows = Rows;
        var nested = new List<double>();
        var flat = new List<double>();
        await TimeShowAsync(() => FormFactory.BuildFlat(rows)); // تشغيلة إحماء تُستبعد من الحساب
        for (int run = 0; run < 5; run++)
        {
            nested.Add(await TimeShowAsync(() => FormFactory.BuildNested(rows)));
            flat.Add(await TimeShowAsync(() => FormFactory.BuildFlat(rows)));
        }
        Host.Content = null;
        Report($"Show {rows} rows, median of 5: nested {Median(nested):F1} ms, flat {Median(flat):F1} ms");
    }

    // يقيس الزمن من لحظة وضع النموذج في الشاشة حتى يكتمل قياس وترتيب آخر حقل (SizeChanged)
    async Task<double> TimeShowAsync(Func<(View Root, View Last)> build)
    {
        Host.Content = null;
        await Task.Delay(150); // إعطاء وقت للشاشة لإزالة النموذج السابق قبل بدء القياس الجديد
        var (root, last) = build();
        // مهم: RunContinuationsAsynchronously يمنع استمرار الكود وسط عملية الترتيب (Arrange) في WinUI
        var done = new TaskCompletionSource<double>(TaskCreationOptions.RunContinuationsAsynchronously);
        var sw = new Stopwatch();

        void OnSized(object? s, EventArgs e)
        {
            if (last.Width <= 0) return;
            last.SizeChanged -= OnSized;
            sw.Stop();
            done.TrySetResult(sw.Elapsed.TotalMilliseconds);
        }

        last.SizeChanged += OnSized;
        sw.Start();
        Host.Content = root; // هنا ينشئ النظام عناصر الواجهة الحقيقية ويحسب أبعادها
        var finished = await Task.WhenAny(done.Task, Task.Delay(5000));
        return finished == done.Task ? done.Task.Result : -1;
    }

    // حساب الوسيط (Median) لتفادي تأثير القفزات العشوائية
    static double Median(List<double> values)
    {
        var sorted = values.OrderBy(v => v).ToList();
        return sorted[sorted.Count / 2];
    }

    void Report(string line)
    {
        ResultLabel.Text += line + Environment.NewLine;
        Console.WriteLine($"[Bench] {line}"); // Debug.WriteLine يُحذف في Release لذا نطبع على Console
    }
}
