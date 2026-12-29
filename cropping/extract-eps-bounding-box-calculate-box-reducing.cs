// Title: Extract EPS bounding box
// Description: Extract EPS bounding box, calculate box reducing width by 15 points, and crop to produce narrower EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-10-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "cropped.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract the original bounding box [llx, lly, urx, ury]
        int[] bbox = document.ExtractEpsBoundingBox();

        if (bbox == null || bbox.Length != 4)
        {
            Console.WriteLine("Failed to extract bounding box.");
            return;
        }

        int llx = bbox[0];
        int lly = bbox[1];
        int urx = bbox[2];
        int ury = bbox[3];

        // Reduce width by 15 points (move the right side leftwards)
        int newUrx = urx - 15;
        if (newUrx <= llx)
        {
            Console.WriteLine("Cannot reduce width by 15 points; resulting width is non-positive.");
            return;
        }

        float[] newBox = new float[] { llx, lly, newUrx, ury };

        // Crop the EPS using the new bounding box
        document.CropEps(outputPath, newBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
