// Title: Retrieve XMP metadata
// Description: Create PsDocument, retrieve XMP metadata, modify a value, add an XML namespace, then save EPS with new schema.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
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
        string inputImage = "data/sample.jpg";
        string tempEps = "temp.eps";
        string outputEps = "output.eps";

        // Convert image to EPS
        PsDocument.SaveImageAsEps(inputImage, tempEps, new PsSaveOptions());

        // Open the generated EPS
        using (FileStream inStream = new FileStream(tempEps, FileMode.Open, FileAccess.Read))
        {
            PsDocument doc = new PsDocument(inStream);

            // Get XMP metadata (creates if missing)
            XmpMetadata xmp = doc.GetXmpMetadata();

            // Modify a simple value
            xmp["dc:title"] = new XmpValue("Modified Title");

            // Add new XML namespace
            xmp.RegisterNamespaceUri("tmp", "http://www.some.org/schema/tmp#");

            // Add a property in the new namespace
            xmp.Add("tmp:newKey", new XmpValue("NewValue"));

            // Save to output EPS
            using (FileStream outStream = new FileStream(outputEps, FileMode.Create, FileAccess.Write))
            {
                doc.Save(outStream);
            }
        }

        Console.WriteLine($"Saved {outputEps}");
    }
}
