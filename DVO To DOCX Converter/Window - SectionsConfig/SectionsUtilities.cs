using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Linq;

namespace SectionsConfiguration
{
    public static class SectionsUtilities
    { 
        public static List<string> GetSectionTokensFromFile(string tokensFile)
        {
            if (File.Exists(tokensFile)) 
            {
                string tokenString = File.ReadAllText(tokensFile);
                return GetSectionTokensFromString(tokenString);
            }

            return [];
        }

        public static List<string> GetSectionTokensFromString(string tokenString)
        {
            char[] charsToRemove = ['{', '}', ' '];
            char[] delimiterChars = [' ', ',', '.', ':', '\t', '\r', '\n'];

            List<string> foundTokens = [];

            // Remove any braces.
            tokenString = new string(tokenString.Where(c => !charsToRemove.Contains(c)).ToArray());

            // Spilit the tokens by the delimiters.
            string[] tokens = tokenString.Split(delimiterChars, StringSplitOptions.RemoveEmptyEntries);

            foreach (var token in tokens)
            {
                string tokenLower = token.ToLower(new CultureInfo("en-US"));
                foundTokens.Add(tokenLower);
            }

            return foundTokens;
        }

        public static bool SaveTokens(string tokens, string sectionsFile)
        {
            try
            {
                File.WriteAllText(sectionsFile, tokens);
            }
            catch (Exception e)
            {
                // Configure the message box to be displayed
                string messageBoxText = $"Error writing configuration file:\n{e.Message}\nFile not saved.";
                string caption = "Save Error";
                MessageBoxButton button = MessageBoxButton.OK;
                MessageBoxImage icon = MessageBoxImage.Error;
                // Display message box
                MessageBox.Show(messageBoxText, caption, button, icon);
                return false;
            }
            return true;
        }
    }
}
