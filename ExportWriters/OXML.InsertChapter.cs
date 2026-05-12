using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertChapter(Body body, Recipe r, int linesBefore = 1)
        {
            if (r.RecipeTypes.Length > 0)
            {
                InsertBlankLines(body, linesBefore);
                InsertParagraph(body, "Chapter: " + r.RecipeTypes, "RecipeChapter");
            }
        }
    }
}
