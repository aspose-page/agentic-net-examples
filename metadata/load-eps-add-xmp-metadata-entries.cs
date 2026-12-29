// Title: Load EPS
// Description: Load EPS, add new XMP metadata entries, modify simple values, and save EPS with changes.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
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
        string inputImage = "data/sample.jpg";
        string intermediateEps = "temp.eps";
        string outputEps = "output.eps";

        // Convert image to EPS to ensure proper structure for metadata injection
        PsDocument.SaveImageAsEps(inputImage, intermediateEps, new PsSaveOptions());

        // Open the generated EPS
        using (FileStream inStream = new FileStream(intermediateEps, FileMode.Open, FileAccess.Read))
        {
            PsDocument psDoc = new PsDocument(inStream);
            XmpMetadata xmp = psDoc.GetXmpMetadata();

            // Modify existing simple value
            DateTime now = DateTime.UtcNow;
            xmp["xmp:ModifyDate"] = now;

            // Add new properties
            xmp.Add("dc:creator", new XmpValue("NewCreator"));
            xmp.Add("dc:title", new XmpValue("NewTitle"));
            xmp.Add("xmp:Intg1", new XmpValue(123));

            // Save EPS with updated metadata
            using (FileStream outStream = new FileStream(outputEps, FileMode.Create, FileAccess.Write))
            {
                psDoc.Save(outStream);
            }
        }

        Console.WriteLine($"Saved {outputEps}");
    }
}
