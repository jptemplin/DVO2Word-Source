using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DVO_To_DOCX_Converter.RecipeDVO;

internal partial class JsonDvoFileParser(string path) : IDvoFileParser
{
    public string FilePath { get; } = path;
    public string FormatName => "JSON (New)";

    public static JsonSerializerOptions JsonOptions { get; } = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };

    // Returns true if the provided file can be opened as a zip archive and contains all of the required
    // internal files for a JSON DVO file.
    public static bool IsValid(string dvoFilePath)
    {
        bool hasRequiredFiles = true;

        try // Try to open the file as a zip archive.
        {
            using ZipArchive archive = ZipFile.OpenRead(dvoFilePath);
            hasRequiredFiles &= ExistsInFile<JsonDvoRecipe>(archive);
            hasRequiredFiles &= ExistsInFile<JsonDvoFood>(archive);
            hasRequiredFiles &= ExistsInFile<JsonDvoUnit>(archive);
            hasRequiredFiles &= ExistsInFile<JsonDvoBrand>(archive);
            hasRequiredFiles &= ExistsInFile<JsonDvoMedia>(archive);
            hasRequiredFiles &= ExistsInFile<JsonDvoChapter>(archive);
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

    private static async Task<List<T>> LoadRawDataAsync<T>(string dvoFilePath) where T : IDvoDbTable, new()
    {
        // Register the code pages encoding provider
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding(1252);

        if (!File.Exists(dvoFilePath))
            throw new FileNotFoundException($"The dvo file '{dvoFilePath}' was not found.");

        using ZipArchive archive = ZipFile.OpenRead(dvoFilePath);
        var entry = archive.GetEntry(T.FileName)
            ?? throw new FileNotFoundException($"The file '{T.FileName}' was not found in the zip archive.");

        using var stream = entry.Open();
        using var reader = new StreamReader(stream, encoding);
        string json = await reader.ReadToEndAsync();

        // For help debugging deserialization issues, you can uncomment one of the
        // normalization methods below to convert bad numeric values to null before
        // deserialization. DVO seems to have fixed this issue that plagued the old DSV files.
        //json = NormalizeNullableNumericValues(json);
        //json = NormalizeWithDebugging(json);

        var result = new List<T>();
        try
        {
            result = JsonSerializer.Deserialize<List<T>>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException(
                $"JSON in '{T.FileName}' is invalid and can't be deserialzed.",
                ex);
        }

        return result ?? [];
    }

    private static string NormalizeNullableNumericValues(string json)
    {
        // Define the numeric fields that shouldn't be strings
        const string fields = "DISPLAY_ORDINAL|DISPLAY_ORDER|RANK|SERVES|ID|TYPE|COOKTIME|THEME_ID|PARENT|PREPTIME|" +
                              "AMOUNT_UNIT|INGREDIENT_FOOD_ID|FREQUENCY|DEFAULT_BRAND|CONVERSION_UNIT|MEASURE|UNIT_TYPE|" +
                              "FOOD_GROUP_ID|PACKAGE_UNIT|SERVING_UNIT|ENTITY_ID|ENTITY_TYPE|INTERCHANGEABLE|ADJUST|DIVIDE|" +
                              "BRAND_ID|INGREDIENT_RECIPE_ID";

        // This pattern captures the field name in Group 1 and matches either "" or "[null]"
        // Breakdown:
        // (\"(?:fields)\") -> Group 1: The field name including quotes
        // \s*:\s* -> The colon with optional whitespace
        // (?:""|"\[null\]") -> Non-capturing group for the bad values
        string pattern = $"(\"(?:{fields})\")\\s*:\\s*(?:\"\"|\"\\[null\\]\")";

        // Use $1 to keep the captured field name and just append :null
        return Regex.Replace(json, pattern, "$1:null", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    }

    private static string NormalizeWithDebugging(string json)
    {
        const string fields = "DISPLAY_ORDINAL|DISPLAY_ORDER|RANK|SERVES|ID|TYPE|COOKTIME|THEME_ID|PARENT|PREPTIME|" +
                              "AMOUNT_UNIT|INGREDIENT_FOOD_ID|FREQUENCY|DEFAULT_BRAND|CONVERSION_UNIT|MEASURE|UNIT_TYPE|" +
                              "FOOD_GROUP_ID|PACKAGE_UNIT|SERVING_UNIT|ENTITY_ID|ENTITY_TYPE|INTERCHANGEABLE|ADJUST|DIVIDE|" +
                              "BRAND_ID|INGREDIENT_RECIPE_ID";

        // Note the brackets around (?:{fields}) to create Capture Group 1
        // and brackets around (?:""|"\[null\]") to create Capture Group 2
        string pattern = $"(\"(?:{fields})\")\\s*:\\s*(\"\"|\"\\[null\\]\")";

        return Regex.Replace(json, pattern, m =>
        {
            // --- DEBUG CHECKPOINT ---
            string fieldName = m.Groups[1].Value;
            string oldValue = m.Groups[2].Value;

            // This will print to the Output window in Visual Studio
            Debug.WriteLine($"[JSON CLEANUP] Found Field: {fieldName} with bad value: {oldValue}");

            // Set a breakpoint on the line below to inspect 'fieldName' and 'oldValue' live
            return $"{fieldName}:null";

        }, RegexOptions.IgnoreCase | RegexOptions.Compiled);
    }
}
