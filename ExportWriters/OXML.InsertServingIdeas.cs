using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertServingIdeas(Body body, Recipe r, int linesBefore = 1)
        {
            if (r.ServingIdeas.Length > 0)
            {
                InsertParagraph(body, "Serving Ideas", "RecipeServIdeasTitle", linesBefore);
                InsertParagraph(body, r.ServingIdeas, "RecipeServIdeas");
            }
        }
    }
}