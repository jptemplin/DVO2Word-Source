namespace DVO_To_DOCX_Converter.RecipeDVO;

// Interface for classes that represent tables in the DVO database.
// The FileName member encapsulates the name of the file inside the DVO archive
// that contains the table's data.
public interface IDvoDbTable
{
    // Name of the file in the DVO zip archive that contains this table's data,
    // e.g., "temp_recipe.dsv" or "recipes.json".
    static abstract string FileName { get; }
}

// Interface that both DsvDvoFileParser and JsonDvoFileParser implement.
// It defines the contract for parsing a DVO file and extracting recipes from it.
public interface IDvoFileParser
{
    // Full path to the DVO file being parsed.
    string FilePath { get; }

    // "DSV (legacy)" or "JSON (new)"
    string FormatName { get; }

    // parse + map -> domain recipes
    Task<List<DvoRecipe>> ExtractRecipesAsync();
}