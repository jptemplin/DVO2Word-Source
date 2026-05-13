using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using A = DocumentFormat.OpenXml.Drawing;
using DW = DocumentFormat.OpenXml.Drawing.Wordprocessing;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static uint imageCounter = 1;

        // Scale an image of height x width (in pixels) to inchesHeight.
        // docHeight and docWidth are the scaled dimensions (in inches) 
        // to use in the document.
        private static void ScaleImage(int height, int width, double inchesHeight, 
            out double docHeight, out double docWidth)
        {
            double aspectRatio = (double)width / (double)height;
            docHeight = inchesHeight;
            docWidth = docHeight * aspectRatio;
        }

        // Web reference for this code: https://coders-corner.net/2015/04/11/open-xml-add-a-picture/
        // Changed the input height and width to inches from the original pixels because inches
        // are easier to work with in Word documents.
        private static Drawing GetImageElement(
            string imagePartId,
            string fileName,    
            string pictureName, 
            double height, // in inches
            double width)  // in inches
        {
            uint imageID = imageCounter++;

            double englishMetricUnitsPerInch = 914400;

            //calculate size in emu
            double emuWidth = width * englishMetricUnitsPerInch;
            double emuHeight = height * englishMetricUnitsPerInch;

            var element = new Drawing(
                new DW.Inline(
                    new DW.Extent { Cx = (Int64Value)(long)emuWidth, Cy = (Int64Value)(long)emuHeight },
                    new DW.EffectExtent { LeftEdge = 0L, TopEdge = 0L, RightEdge = 0L, BottomEdge = 0L },
                    new DW.DocProperties { Id = (UInt32Value)imageID, Name = pictureName },
                    new DW.NonVisualGraphicFrameDrawingProperties(
                    new A.GraphicFrameLocks { NoChangeAspect = true }),
                    new A.Graphic(
                        new A.GraphicData(
                            new A.Pictures.Picture(
                                new A.Pictures.NonVisualPictureProperties(
                                    new A.Pictures.NonVisualDrawingProperties { Id = (UInt32Value)0U, Name = fileName },
                                    new A.Pictures.NonVisualPictureDrawingProperties()),
                                new A.Pictures.BlipFill(
                                    new A.Blip(
                                        new A.BlipExtensionList(
                                            new A.BlipExtension { Uri = "{28A0092B-C50C-407E-A947-70E740481C1C}" }))
                                    {
                                        Embed = imagePartId,
                                        CompressionState = A.BlipCompressionValues.Print
                                    },
                                            new A.Stretch(new A.FillRectangle())),
                                new A.Pictures.ShapeProperties(
                                    new A.Transform2D(
                                        new A.Offset { X = 0L, Y = 0L },
                                        new A.Extents { Cx = (Int64Value)(long)emuWidth, Cy = (Int64Value)(long)emuHeight }),
                                    new A.PresetGeometry(
                                        new A.AdjustValueList())
                                    { Preset = A.ShapeTypeValues.Rectangle })))
                        {
                            Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture"
                        }))
                {
                    DistanceFromTop = (UInt32Value)0U,
                    DistanceFromBottom = (UInt32Value)0U,
                    DistanceFromLeft = (UInt32Value)0U,
                    DistanceFromRight = (UInt32Value)0U,
                    EditId = "50D07946"
                });
            return element;
        }
    }
}
