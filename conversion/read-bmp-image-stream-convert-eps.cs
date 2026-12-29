// Title: Read a BMP image stream
// Description: Read a BMP image stream, convert to EPS, add XMP metadata, and write the EPS to a path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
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
        string bmpPath = "data/sample.bmp";
        string tempEpsPath = "temp.eps";
        string finalEpsPath = "output.eps";

        // Convert BMP stream to EPS and save to a temporary file
        using (FileStream bmpStream = new FileStream(bmpPath, FileMode.Open, FileAccess.Read))
        using (FileStream epsStream = new FileStream(tempEpsPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(bmpStream, epsStream, new PsSaveOptions());
        }

        // Open the temporary EPS, add XMP metadata, and save to final file
        using (FileStream inputEps = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument psDoc = new PsDocument(inputEps);
            XmpMetadata xmp = psDoc.GetXmpMetadata();
            xmp.Add("dc:title", new XmpValue("Converted BMP"));
            using (FileStream outputEps = new FileStream(finalEpsPath, FileMode.Create, FileAccess.Write))
            {
                psDoc.Save(outputEps);
            }
        }

        Console.WriteLine($"Saved {finalEpsPath}");
    }
}
