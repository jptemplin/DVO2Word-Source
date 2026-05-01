using System.Diagnostics;
using System.Windows;
using System.Windows.Navigation;

namespace DVO_To_DOCX_Converter
{
    /// <summary>
    /// Interaction logic for AboutWindow.xaml
    /// </summary>
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();
            Title += " - " + typeof(MainWindow).Assembly.GetName().Version;
            TbVersion.Text = Title;
            Loaded += AboutWindow_Loaded;
        }

        void AboutWindow_Loaded(object sender, RoutedEventArgs e)
        {
        }

        void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }

        void Email_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }
    }
}
