using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace DesktopClient;

public partial class HomeWindow : Window
{
    public HomeWindow()
    {
        InitializeComponent();
    }

    private void ExitBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (File.Exists("auth.txt"))
            File.Delete("auth.txt");

        Session.Token = "";
        new MainWindow().Show();
        this.Close();

    }
}