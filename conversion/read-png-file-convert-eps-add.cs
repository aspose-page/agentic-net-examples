// Title: Read a PNG file
// Description: Read a PNG file, convert to EPS, add XMP metadata, and save the EPS using a file path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png, convert, metadata
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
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
        string pngPath = Path.Combine("data", "sample.png");
        string epsPath = "converted.eps";
        string epsWithXmpPath = "converted_with_xmp.eps";

        // Convert PNG to EPS
        PsDocument.SaveImageAsEps(pngPath, epsPath, new PsSaveOptions());

        // Open the generated EPS, add XMP metadata, and save to a new file
        using (FileStream inputStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(inputStream);
            XmpMetadata xmp = epsDoc.GetXmpMetadata();

            // Add a simple title property
            xmp.Add("dc:title", new XmpValue("Converted PNG to EPS"));

            using (FileStream outputStream = new FileStream(epsWithXmpPath, FileMode.Create, FileAccess.Write))
            {
                epsDoc.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {epsWithXmpPath}");
    }
}
