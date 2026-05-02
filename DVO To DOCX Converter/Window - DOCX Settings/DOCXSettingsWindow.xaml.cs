using System.Windows;

namespace DVO_To_DOCX_Converter
{
    /// <summary>
    /// Interaction logic for DOCXSettingsWindow.xaml
    /// </summary>
    public partial class DOCXSettingsWindow : Window
    {
        public DOCXSettingsWindow()
        {
            InitializeComponent();

            var viewModel = (DOCXSettingsViewModel)DataContext;
            viewModel.CanClose += SettingsWindowDone;
        }

        private void SettingsWindowDone(object? sender, DOCXEventArgs e)
        {
            Close();
        }
    }
}
