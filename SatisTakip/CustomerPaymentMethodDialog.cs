using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SatisTakip;

public sealed class CustomerPaymentMethodDialog : Window
{
    public string PaymentMethod { get; private set; } = "";

    public CustomerPaymentMethodDialog(decimal amount)
    {
        Title = "Tahsilat ödeme şekli";
        Width = 430;
        Height = 250;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ResizeMode = ResizeMode.NoResize;

        var panel = new StackPanel { Margin = new Thickness(28) };
        panel.Children.Add(new TextBlock
        {
            Text = $"Tahsilat tutarı: {amount:N2} TL",
            FontSize = 21,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 0, 22)
        });

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        AddMethodButton(buttons, "Nakit");
        AddMethodButton(buttons, "Kart");
        AddMethodButton(buttons, "Karma");
        panel.Children.Add(buttons);
        Content = panel;
    }

    private void AddMethodButton(Panel panel, string method)
    {
        var button = new Button
        {
            Content = method,
            MinWidth = 100,
            Padding = new Thickness(12, 10, 12, 10),
            Margin = new Thickness(5, 0, 5, 0),
            Background = new SolidColorBrush(Color.FromRgb(23, 107, 135)),
            Foreground = Brushes.White,
            BorderThickness = new Thickness(0)
        };
        button.Click += (_, _) =>
        {
            PaymentMethod = method;
            DialogResult = true;
        };
        panel.Children.Add(button);
    }
}
