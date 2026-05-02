using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertRatings(Body body, Recipe r, int linesBefore = 1)
        {
            if (r.RecipeReviews != null && r.RecipeReviews.Count > 0)
            {
                InsertParagraph(body, "Recipe Ratings", "RecipeRatingsTitle", linesBefore);

                foreach (var review in r.RecipeReviews)
                {
                    string revStr = "";
                    revStr += (review.Rating >= 0 ? review.Rating + " stars - " : "");
                    revStr += (review.Reviewer.Length > 0 ? review.Reviewer : "");

                    InsertParagraph(body, revStr, "RecipeRating");
                }
            }
        }
    }
}