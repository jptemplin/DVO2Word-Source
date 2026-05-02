using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using LivingCookbookData;

namespace ExportWriters
{
    public partial class FileWriters
    {
        public static void WriteOXMLFile(LCExportData lcData, string pathDOCX, 
            string pathUserStyles, Stream stdStyles, List<string> docxTokens, bool insertIndex, bool insertTOC = true)
        {
            // Write out the LCEXportData to an OpenXML Microsoft Word .docx file
            if (lcData.Recipes == null) return;

            // Create an empty output file using the template with all the styles we'll need.
            CreateDocFromTemplate(pathDOCX, pathUserStyles, stdStyles);

            // Reopen the file and start adding content.
            // true = changes will be saved.
            using var document = WordprocessingDocument.Open(pathDOCX, true);
            // Assign a reference to the existing document body.
            Body body = document.MainDocumentPart.Document.Body;

            //Remove all the existing body children because we want to add new content.
            body.RemoveAllChildren();

            if (insertTOC)
            {
                // TOC Header into the first paragraph.
                InsertParagraph(body, "Table of Contents", "TOCTitle", 1);
                // The actual TOC.
                InsertTOC(document);
                // Start the recipes on a new page.
                InsertPageBreak(body);
            }

            foreach (var recipe in lcData.Recipes)
            {
                foreach (var token in docxTokens)
                {
                    switch (token.ToLower())
                    {
                        case "name":
                            InsertName(body, recipe, 0);
                            break;
                        case "desc":
                            InsertDescription(body, recipe); 
                            break;
                        case "note":
                            InsertNotes(body, recipe);
                            break;
                        case "mimg":
                            if (recipe.RecipeMainImage != null)
                            {
                                InsertRecipeMainImage(document, recipe.RecipeImages[0], 2.0d, "RecipeMainImage");
                            }
                            break;
                        case "ingr":
                            InsertIngredients(body, recipe);
                            break;
                        case "dirs":
                            InsertDirections(document, recipe);
                            break;
                        case "serv":
                            InsertServingsAndYield(body, recipe);
                            break;
                        case "time":
                            InsertTimes(body, recipe);
                            break;
                        case "cats":
                            InsertCategories(body, recipe);
                            break;
                        case "rate":
                            InsertRatings(body, recipe);
                            break;
                        case "srcs":
                            InsertSourceInfo(document, body, recipe);
                            break;
                        case "cuis":
                            InsertCuisine(body, recipe);
                            break;
                        case "seri":
                            InsertServingIdeas(body, recipe);
                            break;
                        case "wine":
                            InsertWineSuggestions(body, recipe);
                            break;
                        case "nutr":
                            InsertNutrition(body, recipe);
                            break;
                        default:
                            InsertParagraph(body, $"*** Unrecognized token: {{{token}}} ***", "TokenError", 1);
                            break;
                    }
                }

                if (!lcData.Recipes.LastOrDefault().Equals(recipe)) InsertPageBreak(body);
            }

            if (insertIndex)
            {
                // Start Index on a new page.
                InsertPageBreak(body);
                // Index Header into the first paragraph.
                // Use "RecipeName" style so index appears in TOC.
                InsertParagraph(body, "Index by Categories", "RecipeName", 1);
                // The actual Index.
                InsertCategoryIndex(body);
            }

            // Insert the document section properties. These must be at the end of all
            // the added paragraphs.
            InsertSectionProperties(body);

            // Save changes to the main document part. 
            document.MainDocumentPart.Document.Save();
        }
    }
}