using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertParagraph(Body body, string text, 
            string styleName = "Normal", int linesBefore = 0)
        {
            InsertBlankLines(body, linesBefore);
            var p = new Paragraph();
            SetParagraphStyle(p, styleName);
            Run r = new();
            ParseTextForOpenXML(r, text);
            p.Append(r);
            body.Append(p);
        }

        private static void SetParagraphStyle(Paragraph para, string styleName = "Normal")
        {
            ParagraphProperties pp = new()
            {
                ParagraphStyleId = new ParagraphStyleId() { Val = styleName }
            };
            para.Append(pp);
        }

        private static void InsertBlankLines(Body body, int numLines = 1)
        {
            for (int i = 0; i < numLines; i++) body.Append(new Paragraph());
        }

        private static void InsertPageBreak(Body body)
        {
            body.Append(new Paragraph(new Run(new Break() { Type = BreakValues.Page })));
        }

        // This functions replaces all the newline characters embedded in the text with
        // equivalent OpenXML run breaks.
        // Web reference: https://stackoverflow.com/questions/2871887/inserting-newlines-in-word-using-openxml
        private static void ParseTextForOpenXML(Run run, string textualData)
        {
            string[] newLineArray = [ Environment.NewLine, "\n", "\r\n", "\n\r", 
                "&#xD;&#xA;", "&#xA;&#xD;", "&#013;&#010;", "&#010;&#013;"];
            string[] textArray = textualData.Split(newLineArray, StringSplitOptions.None);

            bool first = true;

            foreach (string line in textArray)
            {
                if (!first)
                {
                    run.Append(new Break());
                }

                first = false;

                Text txt = new() { Space = SpaceProcessingModeValues.Preserve }; ;
                txt.Text = line;
                run.Append(txt);
            }
        }

        private static void InsertHyperlink(WordprocessingDocument document, Body body,
            string legend, string link, string styleName)
        {
            if (document.MainDocumentPart == null)
                throw new InvalidDataException("Document is null.");

            string urlLabel = link;
            System.Uri uri = new(link);

            // When adding a hyperlink to a document, you must do the following:
            // 1. Create a Relationship ID for the hyperlink.
            // 2. Create a new Hyperlink element in the document.

            // Add the URL to the document's RelationshipsPart.
            // This will give us the relationship ID to use in the hyperlink.
            MainDocumentPart mainPart = document.MainDocumentPart;
            HyperlinkRelationship rel = mainPart.AddHyperlinkRelationship(uri, true);
            string relationshipId = rel.Id;

            // Create the hyperlink, setting its relationship ID.
            Hyperlink hyperlink = new() { Id = relationshipId };

            // Create a new Run for the hyperlink text
            Run run = new(
                new RunProperties(
                    new RunStyle() { Val = "Hyperlink" }),
                    new Text(urlLabel)
            );
            // Add the Run to the hyperlink
            hyperlink.Append(run);

            // Create a new paragraph and set the style of the paragraph for the legend.
            Paragraph paragraph = new();
            SetParagraphStyle(paragraph, styleName);

            // Append the legend text and the hyperlink to the paragraph.
            // The legend text is a TextRun with a Space attribute set to Preserve so that
            // the trailing space isn't lost.
            Run textRun = new(new Text(legend) { Space = SpaceProcessingModeValues.Preserve });
            paragraph.Append(textRun);
            paragraph.Append(hyperlink);

            // Finally, add the paragraph to the body.
            body.Append(paragraph);
        }
    }
}
