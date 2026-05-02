using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertNotes(Body body, Recipe r, int linesBefore = 1)
        {
            if (r.Notes.Length > 0)
            {
                InsertParagraph(body, "Notes", "RecipeNotesTitle", linesBefore);
                InsertParagraph(body, r.Notes, "RecipeNotes");
            }
        }
    }
}