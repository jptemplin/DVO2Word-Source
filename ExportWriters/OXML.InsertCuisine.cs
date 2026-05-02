using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertCuisine(Body body, Recipe r, int linesBefore = 1)
        {
            if (r.Cuisine.Length> 0) 
            {
                InsertParagraph(body, "Cuisine: " + r.Cuisine, "RecipeCuisine", linesBefore);
            }
        }
    }
}