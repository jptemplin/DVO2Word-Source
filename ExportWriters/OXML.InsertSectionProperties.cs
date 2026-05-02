using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static void InsertSectionProperties(Body body)
        {
            SectionProperties sectionProperties1 = new() { RsidRPr = "00FF70E9", RsidR = "009671DC", RsidSect = "002C48BB" };
            FooterReference footerReference1 = new() { Type = HeaderFooterValues.Default, Id = "rId7" };
            PageSize pageSize1 = new() { Width = (UInt32Value)12240U, Height = (UInt32Value)15840U, Code = (UInt16Value)1U };
            PageMargin pageMargin1 = new() { Top = 1008, Right = (UInt32Value)1440U, Bottom = 720, Left = (UInt32Value)1440U, Header = (UInt32Value)0U, Footer = (UInt32Value)720U, Gutter = (UInt32Value)0U };
            Columns columns1 = new() { Space = "708" };
            DocGrid docGrid1 = new() { LinePitch = 360 };

            sectionProperties1.Append(footerReference1);
            sectionProperties1.Append(pageSize1);
            sectionProperties1.Append(pageMargin1);
            sectionProperties1.Append(columns1);
            sectionProperties1.Append(docGrid1);

            body.Append(sectionProperties1);
        }
    }
}