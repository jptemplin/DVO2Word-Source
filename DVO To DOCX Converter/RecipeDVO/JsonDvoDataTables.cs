using System.Text.Json.Serialization;

namespace DVO_To_DOCX_Converter.RecipeDVO;

//****************************************************************************
// These classes represent the tables in the JSON-based DVO database.
// They implement the IDvoDbTable interfaces.
//****************************************************************************


// Recipe table.
public class JsonDvoRecipe : IDvoDbTable
{
    public static string FileName => "recipes.json";

    [JsonPropertyName("ingredients")]
    public List<Ingredient>? Ingredients { get; set; }

    [JsonPropertyName("PREPTIME_STRING")]
    public string? PreptimeString { get; set; }

    [JsonPropertyName("NOTES")]
    public string? Notes { get; set; }

    [JsonPropertyName("SERVES")]
    public long? Serves { get; set; }

    [JsonPropertyName("COOKTIME_STRING")]
    public string? CooktimeString { get; set; }

    [JsonPropertyName("YIELD")]
    public string? Yield { get; set; }

    [JsonPropertyName("ID")]
    public long? Id { get; set; }

    [JsonPropertyName("INSTRUCTIONS")]
    public string? Instructions { get; set; }

    [JsonPropertyName("DESCRIPTION")]
    public string? Description { get; set; }

    [JsonPropertyName("TITLE")]
    public string? Title { get; set; }

    [JsonPropertyName("COOKTIME")]
    public long? Cooktime { get; set; }

    [JsonPropertyName("PARENT")]
    public long? Parent { get; set; }

    [JsonPropertyName("PREPTIME")]
    public long? Preptime { get; set; }

    [JsonPropertyName("RANK")]
    public int? Rank { get; set; } = 0;

    public JsonDvoRecipe() { }
}

// Ingredients are inside the recipe table.
// They are not in their own table like in the DSV DVO files.
// So we need a class to capture their attrtibutes,
// but they do not need to implement the IDvoDbTable interface.
public class Ingredient
{
    [JsonPropertyName("AMOUNT_QTY_STRING")]
    public string? AmountQtyString { get; set; }

    [JsonPropertyName("DISPLAY_ORDER")]
    public long? DisplayOrder { get; set; }

    [JsonPropertyName("PRE_QUALIFIER")]
    public string? PreQualifier { get; set; }

    [JsonPropertyName("AMOUNT_QTY")]
    public string? AmountQty { get; set; }

    [JsonPropertyName("AMOUNT_UNIT")]
    public long? AmountUnit { get; set; }

    [JsonPropertyName("INGREDIENT_FOOD_ID")]
    public long? IngredientFoodId { get; set; }

    [JsonPropertyName("BRAND_ID")]
    public long? BrandId { get; set; }

    [JsonPropertyName("POST_QUALIFIER")]
    public string? PostQualifier { get; set; }

    [JsonPropertyName("INGREDIENT_RECIPE_ID")]
    public long? IngredientRecipeId { get; set; }

    public Ingredient() { }
}

// Food table. This one is a bit odd because the name of foods are
// in their own table, and not an attribute of the ingredients.
// Things like "butter" or "flour" are foods.
public class JsonDvoFood : IDvoDbTable
{
    public static string FileName => "foods.json";

    [JsonPropertyName("ID")]
    public long? Id { get; set; }

    [JsonPropertyName("PLURAL_NAME")]
    public string? PluralName { get; set; }

    [JsonPropertyName("NAME")]
    public string? Name { get; set; }

    public JsonDvoFood() { }
}

// Unit table. Things like "cup", "teaspoon", etc.
public class JsonDvoUnit : IDvoDbTable
{
    public static string FileName => "units.json";

    [JsonPropertyName("ID")]
    public long? Id { get; set; }

    [JsonPropertyName("PLURAL_NAME")]
    public string? PluralName { get; set; }

    [JsonPropertyName("NAME")]
    public string? Name { get; set; }

    [JsonPropertyName("ABBREVIATION")]
    public string? Abbreviation { get; set; }

    public JsonDvoUnit() { }
}

// Brand table. Things like "Kraft", "Heinz", etc.
// Cook'n allows you to specify a preferred brand for an ingredient.
public class JsonDvoBrand : IDvoDbTable
{
    public static string FileName => "brands.json";

    [JsonPropertyName("ID")]
    public long? Id { get; set; }

    [JsonPropertyName("NAME")]
    public string? Name { get; set; }

    public JsonDvoBrand() { }
}

// Media table. Cook'n allows you to attach one image to a recipe.
// But in the future, it may allow more.
public class JsonDvoMedia : IDvoDbTable
{
    public static string FileName => "media.json";

    [JsonPropertyName("ENTITY_ID")]
    public long? EntityId { get; set; }

    [JsonPropertyName("ID")]
    public long? Id { get; set; }

    [JsonPropertyName("ENTITY_TYPE")]
    public long? EntityType { get; set; }

    [JsonPropertyName("MEDIA_CONTENT_TYPE")]
    public string? MediaContentType { get; set; }

    [JsonPropertyName("MEDIA_TYPE")]
    public string? MediaType { get; set; }

    [JsonPropertyName("UUID")]
    public Guid? Uuid { get; set; }

    public JsonDvoMedia() { }
}

// Chapter table. Cook'n allows you to organize recipes into chapters.
// For other recipe programs, the chapter could be the category.
public class JsonDvoChapter : IDvoDbTable
{
    public static string FileName => "chapters.json";

    [JsonPropertyName("ID")]
    public long? Id { get; set; }

    [JsonPropertyName("TITLE")]
    public string? Title { get; set; }

    [JsonPropertyName("TYPE")]
    public long? Type { get; set; }

    public JsonDvoChapter() { }
}