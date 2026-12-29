// Title: Register a custom XML namespace in XMP metadata
// Description: Load an EPS file, register a custom XML namespace in XMP metadata, and save the EPS file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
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
        // Input image to create a base EPS that supports XMP metadata injection
        string imagePath = "data/sample.jpg";
        string tempEpsPath = "temp_image.eps";
        string outputEpsPath = "output_with_namespace.eps";

        // Create an EPS from the image
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS, modify its XMP metadata, and save
        using (FileStream inStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Register a custom XML namespace and add a property in that namespace
            xmp.RegisterNamespaceUri("tmp", "http://www.some.org/schema/tmp#");
            xmp.Add("tmp:newKey", new XmpValue("NewValue"));

            using (FileStream outStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
