// Title: Initialize streams
// Description: Initialize streams, create PsDocument, retrieve metadata, add entries, then save updated EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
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
        string imagePath = "data/sample.png";
        string tempEpsPath = "temp_image.eps";
        string outputPath = "output_with_metadata.eps";

        // Convert an image to EPS to ensure a proper EPS structure
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS via a stream
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            // Retrieve (or create) XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add custom metadata entries
            xmp.Add("xmp:CustomString", new XmpValue("HelloWorld"));
            xmp.Add("xmp:CustomInt", new XmpValue(123));
            xmp.Add("xmp:CustomDate", new XmpValue(DateTime.UtcNow));

            // Save the EPS with updated metadata
            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        // Clean up temporary file
        if (File.Exists(tempEpsPath))
        {
            File.Delete(tempEpsPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
