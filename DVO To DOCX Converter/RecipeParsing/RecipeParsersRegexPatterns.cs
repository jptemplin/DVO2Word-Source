using System.Text.RegularExpressions;

namespace RecipeParsingUtilities;

public partial class RecipeParseUtils
{
    private static readonly Regex TimePattern = TimeRegex();
    private static readonly Regex ServingsPattern = ServingsRegex();
    private static readonly Regex QtyPattern = QuantityRegex();
    private static readonly Regex UnitPattern = UnitRegex();

    [GeneratedRegex(@"^\s*                                                      # Anchor at start
            (                                                                   # Parse examples:
            (?<hrs>\d+)(\.\d*)?.*\b(?<hrsu>(hours|hour|hrs|hr|h)\b)\D*          # 5 hours 23 mins
                (?<mins>\d+)(\.\d*)?.*\b(?<minu>(minutes|minute|mins|min|m)\b)  # 5 hours and 23 minutes
            | (?<hrs>\d+)(?<frac>\.\d*)?.*\b(?<hrsu>(hours|hour|hrs|hr|h)\b)    # 2.5 hours
            | (?<mins>\d+)(\.\d*)?.*\b(?<minu>(minutes|minute|mins|min|m)\b)    # 23 minutes
            | (?<hrs>\d+)(\.\d*)?\:(?<mins>\d+)(\.\d*)?                         # 5:20 (hours:minutes)
            | \:(?<mins>\d+)(\.\d*)?                                            # :35  (minutes)                                  
            | (?<mins>\d+)(\.\d*)?                                              # 27   (minutes) 
            )
            ", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace, "en-US")]
    private static partial Regex TimeRegex();

    [GeneratedRegex(@"^           # Anchor at the start of the string
            (?<prefix>\D*)        # Match leading non-digits, group into prefix
            (?<num>               # Match a number that follows, group into num
                \d+\-\d+\/\d+  |  # Could be a mixed number, like 1-1/2
                \d+\s*\d+\/\d+ |  # Could be a mixed number, like 1 1/2
                \d+\/\d+       |  # Could be a fraction alone, like 1/2
                \d*\.\d*       |  # Could be a decimal, like 3.14 or 25. or .5
                \d+               # Could be an integer like 36
            )?                    # num is optional. 
                                  # Capture rest of the string, stripping off
            \s*(?<rest>.*)        #    any leading whitespace, group into rest
            ", RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex ServingsRegex();

    [GeneratedRegex(@"^           # Anchor at the start of the string
            (?<ws>\s*)            # Match leading whitespace, group into ws
            (?<num>               # Match a number that follows, group into num
                \d+\-\d+\/\d+  |  # Could be a mixed number, like 1-1/2
                \d+\s*\d+\/\d+ |  # Could be a mixed number, like 1 1/2
                \d+\/\d+       |  # Could be a fraction alone, like 1/2
                \d*\.\d*       |  # Could be a decimal, like 3.14 or 25. or .5
                \d+               # Could be an integer like 36
            )?                    # num is optional. 
                                  # Capture rest of the string, stripping off
            \s*(?<rest>.*)        #    any leading whitespace, group into rest
            ", RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex QuantityRegex();

    [GeneratedRegex(@"^          # Anchor at the start of the string
            (?<ws>\s*)           # Match leading whitespace, group into ws
            (?<unit>\b           # Match a unit of measure, \b both ends matches whole word.
            " +

            // This is all of the possible units which get concatenated at compile time
            // Into a single long "or" list, i.e. "(bags|bag|bars|bar| ... |sticks|stick|strips|strip)"
            // Having this in a long string literal allows use of the C# regex source generator.

            "(bags|bag" +
            "|bars|bar" +
            "|blocks|block" +
            "|bottles|bottle" +
            "|boxes|box" +
            "|bulbs|bulb" +
            "|bunches|bunch" +
            "|cans|can" +
            "|cartons|carton" +
            "|cloves|clove" +
            "|containers|container" +
            "|cubes|cube" +
            "|cups|cup|c" +
            "|dashes|dash" +
            "|drops|drop" +
            "|ears|ear" +
            "|envelopes|envelope" +
            "|fillets|fillet" +
            "|gallons|gallon|gals|gal" +
            "|grams|gram|gr|g" +
            "|handfulls|handfull" +
            "|heads|head" +
            "|kilograms|kilogram|kilos|kilo|kg" +
            "|leaves|leaf" +
            "|liters|liter" +
            "|loaves|loaf" +
            "|mls|ml" +
            "|tablespoons|tablespoon|tbl|tbsp" + "tbs" +
            "|teaspoons|teaspoon|tsp" +
            "|ounces|ounce|oz" +
            "|packages|package|pkgs|pkg" +
            "|packets|packet" +
            "|pinches|pinch" +
            "|pint|pts|pt" +
            "|pounds|pound|lbs|lb" +
            "|quarts|quart|qts|qt" +
            "|recipes|recipe" +
            "|ribs|rib" +
            "|sheets|sheet" +
            "|slices|slice" +
            "|sprigs|sprig" +
            "|stalks|stalk" +
            "|sticks|stick" +
            "|strips|strip)" +

            @"\b\.?              # Match an optional abbreviation period at the end
            )?                   # Unit of measure is optional.
            \s*(?<rest>.*)       # Strip any leading whitespace, group into rest
                                 # the period could have been on the end of the unit e.g., tsp.
            ", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace, "en-US")]
    private static partial Regex UnitRegex();
}