// Title: Load a JPG image
// Description: Load a JPG image, convert to EPS, modify its XMP metadata, and save the EPS to a path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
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
        // Paths
        string jpgPath = "data/sample.jpg";
        string epsPath = "converted.eps";
        string epsWithXmpPath = "converted_with_xmp.eps";

        // Convert JPG to EPS
        PsSaveOptions saveOpts = new PsSaveOptions();
        PsDocument.SaveImageAsEps(jpgPath, epsPath, saveOpts);

        // Open the generated EPS, modify XMP metadata, and save to a new file
        using (FileStream inputStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(inputStream);
            XmpMetadata xmp = epsDoc.GetXmpMetadata();

            // Modify metadata
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;
            xmp.Add("dc:creator", new XmpValue("MyApp"));
            xmp.Add("dc:title", new XmpValue("Converted Image"));

            // Save EPS with updated metadata
            using (FileStream outputStream = new FileStream(epsWithXmpPath, FileMode.Create, FileAccess.Write))
            {
                epsDoc.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {epsWithXmpPath}");
    }
}
