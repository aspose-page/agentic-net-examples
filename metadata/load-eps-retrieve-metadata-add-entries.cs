// Title: Load EPS
// Description: Load EPS, retrieve metadata, add entries, modify values, and save EPS with updates.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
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
        // Paths
        string imagePath = "data/sample.png";
        string tempEpsPath = "temp_image.eps";
        string outputEpsPath = "output.eps";

        // Create an EPS from an image so we have a file that supports XMP metadata injection
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument psDoc = new PsDocument(inputStream);
            XmpMetadata xmp = psDoc.GetXmpMetadata();

            // Modify existing metadata
            DateTime now = DateTime.UtcNow;
            xmp["xmp:ModifyDate"] = new XmpValue(now);

            // Add new metadata entries
            xmp.Add("dc:creator", new XmpValue("NewCreator"));
            xmp.Add("xmp:CustomInt", new XmpValue(123));

            // Save the EPS with updated metadata
            using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                psDoc.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
