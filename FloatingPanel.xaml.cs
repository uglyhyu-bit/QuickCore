using System.Windows;
using System.Windows.Input;
using QuickCore.Services;

namespace QuickCore;

public partial class FloatingPanel : Window
{
    private readonly CommandService _commands;
    public FloatingPanel(CommandService commands)
    {
        InitializeComponent();
        _commands = commands;
        _commands.Message += OnMessage;
    }
    private void OnMessage(string message) => Dispatcher.Invoke(() => MiniStatus.Text = message);
    private void RunClick(object sender, RoutedEventArgs e) => Run();
    private void InputKeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) Run(); }
    private void Run() { _commands.Execute(MiniInput.Text); MiniInput.SelectAll(); MiniInput.Focus(); }
    private void ClosePanel(object sender, RoutedEventArgs e) { _commands.Message -= OnMessage; Close(); }
    private void DragWindow(object sender, MouseButtonEventArgs e) { if (e.ButtonState == MouseButtonState.Pressed) DragMove(); }
    protected override void OnClosed(EventArgs e) { _commands.Message -= OnMessage; base.OnClosed(e); }
}
