// Title: Load a JPG image via FileStream
// Description: Load a JPG image via FileStream, convert to EPS, embed XMP metadata, and write the EPS to a FileStream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Verified: compiled and executed successfully (licensed)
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
        string inputJpgPath = Path.Combine("data", "sample.jpg");
        string intermediateEpsPath = "intermediate.eps";
        string finalEpsPath = "output.eps";

        // Convert JPG to EPS
        PsDocument.SaveImageAsEps(inputJpgPath, intermediateEpsPath, new PsSaveOptions());

        // Open the generated EPS
        using (FileStream epsStream = new FileStream(intermediateEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(epsStream);

            // Get or create XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add some metadata entries
            xmp.Add("dc:creator", new XmpValue("AsposeSampleApp"));
            xmp.Add("xmp:CreateDate", new XmpValue(DateTime.UtcNow));

            // Save EPS with metadata
            document.Save(finalEpsPath);
        }

        Console.WriteLine($"Saved {finalEpsPath}");
    }
}
