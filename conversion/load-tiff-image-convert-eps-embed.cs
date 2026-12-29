// Title: Load a TIFF image
// Description: Load a TIFF image, convert to EPS, embed XMP metadata, and save the EPS to an output stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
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
        string inputTiff = Path.Combine("data", "sample.tif");
        string intermediateEps = "intermediate.eps";
        string outputEps = "output.eps";

        // Convert TIFF to EPS
        var saveOptions = new PsSaveOptions();
        PsDocument.SaveImageAsEps(inputTiff, intermediateEps, saveOptions);

        // Load the generated EPS from a stream
        using (FileStream epsInputStream = new FileStream(intermediateEps, FileMode.Open, FileAccess.Read))
        {
            var document = new PsDocument(epsInputStream);

            // Get (or create) XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add some metadata entries
            xmp.Add("dc:creator", new XmpValue("MyCreator"));
            xmp.Add("xmp:CreateDate", new XmpValue(DateTime.UtcNow));
            xmp.Add("dc:title", new XmpValue("Sample TIFF to EPS"));

            // Save EPS with embedded metadata to output stream
            using (FileStream outStream = new FileStream(outputEps, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }
        }

        Console.WriteLine($"Saved {outputEps}");
    }
}
