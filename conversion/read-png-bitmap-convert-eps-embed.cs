// Title: Read a PNG into a Bitmap
// Description: Read a PNG into a Bitmap, convert to EPS, embed XMP metadata, and write EPS to a path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png, convert, metadata
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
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
        string inputPng = Path.Combine("data", "sample.png");
        string intermediateEps = "intermediate.eps";
        string finalEps = "output.eps";

        // Load PNG into Bitmap and convert to EPS
        using (Bitmap bitmap = new Bitmap(inputPng))
        {
            PsDocument.SaveImageAsEps(bitmap, intermediateEps, new PsSaveOptions());
        }

        // Open the EPS, add XMP metadata, and save to final file
        using (FileStream inStream = new FileStream(intermediateEps, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(inStream);
            XmpMetadata xmp = epsDoc.GetXmpMetadata();

            xmp.Add("dc:title", new XmpValue("Converted PNG Image"));
            xmp.Add("dc:creator", new XmpValue("Aspose.Page Example"));
            xmp.Add("xmp:CreateDate", DateTime.UtcNow);

            using (FileStream outStream = new FileStream(finalEps, FileMode.Create, FileAccess.Write))
            {
                epsDoc.Save(outStream);
            }
        }

        Console.WriteLine($"Saved {finalEps}");
    }
}
