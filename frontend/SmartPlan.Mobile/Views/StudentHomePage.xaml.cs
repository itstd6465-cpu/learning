using SmartPlan.Core.ViewModels;

namespace SmartPlan.Mobile.Views;

// [Lab 3 و Lab 7] الشاشة الرئيسية (Dashboard): تعرض البطاقات ومؤقّت فحص استجابة خيط الواجهة (UI Heartbeat).
public partial class StudentHomePage : ContentPage
{
    private readonly StudentHomeViewModel _vm;
    private readonly IDispatcherTimer _heartbeatTimer; // مؤقّت يشتغل على خيط الواجهة نفسه لاكتشاف أي تجميد
    private int _ticks;
    private DateTime _lastTick;

    // حقن الـ ViewModel تلقائياً عبر الـ DI (Lab 6)
    public StudentHomePage(StudentHomeViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm; // ربط الصفحة بالـ ViewModel لتفعيل {Binding}

        // [Lab 7] إعداد مؤقّت النبض كل 100ms لمراقبة سلاسة خيط الواجهة
        _lastTick = DateTime.UtcNow;
        _heartbeatTimer = Dispatcher.CreateTimer();
        _heartbeatTimer.Interval = TimeSpan.FromMilliseconds(100);
        _heartbeatTimer.Tick += (s, e) =>
        {
            var now = DateTime.UtcNow;
            var gap = (now - _lastTick).TotalMilliseconds;
            // إذا تأخرت النبضة أكثر من 250ms فهذا يعني وجود تعليق (Hitch) على خيط الواجهة
            if (_ticks > 0 && gap > 250)
            {
                System.Diagnostics.Debug.WriteLine($"[Heartbeat] UI Thread HITCH: gap of {gap:F0}ms!");
            }
            _lastTick = now;
            _ticks++;
            HeartbeatLabel.Text = $"UI Heartbeat: {_ticks} (Fluid Responsiveness)";
        };
        _heartbeatTimer.Start();
    }

    // عند ظهور الشاشة نحمّل جلسات اليوم وأي مهام جديدة أُضيفت
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
