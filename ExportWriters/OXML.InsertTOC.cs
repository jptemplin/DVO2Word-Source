using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ExportWriters
{
    public partial class FileWriters
    {
        // Web reference: https://stackoverflow.com/questions/9762684/how-to-generate-table-of-contents-using-openxml-sdk-2-0/
        // Made this change to set the TOC "dirty" so user is prompted to update fields when doc is opened:
        //     <w:fldChar w:fldCharType=""begin"" w:dirty=""true"" />

        private static void InsertTOC(WordprocessingDocument document, int linesBefore = 1)
        {
            Body body = document.MainDocumentPart.Document.Body;

            InsertBlankLines(body, linesBefore);

            var sdtBlock = new SdtBlock
            {
                InnerXml = GetTOC()
            };
            body.Append(sdtBlock);
        }

        private static string GetTOC()
        {
            return $@"
 <w:sdtPr>
    <w:id w:val=""-493258456"" />
    <w:docPartObj>
       <w:docPartGallery w:val=""Table of Contents"" />
       <w:docPartUnique />
    </w:docPartObj>
 </w:sdtPr>
 <w:sdtEndPr>
    <w:rPr>
       <w:rFonts w:asciiTheme=""minorHAnsi"" w:eastAsiaTheme=""minorHAnsi"" w:hAnsiTheme=""minorHAnsi"" w:cstheme=""minorBidi"" />
       <w:b />
       <w:bCs />
       <w:noProof />
       <w:color w:val=""auto"" />
       <w:sz w:val=""22"" />
       <w:szCs w:val=""22"" />
    </w:rPr>
 </w:sdtEndPr>
 <w:sdtContent>
    <w:p w:rsidR=""00095C65"" w:rsidRDefault=""00095C65"">
       <w:r>
          <w:rPr>
             <w:b />
             <w:bCs />
             <w:noProof />
          </w:rPr>
          <w:fldChar w:fldCharType=""begin"" w:dirty=""true"" />
       </w:r>
       <w:r>
          <w:rPr>
             <w:b />
             <w:bCs />
             <w:noProof />
          </w:rPr>
          <w:instrText xml:space=""preserve""> TOC \o ""1-3"" \h \z \u </w:instrText>
       </w:r>
       <w:r>
          <w:rPr>
             <w:b />
             <w:bCs />
             <w:noProof />
          </w:rPr>
          <w:fldChar w:fldCharType=""separate"" />
       </w:r>
       <w:r>
          <w:rPr>
             <w:noProof />
          </w:rPr>
          <w:t>Click inside this text and press F9 to update the table of contents.</w:t>
       </w:r>
       <w:r>
          <w:rPr>
             <w:b />
             <w:bCs />
             <w:noProof />
          </w:rPr>
          <w:fldChar w:fldCharType=""end"" />
       </w:r>
    </w:p>
 </w:sdtContent>";
        }
    }
}