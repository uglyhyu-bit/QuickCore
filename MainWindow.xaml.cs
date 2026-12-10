using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using QuickCore.Services;

namespace QuickCore;

public partial class MainWindow : Window
{
    private readonly CommandService _commands = new();
    private readonly List<WorkflowNode> _nodes = new();
    private int _commandCount;
    private int _nextNodeId = 1;
    private FloatingPanel? _floating;
    private Border? _dragNode;
    private Point _dragOffset;
    private bool _isDragging;
    private static string WorkflowPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "QuickCore", "workflow.json");

    public MainWindow()
    {
        InitializeComponent();
        PageTitle.Text = DateTime.Now.Hour < 12 ? "Good morning" : DateTime.Now.Hour < 18 ? "Good afternoon" : "Good evening";
        _commands.Message += AddActivity;
        AddNode("Trigger", "Manual start", "Press Run to start", 90, 90);
        AddNode("Action", "Open Notepad", "Launch Notepad", 370, 90);
        AddNode("Result", "Finished", "Workflow complete", 650, 90);
        WorkflowStatus.Text = "Starter flow · save to keep changes";
    }

    private void HideViews()
    {
        DashboardView.Visibility = Visibility.Collapsed;
        FlowView.Visibility = Visibility.Collapsed;
        ActivityView.Visibility = Visibility.Collapsed;
        SettingsView.Visibility = Visibility.Collapsed;
    }

    private void ShowDashboard(object sender, RoutedEventArgs e) { HideViews(); DashboardView.Visibility = Visibility.Visible; PageTitle.Text = "Overview"; PageEyebrow.Text = "AUTOMATION CENTER"; }
    private void ShowFlow(object sender, RoutedEventArgs e) { HideViews(); FlowView.Visibility = Visibility.Visible; PageTitle.Text = "FlowBuilder"; PageEyebrow.Text = "VISUAL AUTOMATION"; }
    private void ShowActivity(object sender, RoutedEventArgs e) { HideViews(); ActivityView.Visibility = Visibility.Visible; PageTitle.Text = "Activity"; PageEyebrow.Text = "EXECUTION HISTORY"; }
    private void ShowSettings(object sender, RoutedEventArgs e) { HideViews(); SettingsView.Visibility = Visibility.Visible; PageTitle.Text = "Settings"; PageEyebrow.Text = "PREFERENCES"; }
    private void FocusCommand(object sender, RoutedEventArgs e) { ShowDashboard(sender, e); CommandInput.Focus(); }

    private void RunCommand(object sender, RoutedEventArgs e) => ExecuteInput();
    private void CommandKeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) ExecuteInput(); }
    private void ExecuteInput()
    {
        var text = CommandInput.Text;
        if (string.IsNullOrWhiteSpace(text)) return;
        _commandCount++;
        CommandCount.Text = _commandCount.ToString("00");
        _commands.Execute(text);
        CommandInput.SelectAll();
        CommandInput.Focus();
    }

    private void AddActivity(string message)
    {
        Dispatcher.Invoke(() =>
        {
            CommandResult.Text = message;
            ActivityPreview.Text = message;
            ActivityList.Items.Insert(0, $"{DateTime.Now:HH:mm:ss}   {message}");
        });
    }

    private void RunDemo(object sender, RoutedEventArgs e)
    {
        _commandCount++;
        CommandCount.Text = _commandCount.ToString("00");
        _commands.Execute("open notepad");
        AddActivity("Demo workflow completed: Notepad launch requested.");
    }

    private void ToggleFloating(object sender, RoutedEventArgs e)
    {
        if (_floating is { IsVisible: true }) { _floating.Close(); _floating = null; return; }
        _floating = new FloatingPanel(_commands);
        _floating.Owner = this;
        _floating.Show();
    }

    private void AddTrigger(object sender, RoutedEventArgs e) => AddNode("Trigger", "Manual start", "Run this flow manually", 90, 90 + _nodes.Count * 32);
    private void AddAction(object sender, RoutedEventArgs e) => AddNode("Action", "Open Notepad", "Launch Notepad", 370, 90 + _nodes.Count * 32);
    private void AddDelay(object sender, RoutedEventArgs e) => AddNode("Delay", "Wait 2 seconds", "Pause before next step", 650, 90 + _nodes.Count * 32);

    private void AddNode(string kind, string title, string subtitle, double left, double top)
    {
        var node = new WorkflowNode { Id = _nextNodeId++, Kind = kind, Title = title, Subtitle = subtitle, Left = left, Top = top };
        _nodes.Add(node);
        var border = new Border
        {
            Width = 220, MinHeight = 94, Padding = new Thickness(14),
            CornerRadius = new CornerRadius(16), BorderThickness = new Thickness(1),
            BorderBrush = new SolidColorBrush(Color.FromArgb(190, 218, 183, 255)),
            Background = new SolidColorBrush(Color.FromArgb(224, 47, 33, 65)),
            Cursor = Cursors.SizeAll, Tag = node,
            Effect = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 20, ShadowDepth = 3, Opacity = .22, Color = Color.FromRgb(182, 139, 255) }
        };
        var stack = new StackPanel();
        stack.Children.Add(new TextBlock { Text = kind.ToUpperInvariant() + "  ·  #" + node.Id, FontSize = 10, Foreground = new SolidColorBrush(Color.FromRgb(211, 170, 255)) });
        stack.Children.Add(new TextBlock { Text = title, FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White, Margin = new Thickness(0, 7, 0, 0) });
        stack.Children.Add(new TextBlock { Text = subtitle + "   ·   right-click to remove", FontSize = 10, Foreground = new SolidColorBrush(Color.FromRgb(198, 184, 213)), Margin = new Thickness(0, 5, 0, 0) });
        border.Child = stack;
        border.MouseLeftButtonDown += NodeMouseDown;
        border.MouseMove += NodeMouseMove;
        border.MouseLeftButtonUp += NodeMouseUp;
        border.MouseRightButtonUp += NodeMouseRight;
        WorkflowCanvas.Children.Add(border);
        Canvas.SetLeft(border, left);
        Canvas.SetTop(border, top);
        WorkflowStatus.Text = "Unsaved changes";
    }

    private void NodeMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Border b) return;
        _dragNode = b;
        _dragOffset = e.GetPosition(WorkflowCanvas);
        var l = Canvas.GetLeft(b); var t = Canvas.GetTop(b);
        _dragOffset = new Point(_dragOffset.X - l, _dragOffset.Y - t);
        _isDragging = true;
        b.CaptureMouse();
        e.Handled = true;
    }

    private void NodeMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDragging || _dragNode is null || e.LeftButton != MouseButtonState.Pressed) return;
        var p = e.GetPosition(WorkflowCanvas);
        var left = Math.Max(0, p.X - _dragOffset.X);
        var top = Math.Max(0, p.Y - _dragOffset.Y);
        Canvas.SetLeft(_dragNode, left); Canvas.SetTop(_dragNode, top);
        if (_dragNode.Tag is WorkflowNode node) { node.Left = left; node.Top = top; }
    }

    private void NodeMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (_dragNode is not null) _dragNode.ReleaseMouseCapture();
        _dragNode = null; _isDragging = false;
        WorkflowStatus.Text = "Unsaved changes";
    }

    private void NodeMouseRight(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border b && b.Tag is WorkflowNode node)
        {
            WorkflowCanvas.Children.Remove(b);
            _nodes.Remove(node);
            WorkflowStatus.Text = "Unsaved changes";
        }
    }

    private void SaveWorkflow(object sender, RoutedEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(WorkflowPath)!);
            File.WriteAllText(WorkflowPath, JsonSerializer.Serialize(_nodes, new JsonSerializerOptions { WriteIndented = true }));
            WorkflowStatus.Text = "Saved on this PC";
            AddActivity("Workflow saved locally.");
        }
        catch (Exception ex) { WorkflowStatus.Text = "Save failed: " + ex.Message; }
    }

    private void LoadWorkflow(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!File.Exists(WorkflowPath)) { WorkflowStatus.Text = "No saved workflow yet"; return; }
            var loaded = JsonSerializer.Deserialize<List<WorkflowNode>>(File.ReadAllText(WorkflowPath)) ?? new();
            _nodes.Clear(); WorkflowCanvas.Children.Clear();
            _nextNodeId = 1;
            foreach (var n in loaded)
            {
                n.Id = Math.Max(n.Id, _nextNodeId);
                _nextNodeId = n.Id + 1;
                AddNode(n.Kind, n.Title, n.Subtitle, n.Left, n.Top);
            }
            WorkflowStatus.Text = "Workflow loaded";
            AddActivity("Workflow loaded from this PC.");
        }
        catch (Exception ex) { WorkflowStatus.Text = "Load failed: " + ex.Message; }
    }

    private async void RunWorkflow(object sender, RoutedEventArgs e)
    {
        if (_nodes.Count == 0) { WorkflowStatus.Text = "Add at least one node first"; return; }
        WorkflowStatus.Text = "Running workflow…";
        foreach (var node in _nodes.OrderBy(n => n.Left).ThenBy(n => n.Top).ToList())
        {
            if (node.Kind.Equals("Delay", StringComparison.OrdinalIgnoreCase)) await Task.Delay(2000);
            else if (node.Kind.Equals("Action", StringComparison.OrdinalIgnoreCase))
            {
                if (node.Title.Contains("notepad", StringComparison.OrdinalIgnoreCase)) _commands.Execute("open notepad");
                else if (node.Title.Contains("calculator", StringComparison.OrdinalIgnoreCase)) _commands.Execute("open calculator");
                else if (node.Title.Contains("explorer", StringComparison.OrdinalIgnoreCase)) _commands.Execute("open explorer");
                else if (node.Title.Contains("paint", StringComparison.OrdinalIgnoreCase)) _commands.Execute("open paint");
            }
        }
        WorkflowStatus.Text = "Workflow completed";
        AddActivity("Workflow execution finished.");
    }

    private sealed class WorkflowNode
    {
        public int Id { get; set; }
        public string Kind { get; set; } = "";
        public string Title { get; set; } = "";
        public string Subtitle { get; set; } = "";
        public double Left { get; set; }
        public double Top { get; set; }
    }
}
