using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace FocusIsland;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _clock = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly DispatcherTimer _pomodoro = new() { Interval = TimeSpan.FromSeconds(1) };
    private int _remaining = 25 * 60;
    private bool _running;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
            Top = 12;
            UpdateClock();
            _clock.Tick += (_, _) => UpdateClock();
            _clock.Start();
            _pomodoro.Tick += (_, _) => TickPomodoro();
        };
    }

    private void UpdateClock()
    {
        ClockText.Text = DateTime.Now.ToString("HH:mm");
        MediaText.Text = DateTime.Now.ToString("ddd dd MMM").ToUpperInvariant();
        var ram = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024d / 1024d / 1024d;
        SystemText.Text = $"RAM système : {ram:0.0} Go dispo.";
    }

    private void Island_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
    {
        ExpandedPanel.Visibility = Visibility.Visible;
        Height = 230;
        Shell.CornerRadius = new CornerRadius(25);
    }

    private void Island_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
    {
        ExpandedPanel.Visibility = Visibility.Collapsed;
        Height = 66;
    }

    private void SetMode(string mode)
    {
        StatusText.Text = mode;
        MediaText.Text = mode == "NORMAL" ? "FOCUS ISLAND" : $"MODE {mode}";
    }

    private void Normal_Click(object sender, RoutedEventArgs e) => SetMode("NORMAL");

    private void Gaming_Click(object sender, RoutedEventArgs e)
    {
        SetMode("GAMING");
        try { Process.Start(new ProcessStartInfo("steam://open/main") { UseShellExecute = true }); } catch { }
        OpenUrl("https://www.youtube.com/");
    }

    private void Focus_Click(object sender, RoutedEventArgs e)
    {
        SetMode("FOCUS");
        _remaining = 25 * 60;
        UpdateTimerText();
        StartTimer();
        OpenUrl("https://cas.mon-ent-occitanie.fr/login?service=https%3A%2F%2Fsaint-exupery-bram.mon-ent-occitanie.fr%2Fsg.do%3FPROC%3DTRAVAIL_A_FAIRE%26ACTION%3DAFFICHER_ELEVES_TAF%26filtreAVenir%3Dtrue");
    }

    private void Cinema_Click(object sender, RoutedEventArgs e)
    {
        SetMode("CINÉMA");
        OpenUrl("https://www.canalplus.com/");
        MessageBox.Show("Canal+ est lancé. Le choix de la sortie audio USB sera ajouté après identification du nom exact de tes enceintes dans Windows.", "FOCUS ISLAND");
    }

    private static void OpenUrl(string url)
    {
        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    }

    private void StartTimer_Click(object sender, RoutedEventArgs e) => StartTimer();
    private void StartTimer()
    {
        _running = true;
        _pomodoro.Start();
    }
    private void PauseTimer_Click(object sender, RoutedEventArgs e)
    {
        _running = false;
        _pomodoro.Stop();
    }
    private void TickPomodoro()
    {
        if (!_running) return;
        if (_remaining > 0) _remaining--;
        UpdateTimerText();
        if (_remaining == 0)
        {
            _pomodoro.Stop();
            _running = false;
            MessageBox.Show("Session de concentration terminée !", "FOCUS ISLAND");
        }
    }
    private void UpdateTimerText() => TimerText.Text = $"{_remaining / 60:00}:{_remaining % 60:00}";
}
