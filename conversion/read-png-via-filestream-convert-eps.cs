// Title: Read a PNG via FileStream
// Description: Read a PNG via FileStream, convert to EPS, remove XMP metadata entry, and write the EPS to a file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png, convert, metadata
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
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
        string pngPath = "data/sample.png";
        string intermediateEps = "intermediate.eps";
        string finalEps = "output.eps";

        // Convert PNG to EPS using streams
        using (FileStream pngStream = new FileStream(pngPath, FileMode.Open, FileAccess.Read))
        using (FileStream epsStream = new FileStream(intermediateEps, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(pngStream, epsStream, new PsSaveOptions());
        }

        // Open the generated EPS, modify XMP metadata, and save to final file
        using (FileStream inEpsStream = new FileStream(intermediateEps, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(inEpsStream);
            XmpMetadata xmp = epsDoc.GetXmpMetadata();

            // Remove a metadata entry if it exists
            if (xmp.Contains("dc:creator"))
            {
                xmp.Remove("dc:creator");
            }

            using (FileStream outEpsStream = new FileStream(finalEps, FileMode.Create, FileAccess.Write))
            {
                epsDoc.Save(outEpsStream);
            }
        }

        Console.WriteLine($"Saved {finalEps}");
    }
}
