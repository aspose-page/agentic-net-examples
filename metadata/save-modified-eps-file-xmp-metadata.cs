// Title: Save the modified EPS file with new XMP metadata to disk locally
// Description: Save the modified EPS file with new XMP metadata to disk locally.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputImagePath = "data/sample.jpg";
        string tempEpsPath = "temp.eps";
        string outputEpsPath = "output_with_xmp.eps";

        // Convert image to EPS (ensures proper EPS structure for XMP injection)
        using (var bitmap = new Bitmap(inputImagePath))
        {
            PsDocument.SaveImageAsEps(bitmap, tempEpsPath, new PsSaveOptions());
        }

        // Open the generated EPS, modify its XMP metadata, and save to a new file
        using (var inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            var document = new PsDocument(inputStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add or modify metadata entries
            xmp.Add("dc:creator", new XmpValue("MyCreator"));
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;
            xmp.Add("dc:title", new XmpValue("Sample EPS with XMP"));

            // Save the EPS with updated metadata
            using (var outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
