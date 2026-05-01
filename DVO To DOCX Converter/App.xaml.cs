using System.Configuration;
using System.Data;
using System.Windows;

namespace DVO_To_DOCX_Converter
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            MainWindow wnd = new();
            if (e.Args.Length == 1) wnd.SuppressVersion();
            wnd.Show();
        }
    }
}
