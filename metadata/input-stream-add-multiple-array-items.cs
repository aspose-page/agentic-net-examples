// Title: From input stream
// Description: Create PsDocument from input stream, add multiple array items to XMP metadata, save modified EPS.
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
        // Paths
        string imagePath = "data/sample.jpg";
        string tempEpsPath = "temp_image.eps";
        string outputEpsPath = "output_with_xmp.eps";

        // Convert image to EPS (ensures proper EPS structure)
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS from a stream
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            // Get XMP metadata (creates one if missing)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add multiple items to array fields
            xmp.AddArrayItem("dc:title", new XmpValue("First Title"));
            xmp.AddArrayItem("dc:title", new XmpValue("Second Title"));
            xmp.AddArrayItem("dc:creator", 0, new XmpValue("Creator One"));
            xmp.AddArrayItem("dc:creator", 1, new XmpValue("Creator Two"));

            // Save modified EPS to output stream
            using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
