// Title: Define bounding box covering top half of EPS image
// Description: Define bounding box covering top half of EPS image and crop to generate top‑half EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, image, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "top_half.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract the original bounding box
        int[] bbox = document.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]

        if (bbox == null || bbox.Length != 4)
        {
            throw new InvalidOperationException("Failed to extract EPS bounding box.");
        }

        // Calculate the middle Y coordinate
        float midY = (bbox[1] + bbox[3]) / 2f;

        // Define crop box for the top half: keep left/right, use midY as lower bound
        Single[] cropBox = new Single[] { bbox[0], midY, bbox[2], bbox[3] };

        // Crop the EPS and save the result
        document.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
