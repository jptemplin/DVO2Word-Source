using System.Globalization;

namespace ExportWriters
{
    public partial class FileWriters
    {
        private static string FormatTime(int minutes)
        {
            // Format minutes into the form "xxx hours xxx minutes"
            // using correct "hour" vs "hours and "minute" vs "minutes"
            string outStr = "";

            int hours = minutes / 60;
            int fracMinutes = minutes % 60;

            if (hours > 0) outStr += hours.ToString(CultureInfo.InvariantCulture) + " hour";
            if (hours > 1) outStr += "s";

            if ((hours >= 1) && (fracMinutes > 0)) outStr += " and ";
            if (fracMinutes > 0) outStr += fracMinutes.ToString(CultureInfo.InvariantCulture) + " minute";
            if (fracMinutes > 1) outStr += "s";

            return outStr;
        }

        //private static string FormatMCTime(int minutes)
        //{
        //    // Format minutes into the form "hh:mm"
        //    // This is the format MasterCook expects in MX2 files.
        //    int hours = minutes / 60;
        //    int fracMinutes = minutes % 60;
        //    string outStr = hours.ToString(CultureInfo.InvariantCulture) + ":" 
        //        + fracMinutes.ToString("00", CultureInfo.InvariantCulture);
        //    return outStr;
        //}
    }
}
