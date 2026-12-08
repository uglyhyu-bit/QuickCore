using System.Windows;
using System.Windows.Input;
using QuickCore.Services;

namespace QuickCore;

public partial class MainWindow : Window
{
    private readonly CommandService _commands = new();
    private int _commandCount;
    private FloatingPanel? _floating;

    public MainWindow()
    {
        InitializeComponent();
        PageTitle.Text = DateTime.Now.Hour < 12 ? "Good morning" : DateTime.Now.Hour < 18 ? "Good afternoon" : "Good evening";
        _commands.Message += AddActivity;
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
}
