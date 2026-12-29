// Title: From stream
// Description: Create PsDocument from stream, modify XMP metadata by adding items and updating named values, save EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output_modified.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add an item to an existing array (dc:subject)
            if (xmp.Contains("dc:subject"))
            {
                xmp.AddArrayItem("dc:subject", new XmpValue("AddedSubject"));
            }
            else
            {
                // If the array does not exist, create it by adding the first item
                xmp.AddArrayItem("dc:subject", new XmpValue("AddedSubject"));
            }

            // Add a creator at the beginning of the dc:creator array
            if (xmp.Contains("dc:creator"))
            {
                xmp.AddArrayItem("dc:creator", 0, new XmpValue("NewCreator"));
            }
            else
            {
                xmp.AddArrayItem("dc:creator", new XmpValue("NewCreator"));
            }

            // Update a named value inside the xmpTPg:MaxPageSize structure
            if (xmp.Contains("xmpTPg:MaxPageSize"))
            {
                // Change existing named value
                xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));
                // Add a new named value
                xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));
            }

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
