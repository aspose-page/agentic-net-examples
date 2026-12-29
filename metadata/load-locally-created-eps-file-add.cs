// Title: Load a locally created EPS file
// Description: Load a locally created EPS file, add a custom XMP property, and save the updated EPS file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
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
        string inputPath = "created.eps";
        string outputPath = "with-xmp.eps";

        // Create a simple EPS file
        var createOptions = new PsSaveOptions();
        var creator = new PsDocument(inputPath, createOptions);
        creator.OpenPage(500, 500);
        creator.ClosePage();
        creator.Save();

        // Load the EPS, add XMP metadata, and save
        using (var inStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            var document = new PsDocument(inStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Register a custom namespace and add a property
            xmp.RegisterNamespaceUri("custom", "http://example.com/custom");
            xmp.Add("custom:MyProp", new XmpValue("Hello World"));

            using (var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
