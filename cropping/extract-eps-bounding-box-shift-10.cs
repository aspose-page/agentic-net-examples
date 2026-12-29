// Title: Extract EPS bounding box
// Description: Extract EPS bounding box, shift 10 points upward, and crop with shifted box to create new EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Verified: compiled and executed successfully (evaluation)
using System;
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

        // Extract the original bounding box [llx, lly, urx, ury]
        int[] bbox = document.ExtractEpsBoundingBox();
        float llx = bbox[0];
        float lly = bbox[1];
        float urx = bbox[2];
        float ury = bbox[3];

        // Shift the box 10 points upward, keeping the top edge unchanged
        float shift = 10f;
        float newLly = lly + shift;
        // Ensure the new lower-left Y does not exceed the original upper-right Y
        if (newLly >= ury)
        {
            newLly = lly; // fallback to original if shift is too large
        }

        float[] cropBox = new float[] { llx, newLly, urx, ury };

        // Crop the EPS with the shifted box and save
        document.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
