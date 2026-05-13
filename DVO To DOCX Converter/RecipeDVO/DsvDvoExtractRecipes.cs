using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;

namespace DVO_To_DOCX_Converter.RecipeDVO;

// This class is responsible for parsing DSV DVO files (created by Cook'n 9.0 through 16.1.4).

public sealed partial class DsvDvoFileParser : IDvoFileParser
{
    [GeneratedRegex(@"^,\s*")]
    private static partial Regex CommaRegex();

    public async Task<List<DvoRecipe>> ExtractRecipesAsync()
    {
        string copyPattern = "_copy\\d+$";

        // Initiate asynchronous operations to load all the database tables from the DVO file.
        var dbRecipesTask = LoadRawDataAsync<DsvDvoRecipe>(FilePath);
        var dbRecipeDescsTask = LoadRawDataAsync<DsvDvoRecipeDesc>(FilePath);
        var dbIngredientsTask = LoadRawDataAsync<DsvDvoIngredient>(FilePath);
        var dbFoodsTask = LoadRawDataAsync<DsvDvoFood>(FilePath);
        var dbUnitsTask = LoadRawDataAsync<DsvDvoUnit>(FilePath);
        var dbBrandsTask = LoadRawDataAsync<DsvDvoBrand>(FilePath);
        var dbMediaTask = LoadRawDataAsync<DsvDvoMedia>(FilePath);
        var dbChaptersTask = LoadRawDataAsync<DsvDvoChapter>(FilePath);

        // Wait for all operations to complete
        await Task.WhenAll(dbRecipesTask, dbRecipeDescsTask, dbIngredientsTask, dbFoodsTask,
            dbUnitsTask, dbBrandsTask, dbMediaTask, dbChaptersTask);

        // Retrieve the database table results.
        var dbRecipes = await dbRecipesTask;
        var dbRecipeDescs = await dbRecipeDescsTask;
        var dbIngredients = await dbIngredientsTask;
        var dbFoods = await dbFoodsTask;
        var dbUnits = await dbUnitsTask;
        var dbBrands = await dbBrandsTask;
        var dbMedia = await dbMediaTask;
        var dbChapters = await dbChaptersTask;

        List<DvoRecipe> dvoRecipes = [];

        // Perform the one-to-one join query between dbRecipes and dbRecipeDescs.
        // We'll call this the recipe head.
        var recipeHeadQuery = from recipe in dbRecipes
                              join recipeDesc in dbRecipeDescs
                              on recipe.ID equals recipeDesc.ID
                              select new
                              {
                                  recipe.ID,
                                  recipeDesc.Title,
                                  recipeDesc.Description,
                                  recipeDesc.ParentID,
                                  recipe.Instructions,
                                  recipe.Serves,
                                  recipe.Yield,
                                  recipe.Rank,
                                  recipe.Cooktime,
                                  recipe.CooktimeString,
                                  recipe.Preptime,
                                  recipe.PreptimeString,
                                  recipe.Notes
                              };

        // Main loop to process each recipe head.
        foreach (var recipeHead in recipeHeadQuery)
        {
            // If the recipe head title has a "_copynn" suffix, skip the recipe.
            // It's a copy of a recipe that's used as an ingredient in another recipe.
            // We don't want to export these.
            if (Regex.IsMatch(recipeHead.Title, copyPattern))
            {
                continue;
            }

            // Fill in the recipe head information.
            DvoRecipe dvoRecipe = new()
            {
                ID = recipeHead.ID,
                Title = recipeHead.Title,
                Chapter = recipeHead.ParentID,
                Description = recipeHead.Description,
                Serves = recipeHead.Serves,
                Yield = recipeHead.Yield,
                Cooktime = recipeHead.Cooktime,
                CooktimeString = recipeHead.CooktimeString,
                Preptime = recipeHead.Preptime,
                PreptimeString = recipeHead.PreptimeString,
                Rank = recipeHead.Rank,
                Notes = recipeHead.Notes
            };

            // Instructions
            if (!string.IsNullOrEmpty(recipeHead.Instructions))
            {
                string instructions = recipeHead.Instructions;

                // Here we deal with the Cook'n quirk of embedding images in the instructions. They may
                // be in the middle of a block of text. We need to extract the image URL and separate the
                // image from the text. We'll do this by splitting the instructions into individual steps
                // by newlines. We'll then process each step to extract the image URL and text. We'll also
                // replace each <img ...> tag with itself surrounded by newlines. This will allow us to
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

            // Query to find the recipe chapter for this recipe. It joins with ID in db_chapter
            if (!string.IsNullOrEmpty(recipeHead.ParentID))
            {
                var chapterForRecipe = dbChapters.FirstOrDefault(chapter => chapter.ID == recipeHead.ParentID);
                if (chapterForRecipe != null)
                {
                    // If the chapter title is "TEMPORARY_TRANSPORT", we'll leave the chapter empty.
                    // This is a Cook'n quirk where the chapter is used to store a single recipe.
                    dvoRecipe.Chapter = chapterForRecipe.Title != "TEMPORARY_TRANSPORT"
                        ? chapterForRecipe.Title : string.Empty;
                }
            }

            // Query to find the recipe image for this recipe. It joins with EntityID in db_media
            var recipeImage = from medium in dbMedia
                              where medium.EntityID == recipeHead.ID
                              select medium;
            if (recipeImage != null)
            {
                foreach (var image in recipeImage) // There should only be one image, but for the future...
                {
                    // Skip non-image media types. Only images are supported for all the export formats.
                    if (!string.Equals(image.MediaType, "IMAGE", StringComparison.OrdinalIgnoreCase)) continue;

                    DvoMedia dvoMedia = new()
                    {
                        ID = image.ID,
                        EntityType = image.EntityType,
                        MediaType = image.MediaType,
                        MediaContentType = image.MediaContentType,
                        OriginalDvoFile = FilePath,
                        MediaFileExt = image.MediaContentType != null ?
                            image.MediaContentType.Split('/').LastOrDefault() ?? string.Empty : string.Empty
                    };
                    // Yikes! Sometimes the DVO archive refers to a media file that doesn't exist.
                    // We need to check if the media file exists in the DVO archive before adding it.
                    if (!string.IsNullOrEmpty(dvoMedia.ID) && MediaFileExists(FilePath, dvoMedia.ID))
                    {
                        dvoRecipe.Media.Add(dvoMedia);
                    }
                    else
                    {
                        _ = dvoMedia.ID; // For a breakpoint; just to suppress the warning.
                    }
                }
            }

            // Query to find all ingredients related to the current recipe
            var ingredientsForRecipe = from ingredient in dbIngredients
                                       where ingredient.ParentID == recipeHead.ID
                                       orderby Convert.ToInt32(ingredient.DisplayOrder)
                                       select ingredient;
            if (ingredientsForRecipe != null)
            {
                // Inner loop to process each ingredient for the current recipe.
                foreach (var ingredient in ingredientsForRecipe)
                {
                    DvoIngredient dvoIngredient = new()
                    {
                        DisplayOrder = ingredient.DisplayOrder,
                        AmountQty = ingredient.AmountQty,
                        AmountQtyString = ingredient.AmountQtyString
                    };

                    bool plural = false;
                    bool parseSuccess = float.TryParse(ingredient.AmountQty, out float amountQtyFloat);
                    if (parseSuccess)
                    {
                        plural = (amountQtyFloat > 1.0);
                    }

                    // Query to find the unit related to the current ingredient
                    if (!string.IsNullOrEmpty(ingredient.AmountUnit))
                    {
                        // Fetch the unit related to the current ingredient once
                        var unitForIngredient = dbUnits.FirstOrDefault(unit => unit.ID == ingredient.AmountUnit);
                        if (unitForIngredient != null)
                        {
                            // Use the plural name if the amount is greater than 1, but not if it's "[null]".
                            dvoIngredient.AmountUnit = (plural && unitForIngredient.PluralName != "[null]")
                                ? unitForIngredient.PluralName : unitForIngredient.Name;
                        }
                    }

                    // Query to find the food item related to the current ingredient
                    if (!string.IsNullOrEmpty(ingredient.IngredientFoodID))
                    {
                        var foodForIngredient = dbFoods.FirstOrDefault(food => food.ID == ingredient.IngredientFoodID);
                        if (foodForIngredient != null)
                        {
                            // Use the plural name if the amount is greater than 1, but not if it's "[null]".
                            dvoIngredient.Food = (plural && !string.IsNullOrEmpty(foodForIngredient.PluralName) && foodForIngredient.PluralName != "[null]")
                                ? foodForIngredient.PluralName : foodForIngredient.Name;
                        }
                    }
                    else if (!string.IsNullOrEmpty(ingredient.IngredientRecipeID))
                    {
                        // If the ingredient is a recipe, we need to find the recipe title
                        // Query dbRecipeDescs to find the matching recipe description based on IngredientRecipeID
                        var recipeDescForIngredient = dbRecipeDescs.FirstOrDefault(desc => desc.ID == ingredient.IngredientRecipeID);
                        if (recipeDescForIngredient != null)
                        {
                            // Use Regex to remove the "_copynn" suffix from the title
                            if (!string.IsNullOrEmpty(recipeDescForIngredient.Title))
                            {
                                string titleWithoutSuffix = Regex.Replace(recipeDescForIngredient.Title, copyPattern, "");
                                dvoIngredient.Food = titleWithoutSuffix;
                            }
                        }
                    }

                    // Cook'n uses [null] to represent empty strings here.
                    dvoIngredient.PreQualifier = ingredient.PreQualifier == "[null]" ?
                        string.Empty : ingredient.PreQualifier;

                    // Ensure dvoIngredient.PostQualifier is initialized to an empty string if
                    // ingredient.PostQualifier is null or "[null]".
                    // Strip off any extra leading commas in the PostQualifier.
                    dvoIngredient.PostQualifier = ingredient.PostQualifier == null || ingredient.PostQualifier == "[null]" ?
                        string.Empty : CommaRegex().Replace(ingredient.PostQualifier.TrimStart(), "");

                    //Query to find the brand related to the current ingredient
                    if (!string.IsNullOrEmpty(ingredient.BrandID))
                    {
                        var brandForIngredient = dbBrands.Single(brand => brand.ID == ingredient.BrandID);
                        if (brandForIngredient != null)
                        {
                            dvoIngredient.Brand = brandForIngredient.Name;
                        }
                    }

                    // If there's no food, but there's a post-qualifier, move the post-qualifier to the food field.
                    // Common example is a post-qualifier of "salt and pepper to taste" with no other fields filled in.
                    if (string.IsNullOrEmpty(dvoIngredient.Food) && !string.IsNullOrEmpty(dvoIngredient.PostQualifier))
                    {
                        dvoIngredient.Food = dvoIngredient.PostQualifier;
                        dvoIngredient.PostQualifier = string.Empty;
                    }

                    dvoRecipe.Ingredients.Add(dvoIngredient);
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

}