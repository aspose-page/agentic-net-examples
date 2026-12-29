// Title: Open a JPG file
// Description: Open a JPG file, convert to EPS, then reopen the EPS to edit its XMP metadata and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, jpg, convert, metadata
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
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
        string jpgPath = "data/sample.jpg";
        string epsPath = "converted.eps";
        string epsWithXmpPath = "with-xmp.eps";

        // Convert JPG to EPS
        PsDocument.SaveImageAsEps(jpgPath, epsPath, new PsSaveOptions());

        // Open the EPS, edit XMP metadata, and save to a new file
        using (FileStream input = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(input);
            XmpMetadata xmp = epsDoc.GetXmpMetadata();

            // Modify metadata
            xmp["dc:title"] = new XmpValue("Converted image");
            xmp["dc:creator"] = new XmpValue("MyApp");

            using (FileStream output = new FileStream(epsWithXmpPath, FileMode.Create, FileAccess.Write))
            {
                epsDoc.Save(output);
            }
        }

        Console.WriteLine($"Saved {epsWithXmpPath}");
    }
}
