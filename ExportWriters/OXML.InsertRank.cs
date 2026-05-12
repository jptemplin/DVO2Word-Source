using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertRank(Body body, Recipe r, int linesBefore = 1)
        {
            if (r.RecipeReviews != null && r.RecipeReviews.Count > 0)
            {
                foreach (var review in r.RecipeReviews)
                {
                    // If Rating is negative, revStr is "Rank: N/A"
                    string revStr = "Rank: " + (review.Rating >= 0
                        ? review.Rating + (review.Rating == 1 ? " star" : " stars")
                        : "N/A");

                    InsertParagraph(body, revStr, "RecipeRank", 1);
                }
            }
        }
    }
}