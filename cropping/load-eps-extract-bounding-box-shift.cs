// Title: Load EPS
// Description: Load EPS, extract bounding box, shift 8 points right, and crop with shifted box to create EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-8-release-notes/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "shifted_cropped.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract the original bounding box: [llx, lly, urx, ury]
        int[] bbox = document.ExtractEpsBoundingBox();
        if (bbox == null || bbox.Length != 4)
            throw new InvalidOperationException("Failed to extract bounding box.");

        int llx = bbox[0];
        int lly = bbox[1];
        int urx = bbox[2];
        int ury = bbox[3];

        // Shift the bounding box 8 points to the right by moving the left edge.
        // This keeps the new box within the original bounds.
        float newLlX = llx + 8f;
        float[] cropBox = new float[] { newLlX, lly, urx, ury };

        // Crop the EPS using the shifted box and save the result
        document.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
