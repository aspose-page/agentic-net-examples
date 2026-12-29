// Title: With a FileStream
// Description: Load an EPS file with a FileStream, change its XMP metadata, and write the EPS to a FileStream.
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

        // Create an EPS from an image so it contains a place for XMP metadata
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS for reading
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            // Get (or create) XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify metadata
            DateTime now = DateTime.UtcNow;
            xmp["xmp:ModifyDate"] = now;                     // set modify date
            xmp.Add("dc:creator", new XmpValue("NewCreator")); // add creator
            xmp.Add("dc:title", new XmpValue("NewTitle"));     // add title

            // Save the EPS with updated metadata to a new file
            using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
