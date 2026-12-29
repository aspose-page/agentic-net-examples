// Title: Extract EPS bounding box
// Description: Extract EPS bounding box, reduce height by 25 points, and crop to produce a shorter EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-10-release-notes/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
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
        string outputPath = "output_cropped.eps";

        // Open the EPS document
        PsDocument epsDoc = new PsDocument(inputPath);

        // Extract the original bounding box
        int[] bbox = epsDoc.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]

        if (bbox == null || bbox.Length != 4)
        {
            Console.WriteLine("Failed to extract bounding box.");
            return;
        }

        // Reduce height by 25 points (points are the unit used in EPS)
        // Keep lower-left unchanged, adjust upper-right Y
        float llx = bbox[0];
        float lly = bbox[1];
        float urx = bbox[2];
        float ury = bbox[3] - 25f; // reduce height

        // Ensure the new upper Y is not less than lower Y
        if (ury <= lly)
        {
            Console.WriteLine("Reduction would result in non-positive height.");
            return;
        }

        // Create crop box array
        float[] cropBox = new float[] { llx, lly, urx, ury };

        // Crop the EPS and save to output
        epsDoc.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
