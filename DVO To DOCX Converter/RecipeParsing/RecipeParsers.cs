using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace RecipeParsingUtilities;

public partial class RecipeParseUtils
{
    public static Tuple<string, string> ParseUnit(string inString)
    {
        string unitPart = "";
        string restPart = "";
        string convert = ConvertVulgarFractions(inString);

        Match match = UnitPattern.Match(convert);
        if (match.Success)
        {
            // Throw away group "ws" for now.
            unitPart = match.Groups["unit"].Value;
            restPart = match.Groups["rest"].Value;
        }
        return new Tuple<string, string>(unitPart, restPart);
    }

    public static Tuple<string, string> ParseQuantity(string inString)
    {
        string numPart = "";
        string restPart = "";
        string convert = ConvertVulgarFractions(inString);

        Match match = QtyPattern.Match(convert);
        if (match.Success)
        {
            // Throw away group "ws" for now.
            numPart = match.Groups["num"].Value;
            restPart = match.Groups["rest"].Value;
        }
        return new Tuple<string, string>(numPart, restPart);
    }

    public static Tuple<string, string> ParseServings(string inString)
    {
        string numPart = "";
        string restPart = "";
        string convert = ConvertVulgarFractions(inString);

        Match match = ServingsPattern.Match(convert);
        if (match.Success)
        {
            // Throw away group "prefix" for now.
            numPart = match.Groups["num"].Value;
            restPart = match.Groups["rest"].Value;
        }
        return new Tuple<string, string>(numPart, restPart);
    }

    public static bool ParseTime(string inString, out int result)
    {
        result = 0;
        if (inString.Length == 0) return false;

        string convert = ConvertVulgarFractions(inString);
        Match match = TimePattern.Match(convert);

        string hrsPart, minsPart, fracPart;

        if (match.Success)
        {
            hrsPart = match.Groups["hrs"].Value;
            minsPart = match.Groups["mins"].Value;
            fracPart = match.Groups["frac"].Value;
        }
        else
        {
            result = 0;
            return false;
        }

        try
        {
            int hrs = 0;
            int mins = 0;
            double frac = 0;

            if (hrsPart.Length > 0)
                hrs = int.Parse(hrsPart, CultureInfo.InvariantCulture);

            if (minsPart.Length > 0)
                mins = int.Parse(minsPart, CultureInfo.InvariantCulture);

            if (fracPart.Length > 0)
                frac = double.Parse(fracPart, CultureInfo.InvariantCulture);

            result = (60 * hrs) + (int)(60 * frac) + mins;

            return true;
        }
        catch (Exception)
        {
            result = 0;
            return false;
        }
    }

    [GeneratedRegex(@"
                ^                     # Anchor at the start of the string
                (?<ws>\s*)            # Match leading whitespace, group into ws
                (?<num>               # Match a number that follows, group into num
                    \d+\-\d+\/\d+  |  # Could be a mixed number, like 1-1/2
                    \d+\s*\d+\/\d+ |  # Could be a mixed number, like 1 1/2
                    \d+\/\d+       |  # Could be a fraction alone, like 1/2
                    \d*\.\d*       |  # Could be a decimal, like 3.14 or 25. or .5
                    \d+               # Could be an integer like 36
                )                     # Capture rest of the string, stripping off
                \s*(?<rest>.*)        #    any leading whitespace, group into rest
                ", RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex MyRegex();

    public static Tuple<string, string> ParseStringWithLeadingNumeric(string inString)
    {
        Regex pattern = MyRegex();

        string numPart = "";
        string restPart = "";
        string convert = ConvertVulgarFractions(inString);

        var match = pattern.Match(convert);
        if (match.Success)
        {
            // Throw away group "ws" for now.
            numPart = match.Groups["num"].Value;
            restPart = match.Groups["rest"].Value;
        }
        return new Tuple<string, string>(numPart, restPart);
    }

    //Cook'n Cooktime and Preptime fields sometimes have a leading ":" or "0:" before a number of minutes.
    [GeneratedRegex(@"
    ^                       # Anchor at the start of the string
    (?<ws>\s*)              # Match leading whitespace, group into ws
    (?:0?:)?                # Match optional leading ':' or '0:', but don't capture it
    (?<num>                 # Match a number that follows, group into num
        \d*\.\d*            #   Could be a decimal, like 3.14 or 25. or .5
        |                   #   OR
        \d+                 #   Could be an integer like 36
    )                       # End of num group
    \s*(?<rest>.*)          # Match rest of string, stripping leading whitespace, group into rest
    ", RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex MyRegex1();

    public static Tuple<string, string> ParseStringWithLeadingNumericNoFractions(string inString)
    {
        Regex pattern = MyRegex1();

        string numPart = "";
        string restPart = "";
        string convert = ConvertVulgarFractions(inString);

        var match = pattern.Match(convert);
        if (match.Success)
        {
            // Throw away group "ws" for now.
            numPart = match.Groups["num"].Value;
            restPart = match.Groups["rest"].Value;
        }
        return new Tuple<string, string>(numPart, restPart);
    }

    [GeneratedRegex(@"^(\d+)\s+(\d+)\/(\d+)$", RegexOptions.Compiled)]
    private static partial Regex MixedFracRegex();
    [GeneratedRegex(@"^(\d+)\/(\d+)$", RegexOptions.Compiled)]
    private static partial Regex FracRegex();

    private static readonly Regex MixedFractionRegex = MixedFracRegex();
    private static readonly Regex FractionRegex = FracRegex();

    public static float ParseFloat(string input)
    {
        input = input.Trim();

        // Check for mixed fractions
        if (MixedFractionRegex.IsMatch(input))
        {
            var match = MixedFractionRegex.Match(input);
            int wholePart = int.Parse(match.Groups[1].Value);
            int numerator = int.Parse(match.Groups[2].Value);
            int denominator = int.Parse(match.Groups[3].Value);
            return wholePart + (float)numerator / denominator;
        }

        // Check for simple fractions
        if (FractionRegex.IsMatch(input))
        {
            var match = FractionRegex.Match(input);
            int numerator = int.Parse(match.Groups[1].Value);
            int denominator = int.Parse(match.Groups[2].Value);
            return (float)numerator / denominator;
        }

        // Otherwise, try to parse it as a regular float
        if (float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out float result))
        {
            return result;
        }

        return 0f; // Nothing matches at all.
    }

    public static string ConvertVulgarFractions(string inString)
    {
        var stringBuilder = new StringBuilder(inString.Length);
        char prev = ' ';
        foreach (char c in inString)
        {
            // This handles a vulgar fraction directly next to its whole number.
            // "1½" needs a space pad character: "1 1/2". Don't use a pad if 
            // there's already whitespace or a dash in between, e.g. "1 ½" is "1 1/2"
            // and "1-½" is "1-1/2"
            string pad = ((Char.IsWhiteSpace(prev) || prev == '-') ? "" : " ");

            switch ((int)c)
            {
                case 0x00BC: stringBuilder.Append(pad + "1/4"); break;
                case 0x00BD: stringBuilder.Append(pad + "1/2"); break;
                case 0x00BE: stringBuilder.Append(pad + "3/4"); break;
                case 0x2150: stringBuilder.Append(pad + "1/7"); break;
                case 0x2151: stringBuilder.Append(pad + "1/9"); break;
                case 0x2152: stringBuilder.Append(pad + "1/10"); break;
                case 0x2153: stringBuilder.Append(pad + "1/3"); break;
                case 0x2154: stringBuilder.Append(pad + "2/3"); break;
                case 0x2155: stringBuilder.Append(pad + "1/5"); break;
                case 0x2156: stringBuilder.Append(pad + "2/5"); break;
                case 0x2157: stringBuilder.Append(pad + "3/5"); break;
                case 0x2158: stringBuilder.Append(pad + "4/5"); break;
                case 0x2159: stringBuilder.Append(pad + "1/6"); break;
                case 0x215A: stringBuilder.Append(pad + "5/6"); break;
                case 0x215B: stringBuilder.Append(pad + "1/8"); break;
                case 0x215C: stringBuilder.Append(pad + "3/8"); break;
                case 0x215D: stringBuilder.Append(pad + "5/8"); break;
                case 0x215E: stringBuilder.Append(pad + "7/8"); break;
                default: stringBuilder.Append(c); break;
            }
            prev = c;
        }
        return stringBuilder.ToString();
    }
}