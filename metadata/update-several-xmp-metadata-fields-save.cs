// Title: Update several XMP metadata fields
// Description: Update several XMP metadata fields and save the EPS document with updated information.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output_updated.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Update simple values
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;

            // Update creator array (ensure it exists)
            if (xmp.Contains("dc:creator"))
                xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));
            else
                xmp.Add("dc:creator", new XmpValue("NewCreator"));

            // Update title array (ensure it exists)
            if (xmp.Contains("dc:title"))
                xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));
            else
                xmp.Add("dc:title", new XmpValue("NewTitle"));

            // Ensure the structure exists before setting named values
            if (!xmp.Contains("xmpTPg:MaxPageSize"))
                xmp.Add("xmpTPg:MaxPageSize", new XmpValue(string.Empty));

            // Change named value in the structure
            xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));
            // Add another named value to the same structure
            xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
