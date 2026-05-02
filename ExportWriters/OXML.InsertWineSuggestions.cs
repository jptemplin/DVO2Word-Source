using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertWineSuggestions(Body body, Recipe r, int linesBefore = 1)
        {
            if (r.WinePairings.Length > 0)
            {
                InsertParagraph(body, "Suggested Wine", "RecipeWineTitle", linesBefore);
                InsertParagraph(body, r.WinePairings, "RecipeWine");
            }
        }
    }
}