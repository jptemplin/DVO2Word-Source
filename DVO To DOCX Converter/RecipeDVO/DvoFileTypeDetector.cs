using System.IO;
using System.IO.Compression;

namespace DVO_To_DOCX_Converter.RecipeDVO;

public enum DvoFileType
{
    // File does not have .dvo extension or does not have zip file magic number.
        NotDvo,
    // DVO file created by Cook'n before 9.0
        BinaryDvo,   
    // DVO file created by Cook'n 9.0 through 16.1.4
        DsvDvo,      
    // DVO file created by Cook'n 16.2 and later
        JsonDvo,     
    // File has .dvo extension and zip file magic number, but can't be opened as a zip file.
        CorruptDvo,  
    // File has .dvo extension and can be opened as a zip file, but is missing one or more required internal files.
        MissingInternalFiles 
}

public class DvoFileTypeDetector
{
    public static DvoFileType DetectFormat(string dvoFilePath)
    {
        // File extension test.
        if (!dvoFilePath.EndsWith(".dvo", StringComparison.OrdinalIgnoreCase))
            return DvoFileType.NotDvo;

        // Is this a zip file? Look for the magic number for zip files (PK\x03\x04).
        byte[] buffer = new byte[4];
        using (FileStream fs = new(dvoFilePath, FileMode.Open, FileAccess.Read))
        {
            if (fs.Length < 4)
                return DvoFileType.NotDvo;
            fs.ReadExactly(buffer, 0, 4);
            if (buffer[0] != 'P' || buffer[1] != 'K' || buffer[2] != 0x03 || buffer[3] != 0x04)
                return DvoFileType.BinaryDvo;
        }

        // Can we open the zip file? If not, it's either corrupt or not a DVO file.
        try
        {
            using ZipArchive archive = ZipFile.OpenRead(dvoFilePath);
        }
        catch (InvalidDataException)
        {
            return DvoFileType.CorruptDvo;
        }

        // Look for the presence of specific files to determine the type of DVO file.
        // Call IsValid() on each DVO file type to check for the presence of required files.

        if (DsvDvoFileParser.IsValid(dvoFilePath))
            return DvoFileType.DsvDvo;

        if (JsonDvoFileParser.IsValid(dvoFilePath))
            return DvoFileType.JsonDvo;

        return DvoFileType.MissingInternalFiles;
    }
}