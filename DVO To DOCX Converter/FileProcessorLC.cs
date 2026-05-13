using DVO_To_DOCX_Converter.RecipeDVO;
using LivingCookbookData;
using RecipeParsingUtilities;
using SkiaSharp;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace DVO_To_DOCX_Converter;

public class FDXFile
{
    public static LCExportData CreateFDXFile(List<DvoRecipe> recipes)
    {
        LCExportData lcData = new()
        {
            Recipes = []
        };

        foreach (DvoRecipe dvoRecipe in recipes)
        {
            Recipe lcRecipe = new()
            {
                // Recipe Name
                Name = dvoRecipe.Title ?? "",

                // Yield
                Yield = dvoRecipe.Yield ?? "",
            };

            //In LC there is only a comments filed, so we concatenate the description and notes into that field.
            //If there is only one of them, we just use that one for the comments.

            lcRecipe.Comments = "";

            // Description
            if (!string.IsNullOrEmpty(dvoRecipe.Description))
            {
                lcRecipe.Description = dvoRecipe.Description;
                lcRecipe.Comments += dvoRecipe.Description;
            }

            // Notes - new in Cook'n 16.
            if (!string.IsNullOrEmpty(dvoRecipe.Notes))
            {
                lcRecipe.Notes = dvoRecipe.Notes;
                if (lcRecipe.Comments != "")
                {
                    lcRecipe.Comments += "\n\n"; // Separate description and notes with some space if both exist.
                }
                lcRecipe.Comments += dvoRecipe.Notes;
            }

            // Finally , find <a> tags and replace the entire tag with just the URL.
            string aTagPattern = "<a\\s[^>]*?href\\s*=\\s*['\"]([^'\"]*?)['\"][^>]*>.*?</a>";
            lcRecipe.Comments = Regex.Replace(lcRecipe.Comments, aTagPattern, "$1", RegexOptions.IgnoreCase);

            // Cook Time
            if (dvoRecipe.Cooktime != null)
            {
                // Convert the cook time to an integer. If the cook time is 0, try to
                // parse the cook time string for a numeric value.
                lcRecipe.CookingTime = 0;
                if (int.TryParse(dvoRecipe.Cooktime, out int cookTime))
                {
                    lcRecipe.CookingTime = cookTime;
                }
                if (lcRecipe.CookingTime == 0 && !string.IsNullOrEmpty(dvoRecipe.CooktimeString))
                {
                    var(num, _) = RecipeParseUtils.ParseStringWithLeadingNumericNoFractions(dvoRecipe.CooktimeString);
                    if (!string.IsNullOrEmpty(num))
                    {
                        if (int.TryParse(num, out cookTime))
                        {
                            lcRecipe.CookingTime = cookTime;
                        }
                    }
                }
            }

            // Prep Time
            if (dvoRecipe.Preptime != null)
            {
                // Convert the prep time to an integer. If the prep time is 0, try to
                // parse the prep time string for a numeric value.
                lcRecipe.PreparationTime = 0;
                if (int.TryParse(dvoRecipe.Preptime, out int prepTime))
                {
                    lcRecipe.PreparationTime = prepTime;
                }
                if (lcRecipe.PreparationTime == 0 && !string.IsNullOrEmpty(dvoRecipe.PreptimeString))
                {
                    var (num, _) = RecipeParseUtils.ParseStringWithLeadingNumericNoFractions(dvoRecipe.PreptimeString);
                    if (!string.IsNullOrEmpty(num))
                    {
                        if (int.TryParse(num, out prepTime))
                        {
                            lcRecipe.PreparationTime = prepTime;
                        }
                    }
                }
            }

            // Servings
            if (dvoRecipe.Serves != null)
            {
                lcRecipe.Servings = 0;

                Tuple<string, string> servResult
                    = RecipeParseUtils.ParseStringWithLeadingNumeric(dvoRecipe.Serves);

                lcRecipe.Servings = RecipeParseUtils.ParseFloat(servResult.Item1);
            }

            // Recipe Types (DVO Chapter)
            lcRecipe.RecipeTypes = dvoRecipe.Chapter ?? "";

            // Recipe Ingredients
            if (dvoRecipe.Ingredients != null && dvoRecipe.Ingredients.Count > 0)
            {
                lcRecipe.RecipeIngredients = [];
                foreach (var ingredient in dvoRecipe.Ingredients)
                {
                    RecipeIngredient recipeIngredient = new()
                    {
                        Unit = ingredient.AmountUnit ?? "",
                        Ingredient = ingredient.Food ?? "",
                        Quantity = ingredient.AmountQtyString ?? ""
                    };

                    // If the quantity is the string "0", set it to an empty string.
                    // Cook'n uses a "0" to indicate the ingredient is either a
                    // header or an ingredient with no quantity, (e.g. "Salt to taste").
                    // But other exports use an empty string to indicate no quantity.
                    if (recipeIngredient.Quantity == "0" || recipeIngredient.Quantity == "[null]")
                    {
                        recipeIngredient.Quantity = "";
                    }

                    // Prepend the pre-qualifier if it exists,
                    if (!string.IsNullOrEmpty(ingredient.PreQualifier))
                    {
                        recipeIngredient.Ingredient = ingredient.PreQualifier + " " + recipeIngredient.Ingredient;
                    }

                    // Append the post-qualifier if it exists.
                    if (!string.IsNullOrEmpty(ingredient.PostQualifier))
                    {
                        recipeIngredient.Ingredient = recipeIngredient.Ingredient + ", " + ingredient.PostQualifier;
                    }

                    // Append the brand if it exists.
                    if (!string.IsNullOrEmpty(ingredient.Brand))
                    {
                        recipeIngredient.Ingredient = recipeIngredient.Ingredient + " (" + ingredient.Brand + ")";
                    }

                    lcRecipe.RecipeIngredients.Add(recipeIngredient);
                }
            }

            // Recipe Directions
            if (dvoRecipe.Instructions != null)
            {
                lcRecipe.RecipeProcedures = [];

                foreach (var instruction in dvoRecipe.Instructions)
                {
                    if (instruction != null && !string.IsNullOrEmpty(instruction.Text))
                    {
                        RecipeProcedure procedure = new();

                        // If the instruction has an image URL, download the image and add it to the procedure.
                        if (!string.IsNullOrEmpty(instruction.ImageURL))
                        {
                            ProcedureImage image = GetImageDataURL(instruction.ImageURL);
                            if (image != null && image.Height > 0 && image.Width > 0)
                            { 
                                procedure.ProcedureText = "[Image imported from Cook'n cloud]";
                                procedure.Image = image;
                            }
                        }
                        else // Just a regular instruction.
                        {
                            procedure.ProcedureText = instruction.Text ?? "";
                        }
                        lcRecipe.RecipeProcedures.Add(procedure);
                    }
                }
            }

            // Recipe Images
            if (dvoRecipe.Media != null && dvoRecipe.Media.Count > 0)
            {
                lcRecipe.RecipeImages = [];

                foreach (var media in dvoRecipe.Media)
                {
                    RecipeImage image = GetImageData(media);
                    lcRecipe.RecipeImages.Add(image);

                    if (dvoRecipe.Media.First() == media)
                    {
                        lcRecipe.RecipeMainImage = new()
                        {
                            FileType = image.FileType,
                            ImageBinary = image.ImageBinary
                        };
                    }
                }
            }

            // Recipe Rank (number of stars)
            if (dvoRecipe.Rank.HasValue)
            {
                lcRecipe.RecipeReviews = [];
                var review = new RecipeReview()
                {
                    Rating = dvoRecipe.Rank.Value
                };
                lcRecipe.RecipeReviews.Add(review);
            }

            // Done copying data. Add this recipe to the list.
            lcData.Recipes.Add(lcRecipe);
        }

        return lcData;
    }

    public static RecipeImage GetImageData(DvoMedia media)
    {
        if (media.ID == null) return new RecipeImage();

        RecipeImage recipeImage = new()
        {
            FileType = media.MediaFileExt ?? "",
        };

        using FileStream zipToOpen = new(media.OriginalDvoFile ?? "", FileMode.Open);
        using ZipArchive archive = new(zipToOpen, ZipArchiveMode.Read);
        ZipArchiveEntry? entry = archive.GetEntry(media.ID);
        if (entry != null)
        {
            using MemoryStream ms = new();
            using (Stream entryStream = entry.Open())
            {
                entryStream.CopyTo(ms);
            }

            byte[] imageBytes = ms.ToArray();

            // Check if the image is a WebP file and convert it to JPG if necessary.
            // FDX files do not support WebP images. JPG is just fine for DOCX.
            if (media.MediaFileExt?.ToLowerInvariant() == "webp")
            {
                using var webpImage = SKImage.FromEncodedData(imageBytes);
                using var bitmap = SKBitmap.FromImage(webpImage);
                // Create an SKImage from the SKBitmap
                using var imageFromBitmap = SKImage.FromBitmap(bitmap);
                // Encode the SKImage to JPEG format
                using var jpgData = imageFromBitmap.Encode(SKEncodedImageFormat.Jpeg, 100); // 100 is the quality setting for JPG encoding.
                imageBytes = jpgData.ToArray();
                // Update the FileType to JPG after conversion
                recipeImage.FileType = "jpg";

            }

            // Convert the (possibly converted) image bytes to a base64 string
            recipeImage.ImageBinary = Convert.ToBase64String(imageBytes);

            // Load the image to get its dimensions
            using var image = SKImage.FromEncodedData(imageBytes);
            recipeImage.Width = image.Width;
            recipeImage.Height = image.Height;
        }
        else
        {
            throw new FileNotFoundException($"Image {media.ID} was not found in the export.");
        }

        return recipeImage;
    }

    public static ProcedureImage GetImageDataURL(string imageURL)
    {
        ProcedureImage procedureImage = new()
        {
            FileType = "",
            Height = 0,
            Width = 0,
            ImageBinary = ""
        };

        try
        {
            // Configure HttpClient with a timeout.
            HttpClient httpClient = new()
            {
                Timeout = TimeSpan.FromSeconds(10) // Set timeout to 10 seconds.
            };

            // Attempt to download the image from the URL synchronously.
            HttpResponseMessage response = httpClient.GetAsync(imageURL).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                using Stream imageStream = response.Content.ReadAsStreamAsync().GetAwaiter().GetResult();

                // Convert the image stream to a byte array.
                byte[] imageBytes;
                using (MemoryStream ms = new())
                {
                    imageStream.CopyTo(ms); // Synchronous copy
                    imageBytes = ms.ToArray();
                }

                using var inputStream = new MemoryStream(imageBytes);
                using var original = SKBitmap.Decode(inputStream);
                using var image = SKImage.FromBitmap(original);
                // We'll always convert the image to a JPG. Testing shows they're already
                // JPG on the Cook'n cloud, but we'll convert them just in case that changes someday 
                // and we know jpg will always work with the other export formats.
                using var data = image.Encode(SKEncodedImageFormat.Jpeg, 80); // 80 is the quality setting.

                procedureImage.ImageBinary = Convert.ToBase64String(data.ToArray());
                procedureImage.Width = original.Width;
                procedureImage.Height = original.Height;
            }
            else
            {
                throw new Exception("Failed to download the image: " + response.ReasonPhrase);
            }
        }
        catch (HttpRequestException e)
        {
            // Throw a more specific exception if you want to handle this case differently in the calling code.
            throw new Exception("Error fetching image due to an HTTP request issue.", e);
        }
        catch (TaskCanceledException e)
        {
            // Specifically handle timeout scenarios.
            throw new TimeoutException("Request for image timed out.", e);
        }
        catch (Exception e)
        {
            // Rethrow any other unforeseen exceptions.
            throw new Exception("An error occurred while fetching the image.", e);
        }

        return procedureImage;
    }


    public static void WriteXMLFile(LCExportData fdx, string pathXML)
    {
        // Serialize the lcData to an .fdx file for import into Living Cookbook.
        // Create the XML serializer and initialize it to the namespace matching the one Living Cookbook uses.
        // In .NET 6 we have to explicitly request indentation to match output of previous .NET 5 version
        // to assist in regression testing.

        XmlSerializerNamespaces ns = new();
        ns.Add("dt", "urn:schemas-microsoft-com:datatypes");
        XmlSerializer serializerXML = new(typeof(LCExportData));

        TextWriter writerText = new StreamWriter(pathXML);
        XmlTextWriter writerXML = new(writerText)
        {
            Formatting = Formatting.Indented
        };

        serializerXML.Serialize(writerXML, fdx, ns);
        writerXML.Close();
    }
}
