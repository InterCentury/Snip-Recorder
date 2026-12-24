using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;

namespace SnipRecorder;

static class Settings
{
    public static bool Video = true, Mic, Sound = true, Cursor = true;
    public static int Fps = 60, Theme, Quality = 1; // 0 Standard, 1 High, 2 Ultra
    public const int UltraMin = 28, UltraMax = 100; // Mbps
    public static int UltraMbps = UltraMin, Countdown = 3;
    public static uint HotMods = 0x0001 | 0x0002, HotKey = 0x53; // Alt + Ctrl, S
    public static string Folder = ""; // empty: ask on every save

    public static readonly string[] Presets = { "Standard", "High", "Ultra" };
    public static int Bitrate => Quality switch { 0 => 6_000_000, 1 => 14_000_000, _ => UltraMbps * 1_000_000 };
    public static string HotText => Hotkey(HotMods, HotKey);
    public static string Hotkey(uint mods, uint key)
    {
        var name = ((Windows.System.VirtualKey)key).ToString().Replace("Number", "");
        return ((mods & 2) != 0 ? "Ctrl+" : "") + ((mods & 1) != 0 ? "Alt+" : "") +
               ((mods & 4) != 0 ? "Shift+" : "") + ((mods & 8) != 0 ? "Win+" : "") + name;
    }
    static readonly string File_ = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SnipRecorder.txt");

    public static void Save() => File.WriteAllText(File_, $"{Video},{Quality}:{UltraMbps},{Mic},{Sound},{Fps}:{Countdown}:{Cursor},{Theme},{HotMods},{HotKey},{Folder}");
    public static void Load()
    {
        try
        {
            var v = File.ReadAllText(File_).Split(',', 9); // folder is last: it may contain commas
            Video = bool.Parse(v[0]); var q = v[1].Split(':');
            Quality = bool.TryParse(q[0], out var high) ? (high ? 1 : 0) : Math.Clamp(int.Parse(q[0]), 0, 2);
            if (q.Length > 1) UltraMbps = Math.Clamp(int.Parse(q[1]), UltraMin, UltraMax); Mic = bool.Parse(v[2]); Sound = bool.Parse(v[3]);
            var f = v[4].Split(':');
            Fps = int.Parse(f[0]); Theme = int.Parse(v[5]);
            if (f.Length > 2) { Countdown = int.Parse(f[1]); Cursor = bool.Parse(f[2]); }
            if (v.Length < 9) return; // settings from the previous version
            HotMods = uint.Parse(v[6]); HotKey = uint.Parse(v[7]); Folder = v[8];
        }
        catch { /* first run: keep defaults */ }
    }
}

static class Ui
{
    public static readonly (string Name, string A, string B)[] Themes =
    {
        ("Prism", "#6A5CFF", "#3DB8FF"), ("Ember", "#FF4D6D", "#FFA23D"), ("Aurora", "#2EE6A8", "#3D7BFF"),
        ("Ocean", "#3D7BFF", "#2FD4E0"), ("Sakura", "#FF4FD8", "#A66BFF"), ("Mono", "#5A5F70", "#8A8FA0"),
        ("Matrix", "#0F9D4A", "#4CCB3F"), ("Sunset", "#A64DFF", "#FF7A45")
    };

    // One shared brush, so changing its stops recolors the whole app at once.
    public static readonly LinearGradientBrush Accent = new()
    {
        EndPoint = new(1, 0),
        GradientStops = { new GradientStop { Offset = 0 }, new GradientStop { Offset = 1 } }
    };

    public static SolidColorBrush Hex(string h) => new(Color(h));
    static Windows.UI.Color Color(string h)
    {
        uint v = Convert.ToUInt32(h[1..], 16);
        return Windows.UI.Color.FromArgb(255, (byte)(v >> 16), (byte)(v >> 8), (byte)v);
    }

    public static void SetTheme(int i)
    {
        Settings.Theme = i = Math.Clamp(i, 0, Themes.Length - 1);
        Accent.GradientStops[0].Color = Color(Themes[i].A);
        Accent.GradientStops[1].Color = Color(Themes[i].B);
    }

    public static Button Pill(string text, Action click, bool on = false)
    {
        var b = new Button
        {
            Content = text, Padding = new(16, 8, 16, 8), Foreground = Hex("#F2F3F7"), UseSystemFocusVisuals = true,
            Template = (ControlTemplate)XamlReader.Load(
                "<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>" +
                "<Border Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='1' CornerRadius='18' Padding='{TemplateBinding Padding}'>" +
                "<ContentPresenter Content='{TemplateBinding Content}' HorizontalAlignment='Center'/></Border></ControlTemplate>")
        };
        Paint(b, on);
        b.PointerEntered += (_, _) => b.Opacity = 0.82;
        b.PointerExited += (_, _) => b.Opacity = b.IsEnabled ? 1 : 0.4;
        b.IsEnabledChanged += (_, _) => b.Opacity = b.IsEnabled ? 1 : 0.4;
        b.Click += (_, _) => click();
        return b;
    }

    public static void Paint(Button b, bool on)
    {
        b.Background = on ? Accent : Hex("#1C1E26");
        b.BorderBrush = on ? Accent : Hex("#2C2F3A");
    }

    public static StackPanel Row(params UIElement[] items)
    {
        var p = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        foreach (var i in items) p.Children.Add(i);
        return p;
    }

    public static Panel Choice(string[] names, int selected, Action<int> pick, Panel? into = null)
    {
        var row = into ?? Row();
        for (int i = 0; i < names.Length; i++)
        {
            int n = i;
            row.Children.Add(Pill(names[n], () =>
            {
                for (int k = 0; k < row.Children.Count; k++) Paint((Button)row.Children[k], k == n);
                pick(n);
                Settings.Save();
            }, n == selected));
        }
        return row;
    }

    public static void Select(Panel row, int selected)
    {
        for (int k = 0; k < row.Children.Count; k++) Paint((Button)row.Children[k], k == selected);
    }

    // A titled card that groups related controls.
    public static Border Section(string title, params UIElement[] items)
    {
        var p = new StackPanel { Spacing = 10 };
        p.Children.Add(Text(title, 13, "#8A8FA0"));
        foreach (var i in items) p.Children.Add(i);
        return new Border
        {
            Background = Hex("#181A21"), BorderBrush = Hex("#2C2F3A"), BorderThickness = new(1),
            CornerRadius = new(16), Padding = new(14), Child = p
        };
    }

    // Label on the left, controls on the right.
    public static Grid Setting(string label, FrameworkElement control)
    {
        var g = new Grid { ColumnSpacing = 12 };
        g.ColumnDefinitions.Add(new ColumnDefinition());
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        g.Children.Add(Text(label));
        Grid.SetColumn(control, 1);
        g.Children.Add(control);
        return g;
    }

    // Equal-width segmented tab bar.
    public static Border Tabs(string[] names, Action<int> open)
    {
        var grid = new Grid { ColumnSpacing = 4 };
        var buttons = new List<Button>();
        for (int i = 0; i < names.Length; i++)
        {
            int n = i;
            var b = Pill(names[n], () =>
            {
                for (int k = 0; k < buttons.Count; k++) Paint(buttons[k], k == n);
                open(n);
            }, n == 0);
            b.HorizontalAlignment = HorizontalAlignment.Stretch;
            buttons.Add(b);
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            Grid.SetColumn(b, n);
            grid.Children.Add(b);
        }
        return new Border
        {
            Background = Hex("#0F1015"), BorderBrush = Hex("#2C2F3A"), BorderThickness = new(1),
            CornerRadius = new(23), Padding = new(4), Child = grid
        };
    }

    // Scroll area with a slim rounded thumb instead of the system scrollbar.
    public static Grid Scroll(FrameworkElement content)
    {
        var view = new ScrollViewer { Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Hidden };
        var thumb = new Border
        {
            Width = 7, CornerRadius = new(3.5), Background = Hex("#3A4050"),
            VerticalAlignment = VerticalAlignment.Top
        };
        var track = new Grid // transparent, a bit wider than the thumb so it is easy to grab
        {
            Width = 15, Margin = new(0, 6, 2, 6), HorizontalAlignment = HorizontalAlignment.Right,
            Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent)
        };
        track.Children.Add(thumb);

        double Travel() => Math.Max(1, track.ActualHeight - thumb.Height);
        void Update()
        {
            track.Visibility = view.ScrollableHeight > 1 ? Visibility.Visible : Visibility.Collapsed;
            if (track.ActualHeight <= 0 || view.ExtentHeight <= 0) return;
            thumb.Height = Math.Min(track.ActualHeight, Math.Max(32, track.ActualHeight * view.ViewportHeight / view.ExtentHeight));
            double y = view.ScrollableHeight > 0 ? Travel() * view.VerticalOffset / view.ScrollableHeight : 0;
            thumb.Margin = new(0, Math.Clamp(y, 0, Travel()), 0, 0);
        }
        view.ViewChanged += (_, _) => Update();
        view.SizeChanged += (_, _) => Update();
        content.SizeChanged += (_, _) => Update();
        track.SizeChanged += (_, _) => Update();

        double? grab = null; // pointer offset inside the thumb
        void Drag(double y) => view.ChangeView(null, (y - grab!.Value) / Travel() * view.ScrollableHeight, null, true);
        track.PointerPressed += (_, e) =>
        {
            double y = e.GetCurrentPoint(track).Position.Y, top = thumb.Margin.Top;
            grab = y >= top && y <= top + thumb.Height ? y - top : thumb.Height / 2;
            track.CapturePointer(e.Pointer);
            Drag(y);
        };
        track.PointerMoved += (_, e) => { if (grab != null) Drag(e.GetCurrentPoint(track).Position.Y); };
        track.PointerReleased += (_, e) => { grab = null; track.ReleasePointerCapture(e.Pointer); };
        track.PointerCaptureLost += (_, _) => grab = null;

        var root = new Grid();
        root.Children.Add(view);
        root.Children.Add(track);
        return root;
    }

    public static TextBlock Text(string t, double size = 14, string color = "#F2F3F7") =>
        new() { Text = t, FontSize = size, Foreground = Hex(color), VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
}
