// Title: Initialize input stream
// Description: Initialize input stream, create PsDocument, add array items to XMP metadata, save EPS to output stream.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        // Paths
        string imagePath = Path.Combine("data", "sample.jpg");
        string tempEpsPath = "temp_image.eps";
        string outputEpsPath = "output_with_array_items.eps";

        // Convert image to EPS to ensure proper structure for XMP injection
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS for reading
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            // Create PsDocument from input stream
            PsDocument document = new PsDocument(inputStream);

            // Get XMP metadata (creates new if absent)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add array items
            xmp.AddArrayItem("dc:title", new XmpValue("NewTitle"));
            xmp.AddArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Save EPS with updated metadata
            using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
