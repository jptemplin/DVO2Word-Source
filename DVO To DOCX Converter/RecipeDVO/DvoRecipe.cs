using System.Text;
using System.IO;

namespace DVO_To_DOCX_Converter.RecipeDVO;

//****************************************************************************
// These classes represent a recipe extracted from a DVO file.
//****************************************************************************

// A DVO recipe consists of recipe head information, a list of ingredients, and a list of media.
// Each class knows how to dump its contents to a TextWriter for debugging purposes.

public class DvoRecipe
{
    public string? ID { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Chapter { get; set; }
    public string? Serves { get; set; }
    public string? Yield { get; set; }
    public string? Cooktime { get; set; }
    public string? CooktimeString { get; set; }
    public string? Preptime { get; set; }
    public string? PreptimeString { get; set; }
    public int? Rank { get; set; }
    public string? Notes { get; set; }
    public List<DvoInstruction> Instructions { get; set; } = [];
    public List<DvoIngredient> Ingredients { get; set; } = [];
    public List<DvoMedia> Media { get; set; } = [];

    public void Dump(TextWriter writer)
    {
        writer.WriteLine($"ID: {ID}");
        writer.WriteLine($"Title: {Title}");
        writer.WriteLine($"Chapter: {Chapter}");
        writer.WriteLine($"Description: {Description}");
        writer.WriteLine($"Serves: {Serves}");
        writer.WriteLine($"Yield: {Yield}");
        writer.WriteLine($"PreptimeString: {PreptimeString}");
        writer.WriteLine($"CooktimeString: {CooktimeString}");
        writer.WriteLine($"Notes: {Notes}");
        foreach (var media in Media)
        {
            media.Dump(writer);
        }
        foreach (var ingredient in Ingredients)
        {
            ingredient.Dump(writer);
        }
        foreach (var instruction in Instructions)
        {
            instruction.Dump(writer);
        }
    }
}

public class DvoInstruction
{
    public string? DisplayOrder { get; set; } = "";
    public string? Text { get; set; } = "";
    public string? ImageURL { get; set; } = "";
    public string? FileName { get; set; } = "";

    public void Dump(TextWriter writer)
    {
        writer.WriteLine($"[{DisplayOrder}] {Text}");
        if (!string.IsNullOrEmpty(ImageURL))
        {
            writer.WriteLine($"   File Name: {FileName}");
            writer.WriteLine($"   Image URL: {ImageURL}");
        }
    }
}

public class DvoIngredient
{
    public string? DisplayOrder { get; set; }
    public string? AmountQty { get; set; }
    public string? AmountQtyString { get; set; }
    public string? AmountUnit { get; set; }
    public string? PreQualifier { get; set; }
    public string? Food { get; set; }
    public string? PostQualifier { get; set; }
    public string? Brand { get; set; }

    public void Dump(TextWriter writer)
    {
        // Build the ingredient output like you would see it in a standard recipe,
        // omitting extra blank spaces if a property is null or empty.

        StringBuilder sb = new();

        // Show the display order to make sure the ingredients are in the right order.
        sb.Append($"[{DisplayOrder}]");
        AppendIfNotEmpty(AmountQty);
        AppendIfNotEmpty(AmountQtyString);
        AppendIfNotEmpty(AmountUnit);
        AppendIfNotEmpty(PreQualifier);
        AppendIfNotEmpty(Food);
        AppendIfNotEmpty(PostQualifier);
        AppendIfNotEmpty(Brand);
        writer.WriteLine(sb.ToString());

        void AppendIfNotEmpty(string? value)
        {
            // Use the null-conditional operator to safely access the value,
            // and the null-coalescing operator to provide a fallback
            if (!string.IsNullOrEmpty(value?.Trim()))
            {
                sb.Append($" {value}");
            }
        }
    }
}

public class DvoMedia
{
    public string? ID { get; set; }
    public string? EntityType { get; set; }
    public string? MediaType { get; set; }
    public string? MediaContentType { get; set; }
    public string? OriginalDvoFile { get; set; }
    public string? MediaFileExt { get; set; }

    public void Dump(TextWriter writer)
    {
        writer.WriteLine($"Media ID: {ID}");
        writer.WriteLine($"Media Entity Type: {EntityType}");
        writer.WriteLine($"Media Type: {MediaType}");
        writer.WriteLine($"Media Content Type: {MediaContentType}");
        writer.WriteLine($"Media File Extension: {MediaFileExt}");
    }
}
