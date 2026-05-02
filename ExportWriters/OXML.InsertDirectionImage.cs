using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertDirectionImage(WordprocessingDocument document,
            ProcedureImage image, double inchesHeight, string styleName, int linesBefore = 1)
        {
            var body = document.MainDocumentPart.Document.Body;
            
            InsertBlankLines(body, linesBefore);

            // Fetch and convert the image data.
            var mainPart = document.MainDocumentPart;
            ImagePart imagePart = mainPart.AddImagePart(ImagePartType.Jpeg);
            byte[] buffer = Convert.FromBase64String(image.ImageBinary);
            using (Stream stream = new MemoryStream(buffer))
            {
                imagePart.FeedData(stream);
            }

            // Set the paragraph style
            var paragraph = new Paragraph();
            SetParagraphStyle(paragraph, styleName);

            // Scale the image
            ScaleImage(image.Height, image.Width, inchesHeight, out double docHeight, out double docWidth);

            // Create the image
            Drawing imageElement = GetImageElement(
                document.MainDocumentPart.GetIdOfPart(imagePart),
                image.Filename,
                "MyImage",
                docHeight,
                docWidth);

            var run = new Run();
            run.Append(imageElement);
            paragraph.Append(run);
            body.Append(paragraph);
        }
    }
}
