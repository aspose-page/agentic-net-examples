// Title: Initialize streams
// Description: Initialize streams, retrieve metadata, modify two simple values, then save EPS file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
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
        // Convert an existing image to EPS to ensure proper structure
        string imagePath = "data/sample.jpg";
        string tempEpsPath = "temp.eps";
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS file
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            // Retrieve XMP metadata (creates new if absent)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify two simple metadata values
            DateTime now = DateTime.UtcNow;
            xmp["xmp:ModifyDate"] = now;

            XmpValue creatorValue = new XmpValue("NewCreator");
            xmp.Add("dc:creator", creatorValue);

            // Save the EPS with updated metadata
            string outputPath = "output.eps";
            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
