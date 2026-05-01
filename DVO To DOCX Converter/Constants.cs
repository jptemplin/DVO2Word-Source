using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace DVO_To_DOCX_Converter
{
    internal class FileConstants
    {
        internal const string UserGuideRes = "DVO2Word User Guide.pdf";
        internal const string SectionDefaultsRes = "SectionDefaults.json";
        internal const string SectionsTemplateRes = "SectionsTemplate.txt";
        internal const string StyleDefaultsRes = "StyleDefaults.docx";
        internal const string StylesTemplateRes = "StylesTemplate.docx";

        // Helper to resolve the resource name and handle potential nulls in one place
        private static string GetResourceFullName(Assembly assembly, string resourceName)
        {
            // Fixes CS8600 by allowing the name to be nullable during the search
            string? fullName = assembly.GetManifestResourceNames()
                .FirstOrDefault(name => name.EndsWith(resourceName));

            if (fullName == null)
            {
                throw new FileNotFoundException($"Embedded resource matching '{resourceName}' was not found. " +
                    "Check if the file's Build Action is set to 'Embedded Resource'.");
            }

            return fullName;
        }

        internal static string ReadResourceFileToString(string resourceName)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            string res = GetResourceFullName(assembly, resourceName);

            // Fixes CS8600/CS8602: stream can be null if resource is missing
            using Stream? stream = assembly.GetManifestResourceStream(res);
            if (stream == null) return string.Empty;

            using StreamReader reader = new(stream, Encoding.UTF8);
            return reader.ReadToEnd();
        }

        internal static void CopyResourceToFile(string resourceName, string filePath)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            string res = GetResourceFullName(assembly, resourceName);

            // Fixes CS8600/CS8602: ensures resourceStream is not null before copying
            using Stream? resourceStream = assembly.GetManifestResourceStream(res);
            if (resourceStream == null)
                throw new InvalidOperationException($"Could not load stream for resource: {res}");

            using FileStream fileStream = new(filePath, FileMode.Create);
            resourceStream.CopyTo(fileStream);
        }

        internal static Stream? CopyResourceToStream(string resourceName)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            // We use FirstOrDefault here to allow a safe null return if the resource name isn't found
            string? res = assembly.GetManifestResourceNames()
                .FirstOrDefault(name => name.EndsWith(resourceName));

            if (res == null) return null; // Fixes CS8603

            // Fixes CS8603: returns Stream? (nullable) to the caller
            return assembly.GetManifestResourceStream(res);
        }
    }
}