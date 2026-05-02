using System.Windows;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Windows.Controls;
using System.IO;
using System.Text.Json;
using DVO_To_DOCX_Converter;
using System.Text.Json.Serialization;

namespace SectionsConfiguration
{
    using ListData = ObservableCollection<ListBoxData>;

    public class ListBoxData
    {
        public string? Token { get; set; }
        public string? Label { get; set; }
    }

    // JSON classes for token data.
    public class SectionToken
    {
        [JsonPropertyName("token")]
        public string? Token { get; set; }

        [JsonPropertyName("label")]
        public string? Label { get; set; }
    }

    // JSON class for array of tokens.
    public class SectionTokens
    {
        [JsonPropertyName("tokens")]
        public SectionToken[]? Tokens { get; set; }
    }

    public partial class SectionsConfigWindow : Window
    {
        public ListData LeftDataList { get; set; }
        public ListData RightDataList { get; set; }

        public string sectionsFile = string.Empty;
        
        ListBoxData? currentItemSelected;
        int currentItemIndex;
        bool unsavedChanges = false;

        public SectionsConfigWindow()
        {
            unsavedChanges = false;
            LeftDataList = [];
            RightDataList = [];
            LoadListBoxData(LeftDataList);

            sectionsFile = DVO_To_DOCX_Converter.Properties.Settings.Default.CurrentSectionsEdit;

            List<string> goodTokens = SectionsUtilities.GetSectionTokensFromFile(sectionsFile);

            foreach (string token in goodTokens)
            {
                for (int i = 0; i < LeftDataList.Count; i++)
                {
                    if (token == LeftDataList[i].Token)
                    {
                        RightDataList.Add(LeftDataList[i]);
                        LeftDataList.RemoveAt(i);
                        break;
                    }
                }
            }
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LeftListBox.ItemsSource = LeftDataList;
            RightListBox.ItemsSource = RightDataList;
            UpdateWindowControls();
        }

        private static void LoadListBoxData(ListData list)
        {
            // Read the complete list of allowable sections (token, label)
            // from a JSON file in the program directory.
            string json = FileConstants.ReadResourceFileToString(FileConstants.SectionDefaultsRes);
            SectionTokens? tokens = JsonSerializer.Deserialize<SectionTokens>(json);
            
            if (tokens?.Tokens != null)
            {
                foreach (SectionToken token in tokens.Tokens)
                {
                    list.Add(new ListBoxData { Token = token.Token, Label = token.Label });
                }
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Find the right item and it's value and index
            if (LeftListBox.SelectedValue == null) return;

            currentItemSelected = (ListBoxData)LeftListBox.SelectedValue;
            currentItemIndex = LeftListBox.SelectedIndex;

            RightDataList.Add(currentItemSelected);
            LeftDataList.RemoveAt(currentItemIndex);
            unsavedChanges = true;
            UpdateWindowControls();

            // Change the selection after the deletion.
            if (LeftDataList.Count == 0)
            {
                // Quit if there's nothing in the list left to highlight.
                return;
            }
            else if (currentItemIndex == LeftDataList.Count)
            {
                // If we deleted the last list item, highlight the one above
                // (it's the new last item!).
                LeftListBox.SelectedItem = LeftListBox.Items.GetItemAt(currentItemIndex - 1);
            }
            else
            {
                // We deleted somthing in the middle; highlight the same index.
                LeftListBox.SelectedItem = LeftListBox.Items.GetItemAt(currentItemIndex);
            }
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            // Find the right item and it's value and index
            if (RightListBox.SelectedValue == null) return;
            currentItemSelected = (ListBoxData)RightListBox.SelectedValue;
            currentItemIndex = RightListBox.SelectedIndex;

            LeftDataList.Add(currentItemSelected);
            RightDataList.RemoveAt(currentItemIndex);
            unsavedChanges = true;
            UpdateWindowControls();

            // Change the selection after the deletion.
            if (RightDataList.Count == 0)
            {            
                // Quit if there's nothing in the list left to highlight.
                return;
            }
            else if (currentItemIndex == RightDataList.Count)
            {
                // If we deleted the last list item, highlight the one above
                // (it's the new last item!).
                RightListBox.SelectedItem = RightListBox.Items.GetItemAt(currentItemIndex - 1);
            }
            else
            {
                // We deleted somthing in the middle; highlight the same index.
                RightListBox.SelectedItem = RightListBox.Items.GetItemAt(currentItemIndex);
            }
        }

        private void MoveUpButton_Click(object sender, RoutedEventArgs e)
        {
            // Find the right item and it's value and index
            if (RightListBox.SelectedValue == null) return;
            currentItemSelected = (ListBoxData)RightListBox.SelectedValue;
            currentItemIndex = RightListBox.SelectedIndex;

            if (currentItemIndex > 0)
            {
                RightDataList.Move(currentItemIndex, currentItemIndex - 1);
                unsavedChanges = true;
            }
            UpdateWindowControls();
        }

        private void MoveDownButton_Click(object sender, RoutedEventArgs e)
        {
            // Find the right item and it's value and index
            if (RightListBox.SelectedValue == null) return;
            currentItemSelected = (ListBoxData)RightListBox.SelectedValue;
            currentItemIndex = RightListBox.SelectedIndex;
            
            if (currentItemIndex < RightDataList.Count - 1)
            {
                RightDataList.Move(currentItemIndex, currentItemIndex + 1);
                unsavedChanges = true;
            }
            UpdateWindowControls();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            LeftDataList.Clear();
            RightDataList.Clear();
            LoadListBoxData(LeftDataList);
            unsavedChanges = true;
            UpdateWindowControls();
        }

        private void DefaultButton_Click(object sender, RoutedEventArgs e)
        {
            LeftDataList.Clear();
            RightDataList.Clear();
            LoadListBoxData(RightDataList);
            unsavedChanges = true;
            UpdateWindowControls();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string selectedTokens = "";
            foreach (ListBoxData lbd in RightDataList)
            {
                selectedTokens += "{" + lbd.Token + "}\n";
            }
            //MessageBox.Show(selectedTokens);

            unsavedChanges = !SectionsUtilities.SaveTokens(selectedTokens, sectionsFile);
            UpdateWindowControls();
            // Set the notification area on a successfull save.
            if (!unsavedChanges) NotifyLabel.Content = "Configuration saved.";
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            if (unsavedChanges)
            {
                // Configure the message box to be displayed
                string messageBoxText = "Do you want to save changes?";
                string caption = "Word Document Section Order";
                MessageBoxButton button = MessageBoxButton.YesNoCancel;
                MessageBoxImage icon = MessageBoxImage.Warning;
                // Display message box
                MessageBoxResult result = MessageBox.Show(messageBoxText, caption, button, icon);
                // Process message box results
                if (result == MessageBoxResult.Yes)
                {
                    if (RightDataList.Count == 0)
                    {
                        messageBoxText = "Nothing to save. Add items to Selected Sections\n" +
                                         "or click Exit and answer \"No\" to exit without\n" +
                                         "saving your changes.";
                        button = MessageBoxButton.OK;
                        icon = MessageBoxImage.Error;
                        _ = MessageBox.Show(messageBoxText, caption, button, icon);
                        return;
                    }
                    else SaveButton_Click(sender, e);
                }
                else if (result == MessageBoxResult.No)
                {
                    unsavedChanges = false; // Ignore the changes.
                }
                else
                {
                    return; // Cancel means don't close the window!
                }
            }
            this.Close();
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (unsavedChanges)
            {
                e.Cancel = true; // Give user one last chance to save changes.
                NotifyLabel.Content = "You have unsaved changes. Click Save or Exit.";
            }
        }

        private void LeftSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateWindowControls();
        }

        private void RightSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateWindowControls();
        }

        private void UpdateWindowControls()
        {
            AddButton.IsEnabled = LeftDataList.Count > 0;
            AddButton.IsEnabled = LeftListBox.SelectedItem != null;

            RemoveButton.IsEnabled = RightDataList.Count > 0;
            RemoveButton.IsEnabled = RightListBox.SelectedItem != null;

            UpButton.IsEnabled = DownButton.IsEnabled = RightDataList.Count > 1;
            UpButton.IsEnabled = DownButton.IsEnabled = RightListBox.SelectedItem != null;

            SaveButton.IsEnabled = unsavedChanges && RightDataList.Count > 0;
            if (SaveButton.IsEnabled) NotifyLabel.Content = "";
        }
    }
}