// Title: Extract EPS bounding box
// Description: Extract EPS bounding box, create tighter box with 10‑point insets, and crop to produce tighter EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-10-release-notes/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "tighter.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract the original bounding box [llx, lly, urx, ury]
        int[] originalBox = document.ExtractEpsBoundingBox();

        // Create a tighter box inset by 10 points on each side
        float[] tighterBox = new float[4];
        tighterBox[0] = originalBox[0] + 10f; // llx
        tighterBox[1] = originalBox[1] + 10f; // lly
        tighterBox[2] = originalBox[2] - 10f; // urx
        tighterBox[3] = originalBox[3] - 10f; // ury

        // Crop the EPS to the new bounding box and save
        document.CropEps(outputPath, tighterBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
