// Title: Crop central region
// Description: Load an EPS file, crop central region, edit XMP metadata, and save final EPS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, metadata, xmp, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xmp.eps");
        string outputPath = "output_cropped.eps";

        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);
        try
        {
            // Edit XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Change title
            xmp["dc:title"] = new XmpValue("Cropped EPS");

            // Add description if not present
            if (!xmp.Contains("dc:description"))
                xmp.Add("dc:description", new XmpValue("Cropped and metadata edited"));

            // Change named value inside existing structure
            xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));

            // Register a custom namespace and add a field
            xmp.RegisterNamespaceUri("ex", "http://example.com/ns/1.0/");
            xmp.Add("ex:Reviewer", new XmpValue("QA"));

            // Determine central crop box
            Size epsSize = document.ExtractEpsSize();
            float left = epsSize.Width * 0.25f;
            float bottom = epsSize.Height * 0.25f;
            float right = epsSize.Width * 0.75f;
            float top = epsSize.Height * 0.75f;
            Single[] cropBox = new Single[] { left, bottom, right, top };

            // Crop and save
            document.CropEps(outputPath, cropBox);
        }
        finally
        {
            inputStream.Close();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
