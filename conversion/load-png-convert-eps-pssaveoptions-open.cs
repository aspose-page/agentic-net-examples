// Title: Load a PNG
// Description: Load a PNG, convert to EPS with PsSaveOptions, then open the EPS to add XMP metadata and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png, convert, metadata
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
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
        string inputPng = Path.Combine("data", "sample.png");
        string epsPath = "converted.eps";
        string epsWithXmpPath = "converted_with_xmp.eps";

        // Convert PNG to EPS
        PsDocument.SaveImageAsEps(inputPng, epsPath, new PsSaveOptions());

        // Open EPS and add XMP metadata
        using (FileStream inputStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(inputStream);
            XmpMetadata xmp = epsDoc.GetXmpMetadata();

            // Add metadata properties
            xmp.Add("dc:title", "Converted PNG");
            xmp.Add("dc:creator", "Aspose.Page Example");
            xmp.Add("xmp:CreateDate", DateTime.UtcNow.ToString("o"));

            using (FileStream outputStream = new FileStream(epsWithXmpPath, FileMode.Create, FileAccess.Write))
            {
                epsDoc.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {epsWithXmpPath}");
    }
}
