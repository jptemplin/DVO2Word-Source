using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertNutrition(Body body, Recipe r, int linesBefore = 1)
        {
            if (r.Nutrition.Length > 0)
            {
                InsertParagraph(body, "Nutrition", "RecipeNutritionTitle", linesBefore);
                InsertParagraph(body, r.Nutrition, "RecipeNutrition");
            }
        }
    }
}