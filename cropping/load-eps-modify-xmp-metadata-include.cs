// Title: Load EPS
// Description: Load EPS, modify its XMP metadata to include a custom title, then crop using a predefined bounding box.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, metadata, xmp, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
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
        // Input EPS file
        string inputPath = Path.Combine("data", "sample.eps");
        // Output EPS after metadata change and cropping
        string outputPath = "output_cropped.eps";

        // Load EPS document
        PsDocument document = new PsDocument(inputPath);

        // Modify XMP metadata: set a custom title
        XmpMetadata xmp = document.GetXmpMetadata();
        xmp["dc:title"] = new XmpValue("Custom Title");

        // Save intermediate EPS with updated metadata (optional step)
        // Here we directly proceed to cropping; the metadata is already in the document.

        // Get existing bounding box
        int[] bbox = document.ExtractEpsBoundingBox();
        if (bbox == null || bbox.Length < 4)
            throw new InvalidOperationException("Unable to extract EPS bounding box.");

        // Define a crop box that is 10% inset from each side
        float llx = bbox[0] + (bbox[2] - bbox[0]) * 0.1f;
        float lly = bbox[1] + (bbox[3] - bbox[1]) * 0.1f;
        float urx = bbox[2] - (bbox[2] - bbox[0]) * 0.1f;
        float ury = bbox[3] - (bbox[3] - bbox[1]) * 0.1f;
        float[] cropBox = new float[] { llx, lly, urx, ury };

        // Crop the EPS and save to output file
        document.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
