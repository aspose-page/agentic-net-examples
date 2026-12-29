// Title: Create default PsSaveOptions
// Description: Create default PsSaveOptions, open a BMP image, convert to EPS, embed XMP metadata, and save EPS to a path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputBmp = Path.Combine("data", "sample.bmp");
        string tempEps = "temp.eps";
        string finalEps = "output.eps";

        // Convert BMP to EPS with default options
        PsSaveOptions saveOptions = new PsSaveOptions();
        PsDocument.SaveImageAsEps(inputBmp, tempEps, saveOptions);

        // Open the generated EPS, add XMP metadata, and save to final path
        using (FileStream inputStream = new FileStream(tempEps, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(inputStream);
            XmpMetadata xmp = epsDoc.GetXmpMetadata();

            // Add some metadata entries
            xmp.Add("dc:title", new XmpValue("Converted BMP Image"));
            xmp.Add("dc:creator", new XmpValue("Aspose.Page Example"));
            xmp.Add("xmp:CreateDate", new XmpValue(DateTime.UtcNow));

            using (FileStream outputStream = new FileStream(finalEps, FileMode.Create, FileAccess.Write))
            {
                epsDoc.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {finalEps}");
    }
}
