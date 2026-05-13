using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using DVO_To_DOCX_Converter.RecipeDVO;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Input;

namespace DVO_To_DOCX_Converter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool Combine; // true = combine all files into one export.

        public struct FormatOptions
        {
            public FormatOptions() => DOCX = FDX = false;
            public bool DOCX { get; set; }
            public bool FDX { get; set; }
        }

        public FormatOptions formats;

        // Background worker puts the export work on another thread.
        // The AutoResetEvent is used by the worker to signal that it has
        // finished its temp file cleanup if the user unexpectedly closes the window.
        private readonly BackgroundWorker? worker = null;
        private readonly AutoResetEvent doneEvent = new(false);

        private readonly List<IDvoFileParser> ValidDvoFiles = [];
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
            ValidDvoFiles.Clear();

            if (!formats.DOCX && !formats.FDX)
            {
                string errorStr = $"ERROR: No export format selected above. Check at least one and try again.";
                FileNameLabel.Content = "No export format selected!";
                OutputTextMainThread(errorStr);
                OutputTextMainThread("");
                OutputTextMainThread(dropMsg);
                return;
            }

            foreach (string? file in files)
            {
                if (file == null) continue;

                string? filename = Path.GetFileName(file);
                string? extension = Path.GetExtension(filename);
                if (filename == null || extension == null) continue;

                string errMsg;
                IDvoFileParser? parser = null;
                switch (DvoFileTypeDetector.DetectFormat(file))
                {
                    case DvoFileType.DsvDvo:
                        parser = new DsvDvoFileParser(file);
                        errMsg = "";
                        break;
                    case DvoFileType.JsonDvo:
                        parser = new JsonDvoFileParser(file);
                        errMsg = "";
                        break;
                    case DvoFileType.BinaryDvo:
                        errMsg = "is an older, unsupported version of the .dvo file format.\n";
                        errMsg += "   Only .dvo files created with Cook'n 9.0 or later are supported.\n";
                        errMsg += "   Import and re-export your file with a newer version of Cook'n.";
                        break;
                    case DvoFileType.NotDvo:
                        errMsg = "is not a .dvo file.";
                        break;
                    case DvoFileType.MissingInternalFiles:
                        errMsg = "is missing one or more required internal files.\n";
                        errMsg += "   Please email support a copy of your file.";
                        break;
                    case DvoFileType.CorruptDvo:
                        errMsg = "is corrupt. It can't be read as a .dvo file.\n";
                        errMsg += "   Please email support a copy of your file.";
                        break;
                    default:
                        errMsg = "unknown file error. Please email support a copy of your file.";
                        break;
                }

                // If errMsg is not empty, then the file is not legit. Skip it.
                if (!String.IsNullOrEmpty(errMsg))
                {
                    OutputTextMainThread($"ERROR: \"{filename}\" {errMsg}");
                    continue;
                }

                // File is legit, so add it to the list of valid DVO files and display the filename in the UI.
                FileNameLabel.Content = files.Count > 1 ? "Multiple Files" : filename;
                if (parser != null) ValidDvoFiles.Add(parser);
            }
            if (ValidDvoFiles.Count > 0)
            {
                // Sort the filenames. This makes the list consistent
                // for regression testing regardles of the drop order.
                ValidDvoFiles.Sort((a, b) =>
                    StringComparer.OrdinalIgnoreCase.Compare(a.FilePath, b.FilePath));

                //Change the cursor and launch the background worker.
                //Mouse.OverrideCursor = Cursors.Wait;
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
            if (ValidDvoFiles.Count == 0) return;

            stopwatch.Restart();
            int totalRecipeCount = 0;

            // This list will aggregate recipes only if 'Combine' is true
            List<DvoRecipe> masterList = [];

            string startMsg = Combine ? "Combining" : "Processing";
            OutputText(sender, $"{startMsg} {ValidDvoFiles.Count} file(s):");

            foreach (IDvoFileParser parser in ValidDvoFiles)
            {
                // 1. Extract recipes for the current file
                // We run the Task synchronously because we are already on a background thread.
                List<DvoRecipe> fileRecipes = parser.ExtractRecipesAsync().GetAwaiter().GetResult();
                totalRecipeCount += fileRecipes.Count;

                // 2. Feedback: Let the user know we found recipes in this specific file
                string fileName = Path.GetFileName(parser.FilePath);
                OutputText(sender, $"  > {fileName}: {fileRecipes.Count} recipes found.");

                if (Combine)
                {
                    // Aggregate into the big list (uses that efficient AddRange we started with!)
                    masterList.AddRange(fileRecipes);
                }
                else
                {
                    // Export this file immediately (1:1 relationship)
                    var exporter = new RecipeExporter(fileRecipes, parser.FilePath);
                    exporter.Export(formats);

                    if (formats.DOCX)
                    {
                        OutputText(sender, $"   Exported DOCX: {exporter.DOCXFileName}");
#if DEBUG
                        ValidateWordDocument(exporter.DOCXFileName, sender!);
#endif
                    }

                    if (formats.FDX)
                        OutputText(sender, $"   Exported FDX:  {exporter.FDXFileName}");
                }
            }

            // 3. Handle the Combined Export if necessary
            if (Combine && masterList.Count > 0)
            {
                OutputText(sender, "Generating combined export files...");

                // Create a path for the combined file (e.g., using the first file's folder)
                string combinedPath = Path.Combine(
                    Path.GetDirectoryName(ValidDvoFiles[0].FilePath) ?? "",
                    "Combined.dvo"
                );

                var exporter = new RecipeExporter(masterList, combinedPath);
                exporter.Export(formats);

                if (formats.DOCX)
                {
                    OutputText(sender, $"   Combined DOCX: {exporter.DOCXFileName}");
#if DEBUG
                    ValidateWordDocument(exporter.DOCXFileName, sender!);
#endif
                }

                if (formats.FDX)
                    OutputText(sender, $"   Combined FDX:  {exporter.FDXFileName}");
            }

            // 4. Wrap up UI strings
            stopwatch.Stop();
            OutputText(sender, "");
            OutputText(sender, $"Total Recipes processed: {totalRecipeCount}");

            TimeSpan ts = stopwatch.Elapsed;
            OutputText(sender, $"Elapsed time: {ts:hh\\:mm\\:ss\\.ff}");
            OutputText(sender, "");
            OutputText(sender, dropMsg);
        }

        private static void ValidateWordDocument(string docxPath, object sender)
        {
            // Ensure the path isn't null before attempting to open
            if (string.IsNullOrEmpty(docxPath))
            {
                OutputText(sender, "Error: Document path is null or empty.");
                return;
            }

            using WordprocessingDocument wordprocessingDocument =
                WordprocessingDocument.Open(docxPath, true);

            try
            {
                OpenXmlValidator validator = new();
                var errors = validator.Validate(wordprocessingDocument);

                int count = 0;
                foreach (ValidationErrorInfo error in errors)
                {
                    count++;
                    OutputText(sender, $"Error {count}");
                    OutputText(sender, $"Description: {error.Description}");
                    OutputText(sender, $"ErrorType: {error.ErrorType}");
                    OutputText(sender, $"Node: {error.Node}");

                    // Access XPath safely; default to "N/A" if Path is null
                    OutputText(sender, $"Path: {error.Path?.XPath ?? "N/A"}");

                    // Access Uri safely; default to "N/A" if Part is null
                    OutputText(sender, $"Part: {error.Part?.Uri.ToString() ?? "N/A"}");

                    OutputText(sender, "-------------------------------------------");
                }

                OutputText(sender, $"*** Validate docx: total errors = {count}");
            }
            catch (Exception ex)
            {
                OutputText(sender, ex.Message);
            }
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

        private void BtnFDX_Checked(object sender, RoutedEventArgs e)
        {
            formats.FDX = true;
            Properties.Settings.Default.BtnFDX = formats.FDX;
            Properties.Settings.Default.Save();
        }
        private void BtnDOCX_Checked(object sender, RoutedEventArgs e)
        {
            formats.DOCX = true;
            Properties.Settings.Default.BtnDOCX = formats.DOCX;
            Properties.Settings.Default.Save();
        }
        private void BtnFDX_Unchecked(object sender, RoutedEventArgs e)
        {
            formats.FDX = false;
            Properties.Settings.Default.BtnFDX = formats.FDX;
            Properties.Settings.Default.Save();
        }
        private void BtnDOCX_Unchecked(object sender, RoutedEventArgs e)
        {
            formats.DOCX = false;
            Properties.Settings.Default.BtnDOCX = formats.DOCX;
            Properties.Settings.Default.Save();
        }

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
