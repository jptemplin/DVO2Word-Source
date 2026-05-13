using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;
using System.Reflection.Metadata;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertNotes(WordprocessingDocument document, Body body, Recipe r, int linesBefore = 1)
        {
            if (r.Notes.Length > 0)
            {
                InsertParagraph(body, "Notes", "RecipeNotesTitle", linesBefore);

                if (r.Notes.Contains("<a ", StringComparison.OrdinalIgnoreCase))
                {
                    // High-cost: Regex and Relationship building
                    ProcessTextWithEmbeddedLinks(document, body, r.Notes, "RecipeNotes");
                }
                else
                {
                    // Low-cost: Just a standard paragraph
                    InsertParagraph(body, r.Notes, "RecipeNotes");
                }
            }
        }
    }
}