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

                ProcessTextWithEmbeddeds(document, body, r.Description, "RecipeDescription");
            }
        }
    }
}