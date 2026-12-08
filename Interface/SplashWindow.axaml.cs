using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace Pulsar.Interface;

internal partial class SplashWindow : Window
{
    // Unit length is one progress bar; Unit time is one second.
    // "Boost" values are used when the bar is lagging behind.
    private const double MaxSpeed = 1.25;
    private const double Acceleration = 5;
    private const double BoostMaxSpeed = 5;
    private const double BoostAcceleration = 20;

    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(16) };
    private readonly Stopwatch stopwatch = new();
    private double lastTick;
    private double goal;
    private double velocity;
    private bool boost;

    public SplashWindow()
    {
        InitializeComponent();
        stopwatch.Start();
        timer.Tick += OnTick;
        timer.Start();
    }

    public void SetText(string text)
    {
        ProgressText.Text = text;
        SetProgress(null);
    }

    public void SetProgress(float? progress)
    {
        ProgressBar.IsVisible = progress.HasValue;

        if (progress.HasValue)
        {
            goal = Clamp(progress.Value, ProgressBar.Minimum, ProgressBar.Maximum);
            boost = goal >= ProgressBar.Maximum;
            return;
        }

        goal = ProgressBar.Minimum;
        ProgressBar.Value = ProgressBar.Minimum;
        velocity = 0;
        boost = false;
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        timer.Stop();
    }

    private void OnTick(object sender, EventArgs e)
    {
        double now = stopwatch.Elapsed.TotalMilliseconds;
        double elapsed = (now - lastTick) / 1000;
        lastTick = now;

        double remaining = goal - ProgressBar.Value;
        if (remaining == 0)
        {
            velocity = 0;
            boost = false;
            return;
        }

        double acceleration = boost ? BoostAcceleration : Acceleration;
        double targetVelocity =
            Math.Sign(remaining)
            * Math.Min(
                boost ? BoostMaxSpeed : MaxSpeed,
                Math.Sqrt(2 * acceleration * Math.Abs(remaining))
            );
        double velocityChange = acceleration * elapsed;
        velocity += Clamp(targetVelocity - velocity, -velocityChange, velocityChange);

        ProgressBar.Value += Clamp(
            velocity * elapsed,
            Math.Min(0, remaining),
            Math.Max(0, remaining)
        );
    }

    private static double Clamp(double value, double minimum, double maximum) =>
        Math.Max(minimum, Math.Min(maximum, value));
}
