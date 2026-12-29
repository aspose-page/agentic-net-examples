// Title: Load a PNG image
// Description: Load a PNG image, convert to EPS, embed XMP metadata, and save the EPS to a different location.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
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
        string inputPng = Path.Combine("data", "sample.png");
        string tempEps = "temp.eps";
        string finalEps = "output_with_xmp.eps";

        // Convert PNG to EPS
        PsSaveOptions saveOptions = new PsSaveOptions();
        PsDocument.SaveImageAsEps(inputPng, tempEps, saveOptions);

        // Open the generated EPS, add XMP metadata, and save to a new file
        using (FileStream inStream = new FileStream(tempEps, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(inStream);
            XmpMetadata xmp = epsDoc.GetXmpMetadata();

            // Add or modify metadata entries
            xmp.Add("dc:title", new XmpValue("Converted PNG"));
            xmp["xmp:CreatorTool"] = "Aspose.Page";

            using (FileStream outStream = new FileStream(finalEps, FileMode.Create, FileAccess.Write))
            {
                epsDoc.Save(outStream);
            }
        }

        Console.WriteLine($"Saved {finalEps}");
    }
}
