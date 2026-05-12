using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertTimes(Body body, Recipe r, int linesBefore = 1)
        {
            if ((r.PreparationTime > 0) || (r.CookingTime > 0)) 
            {
                InsertBlankLines(body, linesBefore);

                if (r.PreparationTime > 0)
                    InsertParagraph(body, "Preparation Time: " + FormatTime(r.PreparationTime), "RecipePrepTime");

                if (r.CookingTime > 0)
                    InsertParagraph(body, "Cooking Time: " + FormatTime(r.CookingTime), "RecipeCookTime");
            }
        }
    }
}
