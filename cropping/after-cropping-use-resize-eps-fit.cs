// Title: After cropping
// Description: After cropping, use Resize EPS to fit the output into a 500‑pixel width canvas and save the EPS.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string croppedPath = "cropped.eps";
        string outputPath = "resized.eps";

        // Crop the EPS (example crop box)
        float[] cropBox = new float[] { 0f, 0f, 200f, 200f };
        var cropDoc = new PsDocument(inputPath);
        cropDoc.CropEps(croppedPath, cropBox);

        // Open the cropped EPS
        var doc = new PsDocument(croppedPath);

        // Get original bounding box to preserve aspect ratio
        int[] bbox = doc.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]
        int originalWidth = bbox[2] - bbox[0];
        int originalHeight = bbox[3] - bbox[1];

        // Desired width in points (treated as pixels)
        float targetWidth = 500f;
        float scale = targetWidth / originalWidth;
        float targetHeight = originalHeight * scale;

        // Resize to fit the 500‑pixel width canvas
        var newSize = new SizeF(targetWidth, targetHeight);
        doc.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
