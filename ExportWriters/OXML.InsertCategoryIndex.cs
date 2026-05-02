using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertCategoryIndex(Body body)
        {
            Paragraph p = new();
            CreateIndexField(p);
            body.Append(p);
        }

        private static void CreateIndexField(Paragraph p)
        {
            Run run0 = new();
            FieldChar fieldChar1 = new() { FieldCharType = FieldCharValues.Begin, Dirty = true };
            run0.Append(fieldChar1);

            Run run1 = new();
            FieldCode fieldCode1 = new()
            {
                Space = SpaceProcessingModeValues.Preserve,
                Text = " INDEX \\e \"\t\" \\c \"2\" \\h \"—A—\" \\z \"1033\" "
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