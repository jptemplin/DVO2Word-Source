using System;
using System.IO;
using System.Windows;
using System.Linq;
using Microsoft.Win32;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
using SectionsConfiguration;

namespace DVO_To_DOCX_Converter;

public partial class DOCXSettingsViewModel : ObservableObject
{
    public event EventHandler<DOCXEventArgs>? CanClose;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSectionsCommand))]
    string sectionsFile = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditStylesCommand))]
    string stylesFile = string.Empty;

    // Used to restore old settings when cancelling and
    // help determine when there are unsaved changes.
    private readonly string oldSectionsFile;
    private readonly string oldStylesFile;

    public DOCXSettingsViewModel()
    {
        oldSectionsFile = Properties.Settings.Default.SectionsFile;
        oldStylesFile   = Properties.Settings.Default.StylesFile; 

        // If user deleted a file since last run, clear out that section.
        if (!File.Exists(oldSectionsFile)) oldSectionsFile = string.Empty;
        if (!File.Exists(oldStylesFile)) oldStylesFile = string.Empty;

        SectionsFile= oldSectionsFile;
        StylesFile= oldStylesFile;
    }

    //******************************************************************************
    // Sections Commands: Choose, Clone, Edit, CanExecute Edit
    //******************************************************************************

    [RelayCommand]
    void ChooseSections()
    {
        OpenFileDialog openFileDialog = new()
        {
            Title = "Choose a sections file",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Filter = "Text files (*.txt)|*.txt",
            FilterIndex = 1,
            RestoreDirectory = true,
            Multiselect = false
        };

        if (openFileDialog.ShowDialog() == true)
        {
            string result = openFileDialog.FileName;

            if (!Path.GetExtension(result).Equals(".txt", StringComparison.CurrentCultureIgnoreCase))
            {
                System.Windows.MessageBox
                    .Show("Select a sections file.", "Invalid sections file",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            SectionsFile = result;
        }
    }

    [RelayCommand]
    void CloneSectionsTemplate()
    {
        string filename = "";
        string templateName = FileConstants.SectionsTemplateRes;

        // Use the system Save File dialog to determine where to save the Sections Template.

        SaveFileDialog saveFileDialog = new()
        {
            Title = "Save a copy of sections template",
            FileName = templateName,
            Filter = "Text files (*.txt)|*.txt",
            FilterIndex = 1,
            RestoreDirectory = true,
            OverwritePrompt = true,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (saveFileDialog.ShowDialog() == true)
        {
            filename = saveFileDialog.FileName;
        }

        if (!string.IsNullOrEmpty(filename))
        {
            try
            {
                // Save the template to disk.
                FileConstants.CopyResourceToFile(templateName, filename);
                SectionsFile = filename;
            }
            catch
            {
                System.Windows.MessageBox.Show("Unable to save sections template.", "Error Writing File",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    [RelayCommand(CanExecute = nameof(HasSelectedSections))]
    void EditSections()
    {
        Properties.Settings.Default.CurrentSectionsEdit = SectionsFile;
        Properties.Settings.Default.Save();

        if (SectionsFile.Length > 0)
        {
            SectionsConfigWindow secEdit = new()
            {
                Owner = Application.Current.Windows.OfType<DOCXSettingsWindow>().FirstOrDefault(),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            secEdit.ShowDialog();
            //try
            //{
            //    // Reference: https://tinyurl.com/2p8vef6p
            //    // UseShellExecute is new in .NET core.
            //    var proc = new Process
            //    {
            //        StartInfo = new ProcessStartInfo(SectionsFile)
            //        {
            //            UseShellExecute = true
            //        }
            //    };
            //    proc.Start();
            //}
            //catch (Exception ex)
            //{
            //    System.Windows.MessageBox.Show("Unable to open sections document.\n" + ex.Message,
            //        "Error Opening File", MessageBoxButton.OK, MessageBoxImage.Error);
            //}
        }
    }

    private bool HasSelectedSections()
    {
        return SectionsFile != string.Empty;
    }

    //******************************************************************************
    // Styles Commands: Choose, Clone, Edit, CanExecute Edit
    //******************************************************************************

    [RelayCommand]
    void ChooseStyles()
    {
        OpenFileDialog openFileDialog = new()
        {
            Title = "Choose a styles file",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Filter = "Microsoft Word files (*.docx)|*.docx",
            FilterIndex = 1,
            RestoreDirectory = true,
            Multiselect = false
        };

        if (openFileDialog.ShowDialog() == true)
        {
            string result = openFileDialog.FileName;

            if (!Path.GetExtension(result).Equals(".docx", StringComparison.CurrentCultureIgnoreCase))
            {
                System.Windows.MessageBox
                    .Show("Select a styles file.", "Invalid styles file",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            StylesFile = result;
        }

    }

    [RelayCommand]
    void CloneStylesTemplate()
    {
        string filename = "";
        string templateName = FileConstants.StylesTemplateRes;

        // Use the system Save File dialog to determine where to save the Styles Template.

        SaveFileDialog saveFileDialog = new()
        {
            Title = "Save a copy of styles template",
            FileName = templateName,
            Filter = "Microsoft Word files (*.docx)|*.docx",
            FilterIndex = 1,
            RestoreDirectory = true,
            OverwritePrompt = true,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (saveFileDialog.ShowDialog() == true)
        {
            filename = saveFileDialog.FileName;
        }

        if (!string.IsNullOrEmpty(filename))
        {
            try
            {
                // Save the template to disk.
                FileConstants.CopyResourceToFile(templateName, filename);
                StylesFile = filename;
            }
            catch
            {
                System.Windows.MessageBox.Show("Unable to save styles template.", "Error Writing File",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    [RelayCommand(CanExecute = nameof(HasSelectedStyles))]
    void EditStyles()
    {
        if (StylesFile.Length > 0)
        {
            try
            {
                // Reference: https://tinyurl.com/2p8vef6p
                // UseShellExecute is new in .NET core.
                var proc = new Process
                {
                    StartInfo = new ProcessStartInfo(StylesFile)
                    {
                        UseShellExecute = true
                    }
                };
                proc.Start();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Unable to open styles document.\n" + ex.Message,
                    "Error Opening File", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private bool HasSelectedStyles()
    {
        return StylesFile != string.Empty;
    }

    //******************************************************************************
    // Other Commands: ResetDefaults, OK, Cancal
    //******************************************************************************

    [RelayCommand]
    void ResetDefaults()
    {
        // Empty strings tells the Word exporter to use internal defaults.
        SectionsFile = string.Empty;
        StylesFile   = string.Empty;
    }

    [RelayCommand]
    void OK()
    {
        // Save changes
        Properties.Settings.Default.SectionsFile = SectionsFile;
        Properties.Settings.Default.StylesFile = StylesFile;
        Properties.Settings.Default.Save();
        CanClose?.Invoke(this, new DOCXEventArgs());
    }

    [RelayCommand]
    void Cancel()
    {
        if (SectionsFile != oldSectionsFile || StylesFile != oldStylesFile)
        {
            System.Windows.MessageBoxResult result = System.Windows.MessageBox
                .Show("Do you want to save changes?", "Save Changes?",
                MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                // Save changes
                Properties.Settings.Default.SectionsFile = SectionsFile;
                Properties.Settings.Default.StylesFile = StylesFile;
                Properties.Settings.Default.Save();
                CanClose?.Invoke(this, new DOCXEventArgs());
            }
            else if (result == System.Windows.MessageBoxResult.No)
            {
                // Don't save changes
                CanClose?.Invoke(this, new DOCXEventArgs());
            }
            else if (result == System.Windows.MessageBoxResult.Cancel)
            {
                // Cancel the close; just keep the dialog running.
                return;
            }
        }
        else
        {
            // Simply cancel the dialog.
            // Restore what's already in the inputs and close the window.
            CanClose?.Invoke(this, new DOCXEventArgs());
        }
    }

}