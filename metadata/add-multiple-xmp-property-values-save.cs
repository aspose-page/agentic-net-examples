// Title: Add multiple XMP property values
// Description: Load an EPS file, add multiple XMP property values, and save the updated EPS document.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string imagePath = "data/sample.jpg";
        string tempEps = "temp.eps";
        string outputEps = "output_with_xmp.eps";

        // Convert an image to EPS to ensure the file has proper structure for XMP injection
        PsDocument.SaveImageAsEps(imagePath, tempEps, new PsSaveOptions());

        // Open the generated EPS file
        using (FileStream input = new FileStream(tempEps, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add multiple XMP properties
            xmp.Add("xmp:Intg1", new XmpValue(123));
            xmp.Add("xmp:Date1", new XmpValue(DateTime.UtcNow));
            xmp.Add("xmp:Double1", new XmpValue(45.67));
            xmp.Add("xmp:String1", new XmpValue("Hello World"));

            // Save the EPS with updated metadata
            using (FileStream output = new FileStream(outputEps, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {outputEps}");
    }
}
