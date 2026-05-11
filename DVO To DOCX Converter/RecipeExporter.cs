using DVO_To_DOCX_Converter.RecipeDVO;
using ExportWriters;
using LivingCookbookData;
using SectionsConfiguration;
using System.IO;

namespace DVO_To_DOCX_Converter;

internal class RecipeExporter(List<DvoRecipe> recipes, string dvoFilePath)
{
    // NO LONGER STATIC: Each instance holds its own recipes and paths
    public List<DvoRecipe> Recipes { get; private set; } = recipes;
    public string DVOFileName { get; private set; } = dvoFilePath;
    public string DOCXFileName { get; private set; } = Path.ChangeExtension(dvoFilePath, ".docx");
    public string FDXFileName { get; private set; } = Path.ChangeExtension(dvoFilePath, ".fdx");

    public void Export(MainWindow.FormatOptions formats)
    {
        // 1. Guard Clause: If neither format is selected, exit early
        if (!formats.FDX && !formats.DOCX) return;

        // 2. Create the export data object
        LCExportData lcData = FDXFile.CreateFDXFile(DVOFileName, Recipes);

        // 3. Pattern Match: Ensure lcData and Recipes exist before proceeding
        // This creates a local 'recipes' variable that is guaranteed non-null
        if (lcData?.Recipes is { } recipes)
        {
            // Sort if necessary
            if (recipes.Count > 1)
            {
                recipes.Sort((x, y) => string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase));
            }

            // 4. Write the files using the validated data
            if (formats.FDX)
            {
                FDXFile.WriteXMLFile(lcData, FDXFileName);
            }

            if (formats.DOCX)
            {
                // Delete any old file. If we can't, it's usually because the user has the
                // document already open in Microsoft Word.
                try
                {
                    File.Delete(DOCXFileName);
                }
                catch (System.Exception)
                {
                    // An empty string allows the caller to issue its own messages.
                    return;
                }

                // Get the section tokens. Use any the user specified, else get the default set of 
                // tokens from the app resources.

                List<string> tokens;

                string sections = DVO_To_DOCX_Converter.Properties.Settings.Default.SectionsFile;
                if (!string.IsNullOrEmpty(sections))
                {
                    tokens = SectionsUtilities.GetSectionTokensFromFile(sections);
                }
                else
                {
                    string tokenDefaults = FileConstants.ReadResourceFileToString(FileConstants.SectionsTemplateRes);
                    tokens = SectionsUtilities.GetSectionTokensFromString(tokenDefaults);
                }

                if (tokens.Count == 0)
                {
                    // What should happen if there are no tokens in the file?
                    // If the user is using the sections editor, this should not happen.
                    // No tokens will generate blank recipes.
                }

                // The standard styles template is always needed as the base for the new doc.
                // We get this template from the app resources.
                // The '!' tells the compiler we know this won't be null at runtime.

                Stream stdStyles = FileConstants.CopyResourceToStream(FileConstants.StyleDefaultsRes)!;

                // Get the user styles file. Use any the user specified,
                // else if blank, we'll end up just using the stdStyles.

                string userStyles = DVO_To_DOCX_Converter.Properties.Settings.Default.StylesFile;

                // Write out the Word document.

                bool includeTOC = (lcData.Recipes.Count > 1);
                bool insertIndexOverride = includeTOC;
                FileWriters.WriteOXMLFile(lcData, DOCXFileName, userStyles, stdStyles, tokens, insertIndexOverride, includeTOC);
            }
        }
    }
}