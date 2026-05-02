using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;
using System.Reflection.Metadata;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertSourceInfo(WordprocessingDocument document, Body body, Recipe r, int linesBefore = 1)
        {
            if ((r.Author.Length > 0) 
                || (r.Source.Length > 0) 
                || (r.AltSourceLab.Length > 0) 
                || (r.Copyright.Length > 0))
            {
                InsertBlankLines(body, linesBefore);

                if (r.Author.Length > 0)
                    InsertParagraph(body, "Author: " + r.Author, "RecipeAuthor");

                if (r.Source.Length > 0)
                    InsertParagraph(body, "Source: " + r.Source, "RecipeSource");

                if (r.Copyright.Length > 0)
                    InsertParagraph(body, "Copyright: " + r.Copyright, "RecipeCopyright");

                if (r.AltSourceLab.Length > 0)
                {
                    // Test if r.AltSourceSrc is a valid URI. If it is, insert a hyperlink.
                    // URI scheme must be http or https. A URI that starts with just www. is not valid 
                    // because hyperlinks inserted using the OpenXML SDK requires a scheme.
                    bool result = Uri.TryCreate(r.AltSourceSrc, UriKind.Absolute, out Uri uriResult)
                        && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
                    if (result)
                    {
                        InsertHyperlink(document, body, r.AltSourceLab + ": ", r.AltSourceSrc, "RecipeAltSource");
                    }
                    else
                    {
                        // Not a valid URI, so just insert the text.
                        InsertParagraph(body, r.AltSourceLab + ": " + r.AltSourceSrc, "RecipeAltSource");
                    }
                }
            }
        }
    }
}