using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;

namespace DVO_To_DOCX_Converter.RecipeDVO;

internal partial class JsonDvoFileParser : IDvoFileParser
{
    [GeneratedRegex(@"^,\s*")]
    private static partial Regex CommaRegex();

    public async Task<List<DvoRecipe>> ExtractRecipesAsync()
    {
        var dbChaptersTask = LoadRawDataAsync<JsonDvoChapter>(FilePath);
        var dbRecipesTask = LoadRawDataAsync<JsonDvoRecipe>(FilePath);
        var dbFoodsTask = LoadRawDataAsync<JsonDvoFood>(FilePath);
        var dbUnitsTask = LoadRawDataAsync<JsonDvoUnit>(FilePath);
        var dbBrandsTask = LoadRawDataAsync<JsonDvoBrand>(FilePath);
        var dbMediaTask = LoadRawDataAsync<JsonDvoMedia>(FilePath);

        // Wait for all operations to complete
        await Task.WhenAll(dbChaptersTask, dbRecipesTask, 
            dbFoodsTask, dbUnitsTask, dbBrandsTask, dbMediaTask);

        // Retrieve the database table results.
        var dbChapters = await dbChaptersTask;
        var dbRecipes = await dbRecipesTask;
        var dbFoods = await dbFoodsTask;
        var dbUnits = await dbUnitsTask;
        var dbBrands = await dbBrandsTask;
        var dbMedia = await dbMediaTask;

        List<DvoRecipe> dvoRecipes = [];

        // Convert the JSON database tables to DVO recipes.

        foreach (var dbRecipe in dbRecipes)
        {
            // Extract the recipe head.
            var dvoRecipe = new DvoRecipe
            {
                ID = dbRecipe.Id?.ToString(),
                Title = dbRecipe.Title,
                Description = dbRecipe.Description,
                Serves = dbRecipe.Serves?.ToString(),
                Yield = dbRecipe.Yield,
                Cooktime = dbRecipe.Cooktime?.ToString(),
                CooktimeString = dbRecipe.CooktimeString,
                Preptime = dbRecipe.Preptime?.ToString(),
                PreptimeString = dbRecipe.PreptimeString,
                Rank = dbRecipe.Rank,
                Notes = dbRecipe.Notes,
                Chapter = dbChapters.FirstOrDefault(c => c.Id == dbRecipe.Parent)?.Title
            };

            // Extract the recipe ingredients.
            // The ingredients are stored in the recipe table as a list of Ingredient objects.
            if (dbRecipe.Ingredients != null)
            {
                foreach (var ingredient in dbRecipe.Ingredients)
                {
                    DvoIngredient dvoIngredient = new()
                    {
                        DisplayOrder = ingredient.DisplayOrder?.ToString(),
                        AmountQty = ingredient.AmountQty,
                        AmountQtyString = ingredient.AmountQtyString,
                        PreQualifier = ingredient.PreQualifier,
                        PostQualifier = ingredient.PostQualifier
                    };

                    bool plural = IsGreaterThanOne(ingredient.AmountQty ?? string.Empty);

                    // Find the unit name from the unit ID.
                    var unit = ingredient.AmountUnit != null
                        ? dbUnits.FirstOrDefault(u => u.Id == ingredient.AmountUnit)
                        : null;
                    if (unit != null)
                    {
                        dvoIngredient.AmountUnit = plural && !string.IsNullOrEmpty(unit.PluralName) ?
                            unit.PluralName : unit.Name;
                    }

                    // This is a compatibility kludge. There is no plural name for "ounce" in the Cook'n database,
                    // but it should be pluralized to "ounces" when the quantity is greater than 1. So we'll
                    // hardcode this exception here.
                    if (plural && string.Equals(dvoIngredient.AmountUnit, "ounce", StringComparison.OrdinalIgnoreCase))
                    {
                        dvoIngredient.AmountUnit = "ounces";
                    }

                    // Find the ingredient name from a food or a recipe.
                    if (ingredient.IngredientFoodId != null)
                    {
                        var food = dbFoods.FirstOrDefault(f => f.Id == ingredient.IngredientFoodId);
                        if (food != null)
                        {
                            dvoIngredient.Food = plural && !string.IsNullOrEmpty(food.PluralName)
                                ? food.PluralName : food.Name;
                        }
                    }
                    else
                    {
                        if (ingredient.IngredientRecipeId != null)
                        {
                            dvoIngredient.Food = dbRecipes.FirstOrDefault(r => r.Id == ingredient.IngredientRecipeId)?.Title;
                        }
                    }

                    // Strip off any extra leading commas in the PostQualifier.
                    dvoIngredient.PostQualifier = ingredient.PostQualifier == null || ingredient.PostQualifier == "[null]" ?
                        string.Empty : CommaRegex().Replace(ingredient.PostQualifier.TrimStart(), "");

                    // If there's no food, but there's a post-qualifier, move the post-qualifier to the food field.
                    // Common example is a post-qualifier of "salt and pepper to taste" with no other fields filled in.
                    if (string.IsNullOrEmpty(dvoIngredient.Food) && !string.IsNullOrEmpty(dvoIngredient.PostQualifier))
                    {
                        dvoIngredient.Food = dvoIngredient.PostQualifier;
                        dvoIngredient.PostQualifier = string.Empty;
                    }

                    // If this ingredient has a brand, find the brand name.
                    if (ingredient.BrandId != null)
                    {
                        dvoIngredient.Brand = dbBrands.FirstOrDefault(b => b.Id == ingredient.BrandId)?.Name;
                    }

                    dvoRecipe.Ingredients.Add(dvoIngredient);
                }
            }

            // Extract the recipe instructions.
            // The instructions are stored in the recipe table as a single string.
            if (!string.IsNullOrEmpty(dbRecipe.Instructions))
            {
                string instructions = dbRecipe.Instructions;

                // Here we deal with the Cook'n quirk of embedding images in the instructions. They may
                // be in the middle of a block of text. We need to extract the image URL and separate the
                // image from the text. We'll do this by splitting the instructions into individual steps
                // by newlines. We'll then process each step to extract the image URL and text. We'll also
                // replace each <img ...> tag with itself surrounded by newlines.
                //
                // Here's an example. A block of text with an embedded image:
                //
                // There is text before the image<img itemprop= "photo" style = "display: block; height: auto; max-width: 100%;
                // width:100%" src="http://lh3.googleusercontent.com/zp2BdxdaXq" alt="">And there is also text afterwards.
                //
                // The above text will be converted to 3 lines like this:
                //
                // There is text before the image
                // <img itemprop= "photo" style = "display: block; height: auto; max-width: 100%; width:100%" src="http://lh3.googleusercontent.com/zp2BdxdaXq" alt="" >
                // And there is also text afterwards.

                // Pattern to match the entire <img> tag and its attributes,
                // ensuring it captures until the closing '>'
                string imgTagPattern = @"(<img[^>]+>)";
                // Replace the <img> tag with itself surrounded by newlines.
                instructions = Regex.Replace(instructions, imgTagPattern, "\n$1\n");

                // Split the instructions into individual steps by newlines.
                int displayOrder = 0;
                foreach (var instruction in instructions.Split('\n'))
                {
                    string instructionText = instruction.Trim();

                    // Skip empty instructions.
                    if (string.IsNullOrEmpty(instructionText)) continue;

                    DvoInstruction dvoInstruction = new()
                    {
                        DisplayOrder = displayOrder++.ToString(),
                        Text = instructionText,
                        ImageURL = string.Empty,
                        FileName = string.Empty
                    };

                    // If the instruction contains an image, extract the image URL.
                    // Cook'n uses <img src="URL"> to represent images in instructions.
                    string pattern = "<img\\s[^>]*?src\\s*=\\s*['\"]([^'\"]*?)['\"][^>]*>";
                    Match match = Regex.Match(instruction, pattern, RegexOptions.IgnoreCase);
                    if (match.Success)
                    {
                        dvoInstruction.ImageURL = match.Groups[1].Value;
                    }

                    // No: We now want to keep the <a tags so we can insert hyperlinks in the Word document.
                    //
                    //// Find <a> tags and replace the entire tag with just the URL.
                    //string aTagPattern = "<a\\s[^>]*?href\\s*=\\s*['\"]([^'\"]*?)['\"][^>]*>.*?</a>";
                    //instructionText = Regex.Replace(instructionText, aTagPattern, "$1", RegexOptions.IgnoreCase);

                    // Remove all variations of <br>, <br/>, and <br /> tags.
                    string brTagPattern = "<br\\s*/?>";
                    instructionText = Regex.Replace(instructionText, brTagPattern, "", RegexOptions.IgnoreCase);

                    // Remove all existing step numbers from the instruction text.
                    // Step numbers are any number of digits followed by a '.', ')', or '-' and any number of spaces.
                    // The export formats take care of numbering the steps by themselves.
                    string stepNumberPattern = @"^\d+[\.\)\-]\s*";
                    instructionText = Regex.Replace(instructionText, stepNumberPattern, "");

                    // Update the instruction text after processing <a> tags.
                    dvoInstruction.Text = instructionText;

                    dvoRecipe.Instructions.Add(dvoInstruction);
                }
            }

            // Extract recipe image.
            // Recipes only contain one image, which is stored in the media table.
            // The Uuid is the name of the image file in the DVO file.
            // Optimization: Using the lookup here avoids scanning the entire dbMedia table for every recipe.
            var mediaLookup = dbMedia.ToLookup(m => m.EntityId);
            var mediaItems = mediaLookup[dbRecipe.Id];

            foreach (var media in mediaItems)
            {
                // If MediaType is null, or if MediaType isn't "photo", skip this media.
                if (!string.Equals(media.MediaType, "photo", StringComparison.OrdinalIgnoreCase))
                    continue;

                var DvoMedia = new DvoMedia
                {
                    // The ID is the file name of the media file in the DVO file.
                    ID = media.Uuid?.ToString(),
                    EntityType = media.EntityType?.ToString(),
                    MediaType = media.MediaType,
                    MediaContentType = media.MediaContentType,
                    OriginalDvoFile = FilePath,
                    // Using modern null-conditional check for consistency
                    MediaFileExt = media.MediaContentType?.Split('/').LastOrDefault() ?? string.Empty
                };

                // Check if the media file exists in the DVO file.
                if (MediaFileExists(FilePath, DvoMedia.ID ?? string.Empty))
                {
                    dvoRecipe.Media.Add(DvoMedia);
                }
                else
                {
                    // For a breakpoint, just to suppress the unused variable warning.
                    _ = DvoMedia.ID;
                }
            }

            dvoRecipes.Add(dvoRecipe);
        }

        // Finally, sort the recipes by their title, then by their chapter.
        // This makes the sorting deterministic for regression testing.
        dvoRecipes = [.. dvoRecipes
        .OrderBy(recipe => recipe.Title, StringComparer.OrdinalIgnoreCase)
        .ThenBy(recipe => recipe.Chapter, StringComparer.OrdinalIgnoreCase)];

        return dvoRecipes;
    }

    // Function to check if the media file exists in the DVO file. The DVO file is
    // a zip archive. The media file is stored in the root of the archive.
    private static bool MediaFileExists(string dvoFilePath, string mediaID)
    {
        if (string.IsNullOrEmpty(mediaID)) return false;

        string mediaFileName = mediaID;
        using FileStream zipToOpen = new(dvoFilePath, FileMode.Open);
        using ZipArchive archive = new(zipToOpen, ZipArchiveMode.Read);
        ZipArchiveEntry? entry = archive.GetEntry(mediaFileName);

        return entry != null;
    }

    // Sigh. Cook'n exports the AmountQty as a fraction string, like "1/2" or "3/4".
    // There's no separate field for the numeric value. To determine if we should use the plural
    // form of the unit and food, we need to parse the fraction string and check if it's
    // greater than 1. For example, "1/2" is not greater than 1, but "3/2" is greater than 1.
    // If the AmountQty is null or empty, we'll treat it as not greater than 1.
    public static bool IsGreaterThanOne(string fraction)
    {
        if (string.IsNullOrWhiteSpace(fraction))
            throw new ArgumentException("Input cannot be empty.");

        // Split the string into numerator and denominator
        string[] parts = fraction.Split('/');

        if (parts.Length != 2)
            throw new FormatException("Input must be in the format 'numerator/denominator'.");

        // Parse the parts to integers
        if (long.TryParse(parts[0], out long numerator) &&
            long.TryParse(parts[1], out long denominator))
        {
            if (denominator == 0)
                throw new DivideByZeroException("Denominator cannot be zero.");

            // Handle negative denominators by normalizing the comparison
            // If both are positive, 3/2 > 1 is just 3 > 2.
            if (denominator > 0)
            {
                return numerator > denominator;
            }
            else
            {
                // If denominator is negative, the inequality flips
                return numerator < denominator;
            }
        }

        throw new FormatException("Numerator and denominator must be valid integers.");
    }
}