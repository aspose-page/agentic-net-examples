// Title: Define bounding box isolating left third of EPS image
// Description: Define bounding box isolating left third of EPS image and crop to generate left‑third EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, image, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "left_third.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract the original bounding box [llx, lly, urx, ury]
        int[] bbox = document.ExtractEpsBoundingBox();
        if (bbox == null || bbox.Length != 4)
        {
            Console.WriteLine("Failed to extract bounding box.");
            return;
        }

        float llx = bbox[0];
        float lly = bbox[1];
        float urx = bbox[2];
        float ury = bbox[3];

        // Compute left third of the width
        float width = urx - llx;
        float third = width / 3f;
        float newUrx = llx + third;

        // Define crop box for the left third
        float[] cropBox = new float[] { llx, lly, newUrx, ury };

        // Crop and save the new EPS file
        document.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
