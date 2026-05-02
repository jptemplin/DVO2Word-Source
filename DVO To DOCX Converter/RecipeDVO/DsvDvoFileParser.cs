using System.IO;
using System.IO.Compression;
using System.Text;

namespace DVO_To_DOCX_Converter.RecipeDVO;

// This class is responsible for parsing DSV DVO files (created by Cook'n 9.0 through 16.1.4).

public sealed partial class DsvDvoFileParser(string path) : IDvoFileParser
{
    public string FilePath { get; } = path;
    public string FormatName => "DSV (legacy)";

    // Returns true if the provided file can be opened as a zip archive and contains all of the required
    // internal files for a DSV DVO file.
    public static bool IsValid(string dvoFilePath)
    {
        bool hasRequiredFiles = true;

        try // Try to open the file as a zip archive.
        {
            using ZipArchive archive = ZipFile.OpenRead(dvoFilePath);
            hasRequiredFiles &= ExistsInFile<DsvDvoRecipe>(archive);
            hasRequiredFiles &= ExistsInFile<DsvDvoRecipeDesc>(archive);
            hasRequiredFiles &= ExistsInFile<DsvDvoIngredient>(archive);
            hasRequiredFiles &= ExistsInFile<DsvDvoFood>(archive);
            hasRequiredFiles &= ExistsInFile<DsvDvoUnit>(archive);
            hasRequiredFiles &= ExistsInFile<DsvDvoBrand>(archive);
            hasRequiredFiles &= ExistsInFile<DsvDvoMedia>(archive);
            hasRequiredFiles &= ExistsInFile<DsvDvoChapter>(archive);
        }
        catch (InvalidDataException)
        {
            hasRequiredFiles = false;
        }

        return hasRequiredFiles;
    }

    private static bool ExistsInFile<T>(ZipArchive archive) where T : IDvoDbTable, new()
    {
        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            if (entry.FullName.Equals(T.FileName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    // These are the special character sequences used to delimit records and fields in the DVO files.
    private static readonly string RecordDelim = "!@#%^&*()";
    private static readonly string FieldDelim = "||||";

    private static async Task<List<T>> LoadRawDataAsync<T>(string dvoFilePath) where T : IFromDsvRecord, IDvoDbTable, new()
    {
        // Register the code pages encoding provider
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding(1252);

        string fileName = typeof(T).GetProperty(nameof(IDvoDbTable.FileName))?.GetValue(null)?.ToString()
            ?? throw new InvalidOperationException($"The FileName property is not defined on {typeof(T).Name}.");

        var result = new List<T>();

        if (!File.Exists(dvoFilePath))
            throw new FileNotFoundException($"The dvo file '{dvoFilePath}' was not found.");

        using (ZipArchive archive = ZipFile.OpenRead(dvoFilePath))
        {
            var entry = archive.GetEntry(fileName) ??
                throw new FileNotFoundException($"The file '{fileName}' was not found in the zip archive.");

            using var stream = entry.Open();
            using var reader = new StreamReader(stream, encoding);
            string fileContent = await reader.ReadToEndAsync(); // Use ReadToEndAsync for asynchronous reading

            var records = ParseRecords(fileContent);
            foreach (var record in records)
            {
                var instance = new T();
                instance.FromList(record);
                result.Add(instance);
            }
        }

        return result;
    }

    public static List<List<string>> ParseRecords(string fileContent)
    {
        // Remove any XML invalid characters. This will help later for MZ2 files.
        int changes = 0;
        XmlCharFilter(ref fileContent, ref changes);

        // Fix the vertical bars broken after Cook'n 13.
        FixVerticalBars(ref fileContent, ref changes);

        // Split the content by record delimiter
        string[] records = fileContent.Split([RecordDelim], StringSplitOptions.None);

        // Initialize the result list
        List<List<string>> result = [];

        // Skip the first record (it has field names) and process the rest
        foreach (var record in records.Skip(1))
        {
            // Skip empty records
            if (string.IsNullOrWhiteSpace(record))
                continue;

            // Split each record by field delimiter
            List<string> fields = [.. record.Split([FieldDelim], StringSplitOptions.None)];

            // Add the list of fields to the result
            result.Add(fields);
        }

        return result;
    }

    private static void XmlCharFilter(ref string p, ref int changes)
    {
        if (String.IsNullOrEmpty(p)) return;

        var stringBuilder = new StringBuilder(p.Length);
        foreach (char c in p)
        {
            // These are the valid XML characters. 
            // Reference: https://tinyurl.com/2p8naz77
            if ((c >= 0x0020 && c <= 0xD7FF) || c == 0x0009 || c == 0x000A || c == 0x000D)
            {
                stringBuilder.Append(c);
            }
            else
            {
                changes++;
                stringBuilder.Append(' ');
            }
        }
        p = stringBuilder.ToString();
    }

    private static void FixVerticalBars(ref string p, ref int changes)
    {
        // Cook'n after version 13 seems to have a bug where it replaces vertical bars
        // with an incorrect character (0x2021). This method replaces the incorrect character.

        if (String.IsNullOrEmpty(p)) return;

        var stringBuilder = new StringBuilder(p.Length);
        foreach (char c in p)
        {
            if (c == 0x2021) // This is the incorrect character
            {
                changes++;
                stringBuilder.Append('|'); // Replace it with the vertical bar character
            }
            else
            {
                stringBuilder.Append(c);
            }
        }
        p = stringBuilder.ToString();
    }
}
