using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace DVO_To_DOCX_Converter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool Combine; // true = combine all files into one export.
        private bool keepDOCX;
        private bool keepFDX;
        private bool insertIndex;

        // Background worker puts the export work on another thread.
        // The AutoResetEvent is used by the worker to signal that it has
        // finished its temp file cleanup if the user unexpectedly closes the window.
        private readonly BackgroundWorker? worker = null;
        private readonly AutoResetEvent doneEvent = new(false);

        private readonly List<string> legitRecipes = [];
        private readonly Stopwatch stopwatch = new();
        private readonly string dropMsg =
            "Drag/drop or copy/paste one or more Cook'n .dvo files here...";

        public MainWindow()
        {
            InitializeComponent();
            KeyDown += MainWindow_KeyDown;
            FileDropTarget.Items.Add(dropMsg);

            BtnDOCX.IsChecked = true;
            BtnSettings.IsEnabled= true;

            CbCombined.IsChecked = false;
            Combine = false;

            FileDropTarget.BorderThickness = new Thickness(1);

            Title += " - v" + typeof(MainWindow).Assembly.GetName().Version;
#if DEBUG
            Title += " - DEBUG";
#endif

            // Set up background worker and its callbacks.
            worker = new BackgroundWorker
            {
                WorkerReportsProgress = true,
                WorkerSupportsCancellation = true
            };
            worker.DoWork += Worker_DoWork;
            worker.ProgressChanged += Worker_ProgressChanged;
            worker.RunWorkerCompleted += Worker_RunWorkerCompleted;

            // Set up a callback event whenever the listbox changes so that
            // we can scroll the last message into view.
            ((INotifyCollectionChanged)FileDropTarget.Items).CollectionChanged
                += FileDropTarget_CollectionChanged;
        }

        public void SuppressVersion()
        {
            Title = typeof(MainWindow).Assembly.GetName().Name;
        }

        // Files can be input to this program in several ways:
        // 1) Drag and drop files into the listbox area.
        // 2) Copy files, right-click anywhere in the program window, select paste from pop-up.
        // 3) Copy files, click the program window to get focus, press CTRL+V to paste.

        private void CxmOpened(object sender, RoutedEventArgs args)
        {
            // Only allow paste if there are files in the clipboard to paste.
            cxmItemPaste.IsEnabled = Clipboard.ContainsFileDropList();
        }

        private void MenuItem_Paste(object sender, RoutedEventArgs e)
        {
            if (Clipboard.ContainsFileDropList())
            {
                StringCollection files = Clipboard.GetFileDropList();
                ProcessFiles(files);
            }
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyboardDevice.Modifiers == ModifierKeys.Control)
            {
                if (e.Key == Key.V)
                {
                    if (Clipboard.ContainsFileDropList())
                    {
                        StringCollection files = Clipboard.GetFileDropList();
                        ProcessFiles(files);
                    }
                    else
                    {
                        FileNameLabel.Content = "";
                        string errorStr = $"ERROR: There are no files to paste. Copy some files and try again.";
                        OutputTextMainThread("");
                        OutputTextMainThread(errorStr);
                    }
                }
            }
        }

        private void FileDropTarget_Drop(object sender, DragEventArgs e)
        {
            // Files were dropped, so restore the drop area border thickness.
            FileDropTarget.BorderThickness = new Thickness(1);

            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] filesArray = (string[])e.Data.GetData(DataFormats.FileDrop);
                StringCollection files = [.. filesArray];
                ProcessFiles(files);
            }
        }

        private void ProcessFiles(StringCollection files)
        {
            FileNameLabel.Content = "";
            FileDropTarget.Items.Clear();
            legitRecipes.Clear();

            keepDOCX = BtnDOCX.IsChecked.GetValueOrDefault();
            keepFDX = BtnFDX.IsChecked.GetValueOrDefault();
            insertIndex = false;

            if (!keepDOCX && !keepFDX) 
            {
                string errorStr = $"ERROR: No export format selected. Select one and try again.";
                OutputTextMainThread("");
                OutputTextMainThread(errorStr);
                return;
            }

            foreach (var file in files)
            {
                string? filename = Path.GetFileName(file);
                string? extension = Path.GetExtension(filename)?.ToLower();

                if (extension == ".mz2" || extension == ".mx2")
                {
                    FileNameLabel.Content = files.Count > 1 ? "Multiple Files" : filename;
                    if (file != null) legitRecipes.Add(file);
                }
                else
                {
                    string errorStr = $"ERROR: {filename} is not a Cook'n .dvo file.";
                    OutputTextMainThread(errorStr);
                }
            }
            if (legitRecipes.Count > 0)
            {
                // Sort the filenames. This makes the list consistent
                // for regression testing regardles of the drop order.
                legitRecipes.Sort();

                //Change the cursor and launch the background worker.
                Mouse.OverrideCursor = Cursors.Wait;
                worker?.RunWorkerAsync();
            }
            else
            {
                OutputTextMainThread("");
                OutputTextMainThread(dropMsg);
            }
        }

        private void FileDropTarget_CollectionChanged(object? sender, 
            NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add && e.NewItems != null && e.NewItems.Count > 0)
            {
                var item = e.NewItems[0];
                if (item != null)
                {
                    FileDropTarget.ScrollIntoView(item);
                }
            }
        }

        void Worker_DoWork(object? sender, DoWorkEventArgs e)
        {
            ProcessRecipes(sender, e);

            // Signal that the worker is done. This indicates that
            // it's safe to close the window if the user requested it
            // (i.e. the worker has done all its cleanup).
            doneEvent.Set();
        }

        void Worker_ProgressChanged(object? sender, ProgressChangedEventArgs e)
        {
            // Async update of the listbox.
            if (e.UserState != null) FileDropTarget.Items.Add(e.UserState);
        }

        void Worker_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
        {
            Mouse.OverrideCursor = null; // Reset the cursor to normal.
        }

        private void Window_Closing(object? sender, CancelEventArgs e)
        {
            // Use ?. to ensure we don't call CancelAsync on a null object.
            worker?.CancelAsync();

            // If the background worker is still running, wait for it
            // to finish before closing the window. If we don't wait,
            // the worker won't have time to clean up after itself,
            // perhaps leaving behind the uncompressed recipe file.
            if (worker?.IsBusy == true) doneEvent.WaitOne();
        }

        private void BtnExit_Click(object? sender, RoutedEventArgs e)
        {
            // Safe call to CancelAsync
            worker?.CancelAsync();
            Close();
        }

        private void ProcessRecipes(object? sender, DoWorkEventArgs e)
        {
            if (legitRecipes.Count == 0) return;

            stopwatch.Restart();

            string msg = $"Processing {legitRecipes.Count} file";
            if (legitRecipes.Count > 1) msg += "s";
            msg += ":";
            OutputText(sender, msg);

            int recipeCount = 0;

            if (Combine)
            {
                OutputText(sender, "Combining all dropped files into one export file.");
                //recipeCount += MCUtils.ProcessRecipeFiles(legitRecipes, keepDOCX, keepFDX, insertIndex, sender);
            }
            else
            {
                OutputText(sender, "Writing an export file for each dropped file.");
                foreach (string file in legitRecipes)
                {
                    List<string> filelist = [file];
                    //recipeCount += MCUtils.ProcessRecipeFiles(filelist, keepDOCX, keepFDX, insertIndex, sender);
                }
            }

            OutputText(sender, "");
            OutputText(sender, "Recipes processed: " + recipeCount);

            TimeSpan ts = stopwatch.Elapsed;
            string elapsedTime = String.Format("Elapsed time: {0:00}:{1:00}:{2:00}.{3:00}",
                ts.Hours, ts.Minutes, ts.Seconds,
                ts.Milliseconds / 10);
            OutputText(sender, elapsedTime);

            OutputText(sender, "");
            OutputText(sender, dropMsg);
        }

        private static void OutputText(object? sender, string msg)
            => (sender as BackgroundWorker)?.ReportProgress(0, msg);
        private void OutputTextMainThread(string msg)
            => FileDropTarget.Items.Add(msg);

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            // Launch the About Window.
            var aboutWindow = new AboutWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            _ = aboutWindow.ShowDialog();
        }

        private void CbCombined_Checked(object sender, RoutedEventArgs e) => Combine = true;
        private void CbCombined_Unchecked(object sender, RoutedEventArgs e) => Combine = false;
        private void FileDropTarget_DragEnter(object sender, DragEventArgs e)
            => FileDropTarget.BorderThickness = new Thickness(5);
        private void FileDropTarget_DragLeave(object sender, DragEventArgs e)
            => FileDropTarget.BorderThickness = new Thickness(1);

        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            DOCXSettingsWindow settingsWindow = new()
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            _ = settingsWindow.ShowDialog();
        }

        private void BtnDOCX_Click(object sender, RoutedEventArgs e)
        {
            BtnSettings.IsEnabled = BtnDOCX.IsChecked.GetValueOrDefault();
        }

        private void BtnUserGuide_Click(object sender, RoutedEventArgs e)
        {
            string filename = "";
            string userGuideName = FileConstants.UserGuideRes;

            // Use the system Save File dialog to determine where to save the User Guide.

            SaveFileDialog saveFileDialog = new()
            {
                Title = "Save a copy of user guide",
                FileName = userGuideName,
                Filter = "PDF document (*.pdf)|*.pdf",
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
                    FileConstants.CopyResourceToFile(userGuideName, filename);
                }
                catch
                {
                    System.Windows.MessageBox.Show("Unable to save user guide.", "Error Writing File",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

}
