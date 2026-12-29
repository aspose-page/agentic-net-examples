// Title: Load a JPG image
// Description: Load a JPG image, convert to EPS, embed XMP metadata, and save the EPS to a different location.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg, convert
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
        try
        {
            // Input JPG image path
            string inputJpg = "data/sample.jpg";

            // Intermediate EPS path (generated from image)
            string intermediateEps = "temp.eps";

            // Final EPS path with XMP metadata
            string finalEps = "output.eps";

            // Convert JPG to EPS
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument.SaveImageAsEps(inputJpg, intermediateEps, saveOptions);

            // Load the generated EPS and add XMP metadata
            using (FileStream epsStream = new FileStream(intermediateEps, FileMode.Open, FileAccess.Read))
            {
                PsDocument epsDoc = new PsDocument(epsStream);
                XmpMetadata xmp = epsDoc.GetXmpMetadata();

                // Add metadata entries
                xmp.Add("dc:creator", new XmpValue("MyApp"));
                xmp.Add("dc:title", new XmpValue("Sample Image"));
                xmp.Add("xmp:CreateDate", new XmpValue(DateTime.UtcNow));

                // Save EPS with metadata to final location
                using (FileStream outStream = new FileStream(finalEps, FileMode.Create, FileAccess.Write))
                {
                    epsDoc.Save(outStream);
                }
            }

            Console.WriteLine($"Saved {finalEps}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
