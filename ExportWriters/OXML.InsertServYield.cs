using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertServingsAndYield(Body body, Recipe r, int linesBefore = 1)
        {
            if ((r.Servings > 0) || (r.Yield.Length > 0))
            {
                // Only insert the lines if there is content in this section.
                InsertBlankLines(body, linesBefore);

                if (r.Servings > 0)
                {
                    InsertParagraph(body, "Servings: " + r.Servings, "RecipeServings");
                }

                if (r.Yield.Length > 0)
                {
                    InsertParagraph(body, "Yield: " + r.Yield, "RecipeYield");
                }
            }
        }
    }
}
