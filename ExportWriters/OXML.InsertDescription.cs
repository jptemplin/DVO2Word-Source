using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertDescription(WordprocessingDocument document, Body body, Recipe r, int linesBefore = 1)
        {
            if (r.Description.Length > 0)
            {
                InsertBlankLines(body, linesBefore);

                if (r.Description.Contains("<a ", StringComparison.OrdinalIgnoreCase))
                {
                    // High-cost: Regex and Relationship building
                    ProcessTextWithEmbeddedLinks(document, body, r.Description, "RecipeDescription");
                }
                else
                {
                    // Low-cost: Just a standard paragraph
                    InsertParagraph(body, r.Description, "RecipeDescription");
                }
            }
        }
    }
}