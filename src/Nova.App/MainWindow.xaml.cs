using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Nova.Core;

namespace Nova.App;

public partial class MainWindow : Window
{
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    public MainWindow()
    {
        InitializeComponent();
        var result = ThemeRepository.Load(Path.Combine(AppContext.BaseDirectory, "themes"));
        ThemeList.ItemsSource = result.Themes;
        ThemeList.SelectedIndex = 0;
        Status.Text = result.Errors.Count > 0
            ? string.Join(Environment.NewLine, result.Errors)
            : $"{result.Themes.Count} temas carregados. Pré-visualizar não altera o Windows.";
    }

    // Barra de título escura (ignorada em versões antigas do Windows 10)
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var on = 1;
        _ = DwmSetWindowAttribute(new WindowInteropHelper(this).Handle, 20, ref on, sizeof(int));
    }

    void Navigate(object sender, RoutedEventArgs e)
    {
        if (ThemesPage is null || AboutPage is null) return;
        var themes = NavThemes.IsChecked == true;
        ThemesPage.Visibility = themes ? Visibility.Visible : Visibility.Collapsed;
        AboutPage.Visibility = themes ? Visibility.Collapsed : Visibility.Visible;
    }
}
