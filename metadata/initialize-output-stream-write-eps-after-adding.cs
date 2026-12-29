// Title: Initialize output stream
// Description: Initialize output stream, write EPS after adding array items and changing named values in XMP metadata.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xmp.eps");
        string outputPath = "output.eps";

        // Open input EPS stream
        var inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        var document = new PsDocument(inputStream);

        // Retrieve XMP metadata
        XmpMetadata xmp = document.GetXmpMetadata();

        // Add items to existing arrays
        xmp.AddArrayItem("dc:subject", new XmpValue("AddedSubject"));
        xmp.AddArrayItem("dc:creator", 0, new XmpValue("AddedCreator"));

        // Change existing named value and add a new one in a structure
        xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Centimeters"));
        xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

        // Save modified EPS while input stream remains open
        using (var outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            document.Save(outputStream);
        }

        // Close input stream
        inputStream.Close();

        Console.WriteLine($"Saved {outputPath}");
    }
}
