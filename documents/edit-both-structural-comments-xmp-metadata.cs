// Title: Edit both structural comments
// Description: Load an EPS file, edit both structural comments and XMP metadata, then save the EPS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, metadata, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Text;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Input EPS file (provided in the data folder)
        string inputPath = "data/sample.eps";
        // Output EPS file
        string outputPath = "edited_output.eps";

        // New values for structural comments
        string newTitle = "Edited EPS Title";
        string newCreator = "Edited EPS Creator";

        // Read all lines, modify structural comments
        string[] lines = File.ReadAllLines(inputPath);
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("%%Title:", StringComparison.OrdinalIgnoreCase))
                lines[i] = $"%%Title: {newTitle}";
            else if (lines[i].StartsWith("%%Creator:", StringComparison.OrdinalIgnoreCase))
                lines[i] = $"%%Creator: {newCreator}";
        }

        // Create a memory stream with the modified EPS content
        string modifiedContent = string.Join("\n", lines);
        byte[] bytes = Encoding.ASCII.GetBytes(modifiedContent);
        using (var modifiedStream = new MemoryStream(bytes))
        {
            // Load the EPS document from the modified stream
            var document = new PsDocument(modifiedStream);

            // Edit XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Update title and creator in XMP (these keys usually exist after GetXmpMetadata)
            if (xmp.Contains("dc:title"))
                xmp["dc:title"] = new XmpValue(newTitle);
            else
                xmp.Add("dc:title", new XmpValue(newTitle));

            if (xmp.Contains("dc:creator"))
                xmp["dc:creator"] = new XmpValue(newCreator);
            else
                xmp.Add("dc:creator", new XmpValue(newCreator));

            // Add a custom namespace and a custom field as an example
            const string customPrefix = "ex";
            const string customNs = "http://example.com/ns/1.0/";
            if (!xmp.NamespaceManager.HasNamespace(customPrefix))
                xmp.RegisterNamespaceUri(customPrefix, customNs);
            xmp.Add($"{customPrefix}:ReviewedBy", new XmpValue("QA Engineer"));

            // Save the edited EPS to a new file
            using (var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
