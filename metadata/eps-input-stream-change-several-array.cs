// Title: From EPS input stream
// Description: Create PsDocument from EPS input stream, change several array items in XMP metadata, then save EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Convert an existing image to EPS to ensure proper metadata placeholders
        string imagePath = "data/sample.jpg";
        string tempEpsPath = "temp_image.eps";
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS for reading
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            // Obtain XMP metadata (creates one if missing)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Ensure the arrays exist by adding initial items
            xmp.AddArrayItem("dc:title", new XmpValue("OriginalTitle"));
            xmp.AddArrayItem("dc:creator", new XmpValue("OriginalCreator"));

            // Change array items at index 0
            xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));
            xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Save the EPS with modified metadata
            string outputPath = "output_modified.eps";
            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
