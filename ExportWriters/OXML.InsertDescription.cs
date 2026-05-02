using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertDescription(Body body, Recipe r, int linesBefore = 1)
        {
            if (r.Description.Length > 0)
            {
                InsertParagraph(body, r.Description, "RecipeDescription", linesBefore);
            }
        }
    }
}