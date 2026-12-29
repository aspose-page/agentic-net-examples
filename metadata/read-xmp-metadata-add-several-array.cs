// Title: Read XMP metadata
// Description: Read XMP metadata, add several array items, then write EPS file with updated metadata to disk.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        // Convert an existing image to EPS to ensure a proper EPS structure
        string imagePath = "data/sample.jpg";
        string intermediateEps = "temp.eps";
        PsDocument.SaveImageAsEps(imagePath, intermediateEps, new PsSaveOptions());

        // Open the EPS file for reading
        using (FileStream inputStream = new FileStream(intermediateEps, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            // Get (or create) XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add array items
            xmp.AddArrayItem("dc:title", new XmpValue("Added Title 1"));
            xmp.AddArrayItem("dc:title", new XmpValue("Added Title 2"));
            xmp.AddArrayItem("dc:creator", 0, new XmpValue("Added Creator 1"));
            xmp.AddArrayItem("dc:creator", new XmpValue("Added Creator 2"));

            // Save the EPS with updated metadata
            string outputPath = "output_with_xmp.eps";
            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
