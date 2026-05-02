using System.Xml;
using System.Xml.Serialization;

// Class library to model Living Cookbook exportable objects.
// Living Cookbook's export .fdx files are XML documents.
// These classes are designed to serialize the proper XML.
// The root class is LCExportFDX.

namespace LivingCookbookData
{
    [XmlRoot("fdx")]
    public class LCExportData
    {
        [XmlAttribute]
        public String Source = "Living Cookbook 5.0";
        [XmlAttribute]
        public String FileVersion = "2.0";
        [XmlAttribute("date", DataType="date")]
        public DateTime DateToday = DateTime.Today;
        public List<Cookbook> Cookbooks;
        public List<CookbookChapter> CookbookChapters;
        public List<Recipe> Recipes;
    }

    public class Cookbook
    {
        [XmlAttribute] public string Name = "";
        [XmlAttribute] public int ID = 0;
        [XmlAttribute] public string Comments = "";
        public bool ShouldSerializeComments() => Comments.Length > 0;
    }

    public class CookbookChapter
    {
        [XmlAttribute] public string Name = "";
        [XmlAttribute] public int ID = 0;
        [XmlAttribute] public int CookbookID = 0;
        [XmlAttribute] public int ParentChapterID = 0;
        [XmlAttribute] public string Comments = "";
        public bool ShouldSerializeComments() => Comments.Length > 0;
    }

    public class Recipe
    {
        [XmlAttribute] public string Name = "";
        [XmlAttribute] public int ID = 0;
        [XmlAttribute] public int CookbookID = 0;
        [XmlAttribute] public int CookbookChapterID = 0;
        [XmlAttribute] public string Comments = "";
        [XmlAttribute] public float Servings = 0;
        [XmlAttribute] public string Yield = "";
        [XmlAttribute] public int PreparationTime = 0;
        [XmlAttribute] public int CookingTime = 0;
        [XmlAttribute] public int InactiveTime = 0;
        [XmlAttribute] public int ReadyInTime = 0;
        [XmlAttribute] public int OvenTemperatureF = 0;
        [XmlAttribute] public int OvenTemperatureC = 0;
        [XmlAttribute] public int DegreeOfDifficulty = 0;
        [XmlAttribute] public string RecipeTypes = "";
        [XmlAttribute] public string Author = "";
        [XmlAttribute] public string Source = "";
        [XmlAttribute] public string SourcePageNumber = "";
        [XmlAttribute] public string WebPage = "";
        [XmlAttribute] public string Copyright = "";
        [XmlAttribute] public string UserData1 = "";
        [XmlAttribute] public string UserData2 = "";
        [XmlAttribute] public string UserData3 = "";
        [XmlAttribute] public string UserData4 = "";
        [XmlAttribute] public string UserData5 = "";
        [XmlAttribute] public int UserData6 = 0;
        [XmlAttribute] public int UserData7 = 0;
        [XmlAttribute] public int UserData8 = 0;
        [XmlAttribute] public int UserData9 = 0;
        [XmlAttribute] public int UserData10 = 0;
        [XmlAttribute] public string UserData11 = "";
        [XmlAttribute] public string UserData12 = "";
        [XmlAttribute] public string UserData13 = "";
        [XmlAttribute] public string UserData14 = "";
        [XmlAttribute] public string UserData15 = "";
        [XmlAttribute(DataType = "date")] public DateTime CreateDate = DateTime.Today;

        public List<RecipeIngredient> RecipeIngredients;
        public List<RecipeProcedure> RecipeProcedures;
        public List<RecipeTip> RecipeTips;
        public List<RecipeReview> RecipeReviews;
        [XmlElement("RecipeImage")]
        public RecipeMainImage RecipeMainImage;
        public List<RecipeImage> RecipeImages;
        public List<RecipeAttachment> RecipeAttachments;
        public List<RecipeAuthorNote> RecipeAuthorNotes;

        // These are extra fields MasterCook has but not in LC.
        // We need these here for outputting these to Word exports.
        [XmlIgnore] public string Description = "";
        [XmlIgnore] public string Notes = "";
        [XmlIgnore] public string WinePairings = "";
        [XmlIgnore] public string ServingIdeas = "";
        [XmlIgnore] public string Cuisine = "";
        [XmlIgnore] public string AltSourceLab = "";
        [XmlIgnore] public string AltSourceSrc = "";
        [XmlIgnore] public string Nutrition = "";
        [XmlIgnore] public List<RecipeAltTime> AltTime;

        public bool ShouldSerializeComments() => Comments.Length > 0;
        public bool ShouldSerializeServings() => Servings > 0;
        public bool ShouldSerializeYield() => Yield.Length > 0;
        public bool ShouldSerializePreparationTime() => PreparationTime > 0;
        public bool ShouldSerializeCookingTime() => CookingTime > 0;
        public bool ShouldSerializeInactiveTime() => InactiveTime > 0;
        public bool ShouldSerializeReadyInTime() => ReadyInTime > 0;
        public bool ShouldSerializeOvenTemperatureF() => OvenTemperatureF > 0;
        public bool ShouldSerializeOvenTemperatureC() => OvenTemperatureC > 0;
        public bool ShouldSerializeDegreeOfDifficulty() => DegreeOfDifficulty > 0;
        public bool ShouldSerializeRecipeTypes() => RecipeTypes.Length > 0;
        public bool ShouldSerializeAuthor() => Author.Length > 0;
        public bool ShouldSerializeSource() => Source.Length > 0;
        public bool ShouldSerializeSourcePageNumber() => SourcePageNumber.Length > 0;
        public bool ShouldSerializeWebPage() => WebPage.Length > 0;
        public bool ShouldSerializeCopyright() => Copyright.Length > 0;
        public bool ShouldSerializeUserData1() => UserData1.Length > 0;
        public bool ShouldSerializeUserData2() => UserData2.Length > 0;
        public bool ShouldSerializeUserData3() => UserData3.Length > 0;
        public bool ShouldSerializeUserData4() => UserData4.Length > 0;
        public bool ShouldSerializeUserData5() => UserData5.Length > 0;
        public bool ShouldSerializeUserData6() => UserData6 > 0;
        public bool ShouldSerializeUserData7() => UserData7 > 0;
        public bool ShouldSerializeUserData8() => UserData8 > 0;
        public bool ShouldSerializeUserData9() => UserData9 > 0;
        public bool ShouldSerializeUserData10() => UserData10 > 0;
        public bool ShouldSerializeUserData11() => UserData11.Length > 0;
        public bool ShouldSerializeUserData12() => UserData12.Length > 0;
        public bool ShouldSerializeUserData13() => UserData13.Length > 0;
        public bool ShouldSerializeUserData14() => UserData14.Length > 0;
        public bool ShouldSerializeUserData15() => UserData15.Length > 0;
    }

    public class RecipeIngredient
    {
        [XmlAttribute] public string Quantity = "";
        [XmlAttribute] public string Unit = "";
        [XmlAttribute] public string Ingredient= "";
        [XmlAttribute] public string Heading = "";
        [XmlAttribute] public string LinkType = "";

        [XmlAttribute] public int RecipeID = 0;
        [XmlAttribute] public string RecipeName = "";

        [XmlAttribute] public string IngredientID = "";
        [XmlAttribute] public string IngredientName = "";

        [XmlAttribute] public int MeasureID = 0;
        [XmlAttribute] public string Measure = "";
        [XmlAttribute] public double MeasureQuantity = 0;
        [XmlAttribute] public double MeasureGramWeight = 0;

        // This is needed for MasterCook Word Exports so we
        // retain the difference between a title and a subtitle
        [XmlIgnore] public string Code = "";

        public bool ShouldSerializeLinkType() => Heading == "N";
        public bool ShouldSerializeRecipeID() => RecipeID > 0;
        public bool ShouldSerializeRecipeName() => RecipeID > 0 && RecipeName.Length > 0;
        public bool ShouldSerializeIngredientID() => LinkType != "Recipe" && Heading == "N";
        public bool ShouldSerializeIngredientName() => IngredientID.Length > 0 && MeasureID > 0;
        public bool ShouldSerializeMeasureID() => IngredientID.Length > 0 && MeasureID > 0;
        public bool ShouldSerializeMeasure() => IngredientID.Length > 0 && MeasureID > 0;
        public bool ShouldSerializeMeasureQuantity() => MeasureID > 0 || MeasureQuantity > 0;
        public bool ShouldSerializeMeasureGramWeight() => IngredientID.Length > 0 && MeasureID > 0;

    }

    public class RecipeProcedure
    {
        [XmlAttribute]
        public string Heading = "";
        public string ProcedureText = "";
        [XmlElement("ProcedureImage")]
        public ProcedureImage Image;
    }

    public class ProcedureImage
    {
        [XmlAttribute]
        public string FileType = "";
        [XmlAttribute("dt", Namespace = "urn:schemas-microsoft-com:datatypes")]
        public string DataType = "bin.base64";
        [XmlText]
        public string ImageBinary = "";
        [XmlIgnore]
        public int Height = 0;
        [XmlIgnore]
        public int Width = 0;
        [XmlIgnore]
        public string Filename = "";
    }

    public class RecipeTip
    {
        [XmlAttribute] public string Heading = null;
        [XmlText] public string Text = "";

        public bool ShouldSerializeHeading() => !String.IsNullOrEmpty(Heading) && Heading == "True";
    }


    public class RecipeReview
    {
        [XmlAttribute] public int Rating = 0;
        [XmlAttribute] public string Reviewer = "";
        [XmlAttribute(DataType = "date")] public DateTime ReviewDate = DateTime.Today;
        [XmlText] public string Text = "";
    }

    public class RecipeImage
    {
        [XmlAttribute("dt", Namespace = "urn:schemas-microsoft-com:datatypes")]
        public string DataType = "bin.base64";
        [XmlAttribute] public string FileType = "";
        [XmlAttribute] public string Description = "";
        [XmlText] public string ImageBinary = "";
        [XmlIgnore]
        public int Height = 0;
        [XmlIgnore]
        public int Width = 0;
        [XmlIgnore]
        public string Filename = "";
    }

    // Oddly, the recipe main image NEVER serializes its description,
    // so a separate class here omits it.
    public class RecipeMainImage
    {
        [XmlAttribute("dt", Namespace = "urn:schemas-microsoft-com:datatypes")]
        public string DataType = "bin.base64";
        [XmlAttribute] public string FileType = "";
        [XmlText] public string ImageBinary = "";
        [XmlIgnore]
        public int Height = 0;
        [XmlIgnore]
        public int Width = 0;
        [XmlIgnore]
        public string Filename = "";
    }

    public class RecipeAttachment
    {
        [XmlAttribute("dt", Namespace = "urn:schemas-microsoft-com:datatypes")]
        public string DataType = "bin.base64";
        [XmlAttribute] public string FileName = "";
        [XmlAttribute] public string Description = "";
        [XmlText] public string AttachmentBinary = "";
    }

    public class RecipeAuthorNote
    {
        [XmlAttribute] public string Heading = "";
        [XmlText] public string Text = "";

        public bool ShouldSerializeHeading() => !String.IsNullOrEmpty(Heading);
    }

    // For MasterCook.
    public class RecipeAltTime
    {
        [XmlIgnore] public string Label = "";
        [XmlIgnore] public int Elapsed = 0;
    }

}
