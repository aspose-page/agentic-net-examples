// Title: Load an EPS stream
// Description: Load an EPS stream, update its XMP metadata entries, and write the updated EPS to a new stream.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output.eps";

        // Open input EPS stream
        var inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        var document = new PsDocument(inputStream);

        // Get XMP metadata (creates one if missing)
        XmpMetadata xmp = document.GetXmpMetadata();

        // Update simple values
        xmp["xmp:ModifyDate"] = DateTime.UtcNow;

        // Add creator if not present
        if (!xmp.Contains("dc:creator"))
        {
            xmp.Add("dc:creator", new XmpValue("NewCreator"));
        }

        // Change title (replace or add)
        if (xmp.Contains("dc:title"))
        {
            // dc:title may be an array; replace first item
            xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));
        }
        else
        {
            xmp.Add("dc:title", new XmpValue("NewTitle"));
        }

        // Add a subject array item
        if (!xmp.Contains("dc:subject"))
        {
            xmp.Add("dc:subject", new XmpValue("metadata"));
        }
        else
        {
            xmp.AddArrayItem("dc:subject", new XmpValue("metadata"));
        }

        // Change a named value inside a structure
        xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));

        // Save to output stream while input remains open
        using (var outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            document.Save(outputStream);
        }

        // Close input stream
        inputStream.Close();

        Console.WriteLine($"Saved {outputPath}");
    }
}
