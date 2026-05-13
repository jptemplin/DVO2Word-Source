using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;
using System.Globalization;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertName(Body body, Recipe r, int linesBefore = 1)
        {
            if (r.Name.Length > 0)
            {
                TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;

                InsertBlankLines(body, linesBefore);
                var p = new Paragraph();
                SetParagraphStyle(p, "RecipeName");

                Run run = new();
                AppendTextWithBreaks(run, r.Name);
                p.Append(run);

                if (r.RecipeTypes.Length > 0)
                {
                    string[] types = r.RecipeTypes.Split(',');

                    foreach (string type in types)
                    {
                        string titleCase = textInfo.ToTitleCase(type);
                        MarkEntryForIndex(p, titleCase, r.Name);
                    }
                }
                else
                {
                    MarkEntryForIndex(p, "Uncategorized", r.Name);
                }

                body.Append(p);
            }
        }

        private static void MarkEntryForIndex(Paragraph p, string recipeType, string recipeName)
        {
            Run run0 = new();
            FieldChar fieldChar1 = new() { FieldCharType = FieldCharValues.Begin };
            run0.Append(fieldChar1);

            Run run1 = new();
            FieldCode fieldCode1 = new()
            {
                Space = SpaceProcessingModeValues.Preserve,
                Text = " XE \"" + $"{recipeType.Trim()}:{recipeName.Trim()}" + "\" "
            };
            run1.Append(fieldCode1);

            Run run2 = new();
            FieldChar fieldChar2 = new() { FieldCharType = FieldCharValues.End };
            run2.Append(fieldChar2);

            p.Append(run0);
            p.Append(run1);
            p.Append(run2);
        }
    }
}