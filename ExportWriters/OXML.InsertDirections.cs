using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertDirections(WordprocessingDocument document, Recipe r, int linesBefore = 1)
        {
            if (r.RecipeProcedures != null && r.RecipeProcedures.Count > 0)
            {
                Body body = document.MainDocumentPart.Document.Body;

                InsertParagraph(body, "Directions", "RecipeDirectionsTitle", linesBefore);

                int count = 0;
                foreach (var procedure in r.RecipeProcedures)
                {
                    string procStr = "";
                    string styleName = "";

                    count++;
                    procStr = count + ".\t" + procedure.ProcedureText;
                    styleName = "RecipeDirection";

                    if (procStr.Contains("<a ", StringComparison.OrdinalIgnoreCase))
                    {
                        // High-cost: Regex and Relationship building
                        ProcessTextWithEmbeddedLinks(document, body, procStr, styleName);
                    }
                    else
                    {
                        // Low-cost: Just a standard paragraph
                        InsertParagraph(body, procStr, styleName);
                    }

                    // If the procedure step has an image, put it in a new paragraph after it.
                    if (procedure.Image != null)
                    {
                        InsertDirectionImage(document, procedure.Image, 1.5d, "RecipeDirectionImage", 0);
                    }
                }
            }
        }
    }
}
