using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertTimes(Body body, Recipe r, int linesBefore = 1)
        {
            if ((r.PreparationTime > 0)
                || (r.ReadyInTime > 0)
                || (r.AltTime != null && r.AltTime.Count > 0))
            {
                InsertBlankLines(body, linesBefore);

                if (r.PreparationTime > 0)
                    InsertParagraph(body, "Preparation Time: " + FormatTime(r.PreparationTime), "RecipePrepTime");

                if (r.ReadyInTime > 0)
                    InsertParagraph(body, "Start to Finish Time: " + FormatTime(r.ReadyInTime), "RecipeTotalTime");

                if (r.AltTime != null && r.AltTime.Count > 0)
                {
                    foreach (RecipeAltTime altTime in r.AltTime)
                    {
                        InsertParagraph(body, altTime.Label + ": " + FormatTime(altTime.Elapsed), "RecipeAltTime");
                    }
                }
            }
        }
    }
}
