using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace SatisTakip;

internal static class InputFocusHelper
{
    public static void FocusOnLoaded(Window window, Control control, bool selectText = false)
    {
        window.ContentRendered += (_, _) => Focus(window, control, selectText);
    }

    public static void Focus(Window window, Control control, bool selectText = false)
    {
        window.Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
        {
            if (!window.IsVisible || !control.IsVisible || !control.IsEnabled) return;
            control.Focus();
            Keyboard.Focus(control);
            if (selectText && control is TextBox textBox) textBox.SelectAll();
        }));
    }
}
