using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertIngredients(WordprocessingDocument document, Body body, Recipe r, int linesBefore = 1)
        {
            if (r.RecipeIngredients != null && r.RecipeIngredients.Count > 0)
            {
                InsertBlankLines(body, linesBefore);

                foreach (var ingredient in r.RecipeIngredients)
                {
                    string ingredientStr = "";
                    ingredientStr += ingredient.Quantity.Length > 0 ?
                        ingredient.Quantity + " " : "";
                    ingredientStr += ingredient.Unit.Length > 0 ?
                        ingredient.Unit + " " : "";
                    ingredientStr += ingredient.Ingredient;

                    ProcessTextWithEmbeddeds(document, body, ingredientStr, "RecipeIngredient");
                }
            }
        }
    }
}
