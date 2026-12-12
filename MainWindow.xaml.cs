using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace uhqHubDemo;

public partial class MainWindow : Window
{
    private bool _menuVisible = true;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => PositionTargets();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.RightShift)
        {
            _menuVisible = !_menuVisible;
            MenuPanel.Visibility = _menuVisible ? Visibility.Visible : Visibility.Collapsed;
            e.Handled = true;
        }
    }

    private void SceneCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => PositionTargets();

    private void PositionTargets()
    {
        if (SceneCanvas.ActualWidth < 10 || SceneCanvas.ActualHeight < 10) return;

        Canvas.SetLeft(Target1, SceneCanvas.ActualWidth * 0.48);
        Canvas.SetTop(Target1, SceneCanvas.ActualHeight * 0.28);
        Canvas.SetLeft(Target2, SceneCanvas.ActualWidth * 0.18);
        Canvas.SetTop(Target2, SceneCanvas.ActualHeight * 0.18);
        Canvas.SetLeft(Target3, SceneCanvas.ActualWidth * 0.78);
        Canvas.SetTop(Target3, SceneCanvas.ActualHeight * 0.32);

        SnapLine.X1 = SceneCanvas.ActualWidth * 0.50;
        SnapLine.Y1 = SceneCanvas.ActualHeight - 12;
        SnapLine.X2 = SceneCanvas.ActualWidth * 0.54;
        SnapLine.Y2 = SceneCanvas.ActualHeight * 0.43;
        Canvas.SetLeft(MouseDot, SnapLine.X1 - 4);
        Canvas.SetTop(MouseDot, SnapLine.Y1 - 4);
    }

    private void SceneCanvas_MouseMove(object sender, MouseEventArgs e)
    {
        var p = e.GetPosition(SceneCanvas);
        SnapLine.X1 = p.X;
        SnapLine.Y1 = p.Y;
        Canvas.SetLeft(MouseDot, p.X - 4);
        Canvas.SetTop(MouseDot, p.Y - 4);
    }

    private void Option_Changed(object sender, RoutedEventArgs e)
    {
        if (SceneCanvas is null || sender is not CheckBox check) return;

        bool on = check.IsChecked == true;
        switch (check.Content?.ToString())
        {
            case "Box ESP":
                foreach (var target in new[] { Target1, Target2, Target3 })
                {
                    foreach (var border in target.Children.OfType<Border>())
                    {
                        // The outer outline is the first Border in each target canvas.
                        if (border.BorderThickness.Left > 0)
                            border.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
                    }
                }
                break;

            case "Name ESP":
                foreach (var target in new[] { Target1, Target2, Target3 })
                {
                    foreach (var label in target.Children.OfType<TextBlock>())
                    {
                        if (label.Text.StartsWith("Dummy ", StringComparison.Ordinal))
                            label.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
                    }
                }
                break;

            case "Health Bar":
                foreach (var target in new[] { Target1, Target2, Target3 })
                {
                    foreach (var rectangle in target.Children.OfType<Rectangle>())
                        rectangle.Visibility = on ? Visibility.Visible : Visibility.Collapsed;

                    foreach (var hpLabel in target.Children.OfType<TextBlock>())
                    {
                        if (hpLabel.Text.EndsWith(" HP", StringComparison.Ordinal))
                            hpLabel.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
                    }
                }
                break;

            case "Mouse Snap Line":
                SnapLine.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
                MouseDot.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
                break;
        }
    }
}
