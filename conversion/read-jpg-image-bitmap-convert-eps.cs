// Title: Read a JPG image into a Bitmap
// Description: Read a JPG image into a Bitmap, convert to EPS, embed XMP metadata, and write EPS to a path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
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
        string jpgPath = Path.Combine("data", "sample.jpg");
        string epsPath = "converted.eps";
        string epsWithXmpPath = "output_with_xmp.eps";

        // Load JPG into Bitmap
        Bitmap bitmap = new Bitmap(jpgPath);

        // Convert Bitmap to EPS
        PsDocument.SaveImageAsEps(bitmap, epsPath, new PsSaveOptions());

        // Open the generated EPS, add XMP metadata, and save to a new file
        using (FileStream inputStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(inputStream);
            XmpMetadata xmp = epsDoc.GetXmpMetadata();

            // Add simple XMP metadata
            xmp.Add("dc:title", new XmpValue("Converted image"));
            xmp.Add("dc:creator", new XmpValue("Aspose.Page Example"));
            xmp.Add("xmp:CreateDate", new XmpValue(DateTime.UtcNow));

            using (FileStream outputStream = new FileStream(epsWithXmpPath, FileMode.Create, FileAccess.Write))
            {
                epsDoc.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {epsWithXmpPath}");
    }
}
