namespace DVO_To_DOCX_Converter.RecipeDVO;

//****************************************************************************
// These classes represent the tables in the DSV-style DVO database.
// They implement the IFromDsvRecord and IDvoDbTable interfaces.
//****************************************************************************


// Interface for classes that can be created from a list of strings representing
// the fields in a DSV record.
internal interface IFromDsvRecord
{
    void FromList(List<string> fields);
}

// Recipe table.
public class DsvDvoRecipe : IFromDsvRecord, IDvoDbTable
{
    public static string FileName => "temp_recipe.dsv";
    public string? ID { get; set; }
    public string? Instructions { get; set; }
    public string? Serves { get; set; }
    public string? Yield { get; set; }
    public int? Rank { get; set; }
    public string? Cooktime { get; set; }
    public string? CooktimeString { get; set; }
    public string? Preptime { get; set; }
    public string? PreptimeString { get; set; }
    public string? Notes { get; set; } // New field in Cook'n 16.


    public DsvDvoRecipe() { }
    public DsvDvoRecipe(List<string> item) => FromList(item);

    public void FromList(List<string> fields)
    {
        ID = fields[0];
        Instructions = fields[1];
        Serves = fields[2];
        Yield = fields[3];
        if (int.TryParse(fields[4], out int rank)) Rank = rank;
        Cooktime = fields[5];
        CooktimeString = fields[6];
        Preptime = fields[7];
        PreptimeString = fields[8];

        // Check if Notes field exists (field count is 10 or more).
        // This field was added in Cook'n 16 so it may be in earlier versions.
        if (fields.Count >= 10)
        {
            Notes = fields[9] != "[null]" ? fields[9] : "";
        }
    }
}

// Recipe description table. Includes the recipe name (title) here.
public class DsvDvoRecipeDesc : IFromDsvRecord, IDvoDbTable
{
    public static string FileName => "temp_recipe_desc.dsv";
    public string? ID { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? ParentID { get; set; }
    public string? DisplayOrder { get; set; }
    public string? Type { get; set; }
    public string? ThemeID { get; set; }

    public DsvDvoRecipeDesc() { }
    public DsvDvoRecipeDesc(List<string> item) => FromList(item);

    public void FromList(List<string> fields)
    {
        ID = fields[0];
        Title = fields[1];
        Description = fields[2];
        ParentID = fields[3];
        DisplayOrder = fields[4];
        Type = fields[5];
        ThemeID = fields[6];
    }
}

// Ingredient table.
public class DsvDvoIngredient : IFromDsvRecord, IDvoDbTable
{
    public static string FileName => "temp_ingredient.dsv";
    public string? ID { get; set; }
    public string? AmountQty { get; set; }
    public string? AmountQtyString { get; set; }
    public string? AmountUnit { get; set; }
    public string? PreQualifier { get; set; }
    public string? PostQualifier { get; set; }
    public string? IngredientFoodID { get; set; }
    public string? IngredientRecipeID { get; set; }
    public string? BrandID { get; set; }
    public string? DisplayOrder { get; set; }
    public string? ParentID { get; set; }

    public DsvDvoIngredient() { }
    public DsvDvoIngredient(List<string> item) => FromList(item);

    public void FromList(List<string> fields)
    {
        ID = fields[0];
        AmountQty = fields[1];
        AmountQtyString = fields[2];
        AmountUnit = fields[3];
        PreQualifier = fields[4];
        PostQualifier = fields[5];
        IngredientFoodID = fields[6];
        IngredientRecipeID = fields[7];
        BrandID = fields[8];
        DisplayOrder = fields[9];
        ParentID = fields[10];
    }
}

// Food table. This one is a bit odd because the name of foods are
// in their own table, and not an attribute of the ingredients.
// Things like "butter" or "flour" are foods.
public class DsvDvoFood : IFromDsvRecord, IDvoDbTable
{
    public static string FileName => "temp_food.dsv";
    public string? ID { get; set; }
    public string? Name { get; set; }
    public string? PluralName { get; set; }
    public string? Frequency { get; set; }
    public string? Interchangeable { get; set; }
    public string? DefaultBrand { get; set; }

    public DsvDvoFood() { }
    public DsvDvoFood(List<string> item) => FromList(item);

    public void FromList(List<string> fields)
    {
        ID = fields[0];
        Name = fields[1];
        PluralName = fields[2];
        Frequency = fields[3];
        Interchangeable = fields[4];
        DefaultBrand = fields[5];
    }
}

// Unit table. Things like "cup", "teaspoon", etc.
public class DsvDvoUnit : IFromDsvRecord, IDvoDbTable
{
    public static string FileName => "temp_unit.dsv";
    public string? ID { get; set; }
    public string? Measure { get; set; }
    public string? Frequency { get; set; }
    public string? ConversionQtyString { get; set; }
    public string? Name { get; set; }
    public string? PluralName { get; set; }
    public string? Abbreviation { get; set; }
    public string? UnitType { get; set; }
    public string? Adjust { get; set; }
    public string? ConversionUnit { get; set; }

    public DsvDvoUnit() { }
    public DsvDvoUnit(List<string> item) => FromList(item);

    public void FromList(List<string> fields)
    {
        ID = fields[0];
        Measure = fields[1];
        Frequency = fields[2];
        ConversionQtyString = fields[3];
        Name = fields[4];
        PluralName = fields[5];
        Abbreviation = fields[6];
        UnitType = fields[7];
        Adjust = fields[8];
        ConversionUnit = fields[9];
    }
}

// Brand table. Things like "Kraft", "Heinz", etc.
// Cook'n allows you to specify a preferred brand for an ingredient.
public class DsvDvoBrand : IFromDsvRecord, IDvoDbTable
{
    public static string FileName => "temp_brand.dsv";
    public string? ID { get; set; }
    public string? Name { get; set; }
    public string? FoodGroupID { get; set; }
    public string? Divide { get; set; }
    public string? PriceValue { get; set; }
    public string? PriceCurrency { get; set; }
    public string? PackageQtyString { get; set; }
    public string? PackageUnit { get; set; }
    public string? ServingQtyString { get; set; }
    public string? ServingUnit { get; set; }
    public string? ServingPerContainerString { get; set; }
    public string? UPC { get; set; }

    public DsvDvoBrand() { }
    public DsvDvoBrand(List<string> item) => FromList(item);

    public void FromList(List<string> fields)
    {
        ID = fields[0];
        Name = fields[1];
        FoodGroupID = fields[2];
        Divide = fields[3];
        PriceValue = fields[4];
        PriceCurrency = fields[5];
        PackageQtyString = fields[6];
        PackageUnit = fields[7];
        ServingQtyString = fields[8];
        ServingUnit = fields[9];
        ServingPerContainerString = fields[10];
        UPC = fields[11];
    }
}

// Media table. Cook'n allows you to attach one image to a recipe.
// But in the future, it may allow more.
public class DsvDvoMedia : IFromDsvRecord, IDvoDbTable
{
    public static string FileName => "temp_media.dsv";
    public string? ID { get; set; }
    public string? EntityID { get; set; }
    public string? EntityType { get; set; }
    public string? MediaType { get; set; }
    public string? MediaContentType { get; set; }

    public DsvDvoMedia() { }
    public DsvDvoMedia(List<string> item) => FromList(item);

    public void FromList(List<string> fields)
    {
        ID = fields[0];
        EntityID = fields[1];
        EntityType = fields[2];
        MediaType = fields[3];
        MediaContentType = fields[4];
    }
}

// Chapter table. Cook'n allows you to organize recipes into chapters.
// For other recipe programs, the chapter could be the category.
public class DsvDvoChapter : IFromDsvRecord, IDvoDbTable
{
    public static string FileName => "temp_chapter.dsv";
    public string? ID { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? ParentID { get; set; }
    public string? DisplayOrder { get; set; }
    public string? Type { get; set; }
    public string? ThemeID { get; set; }

    public DsvDvoChapter() { }
    public DsvDvoChapter(List<string> item) => FromList(item);

    public void FromList(List<string> fields)
    {
        ID = fields[0];
        Title = fields[1];
        Description = fields[2];
        ParentID = fields[3];
        DisplayOrder = fields[4];
        Type = fields[5];
        ThemeID = fields[6];
    }
}