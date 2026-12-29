// Title: Initialize PsDocument
// Description: Initialize PsDocument, define bounding box isolating lower quarter of image, and crop to generate lower‑quarter EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, image, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "lower_quarter.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract the original bounding box
        int[] bbox = document.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]
        if (bbox == null || bbox.Length != 4)
            throw new InvalidOperationException("Failed to extract EPS bounding box.");

        int llx = bbox[0];
        int lly = bbox[1];
        int urx = bbox[2];
        int ury = bbox[3];

        // Compute lower quarter bounding box
        int height = ury - lly;
        float newUry = lly + height / 4f;

        float[] cropBox = new float[] { llx, lly, urx, newUry };

        // Crop and save the lower quarter EPS
        document.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
