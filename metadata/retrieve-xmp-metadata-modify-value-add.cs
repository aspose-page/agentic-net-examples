// Title: Retrieve XMP metadata
// Description: Create PsDocument, retrieve XMP metadata, modify a value, add a named value, then save EPS with combined updates.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using System.Drawing;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output.eps";

        // Open input EPS stream
        var inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        var document = new PsDocument(inputStream);

        // Retrieve XMP metadata
        XmpMetadata xmp = document.GetXmpMetadata();

        // Modify an existing named value
        xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));

        // Add a new named value to the same structure
        xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

        // Save EPS with updated metadata while input stream remains open
        using (var outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            document.Save(outputStream);
        }

        // Close the input stream
        inputStream.Close();

        Console.WriteLine($"Saved {outputPath}");
    }
}
