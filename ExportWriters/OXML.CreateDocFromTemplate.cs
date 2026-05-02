using DocumentFormat.OpenXml.Packaging;
using System.Xml.Linq;
using System.Xml;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void CreateDocFromTemplate(string pathDOCX, string pathUserStyles, Stream stdStyles)
        {
            // Create the output file from a template.
            // ALL FORMATTING IS DONE THROUGH THE TEMPLATE STYLES!!!

            // Create the initial output file from the standard template.
            using FileStream outFile = new(pathDOCX, FileMode.Create);
            stdStyles.CopyTo(outFile);
            outFile.Close();

            // If there is a user-supplied styles docx, replace the standard
            // styles with the user ones.
            if (pathUserStyles != string.Empty)
            {
                ReplaceStyles(pathUserStyles, pathDOCX);
            }
        }

        // Replace the styles in the "to" document with the styles in
        // the "from" document.
        private static void ReplaceStyles(string fromDoc, string toDoc)
        {
            // Extract and replace the styles part.
            var node = ExtractStylesPart(fromDoc, false);
            if (node != null)
                ReplaceStylesPart(toDoc, node, false);

            // Extract and replace the stylesWithEffects part. To fully support 
            // round-tripping from Word 2010 to Word 2007, you should 
            // replace this part, as well.
            node = ExtractStylesPart(fromDoc);
            if (node != null)
                ReplaceStylesPart(toDoc, node);
            return;
        }

        // Given a file and an XDocument instance that contains the content of 
        // a styles or stylesWithEffects part, replace the styles in the file 
        // with the styles in the XDocument.
        private static void ReplaceStylesPart(string fileName, XDocument newStyles,
          bool setStylesWithEffectsPart = true)
        {
            // Open the document for write access and get a reference.
            using var document =
                WordprocessingDocument.Open(fileName, true);
            // Get a reference to the main document part.
            var docPart = document.MainDocumentPart;

            // Assign a reference to the appropriate part to the
            // stylesPart variable.
            StylesPart stylesPart = null;
            if (setStylesWithEffectsPart)
                stylesPart = docPart.StylesWithEffectsPart;
            else
                stylesPart = docPart.StyleDefinitionsPart;

            // If the part exists, populate it with the new styles.
            if (stylesPart != null)
            {
                newStyles.Save(new StreamWriter(stylesPart.GetStream(
                  FileMode.Create, FileAccess.Write)));
            }
        }

        // Extract the styles or stylesWithEffects part from a 
        // word processing document as an XDocument instance.
        private static XDocument ExtractStylesPart(
          string fileName,
          bool getStylesWithEffectsPart = true)
        {
            // Declare a variable to hold the XDocument.
            XDocument styles = null;

            // Open the document for read access and get a reference.
            using (var document =
                WordprocessingDocument.Open(fileName, false))
            {
                // Get a reference to the main document part.
                var docPart = document.MainDocumentPart;

                // Assign a reference to the appropriate part to the
                // stylesPart variable.
                StylesPart stylesPart = null;
                if (getStylesWithEffectsPart)
                    stylesPart = docPart.StylesWithEffectsPart;
                else
                    stylesPart = docPart.StyleDefinitionsPart;

                // If the part exists, read it into the XDocument.
                if (stylesPart != null)
                {
                    using var reader = XmlReader.Create(
                      stylesPart.GetStream(FileMode.Open, FileAccess.Read));
                    // Create the XDocument.
                    styles = XDocument.Load(reader);
                }
            }
            // Return the XDocument instance.
            return styles;
        }
    }
}
