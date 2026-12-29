// Title: Load EPS
// Description: Load EPS, define bounding box isolating central graphic element, and crop to produce centered EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-10-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Input EPS file (central graphic element is assumed to be within the original bounding box)
        string inputPath = "data/sample.eps";
        // Output cropped EPS file
        string outputPath = "cropped_centered.eps";

        // Load the EPS document
        var psDoc = new PsDocument(inputPath);

        // Extract the original bounding box [llx, lly, urx, ury]
        int[] originalBox = psDoc.ExtractEpsBoundingBox();
        if (originalBox == null || originalBox.Length != 4)
            throw new InvalidOperationException("Failed to extract EPS bounding box.");

        // Compute a centered crop box that isolates the central part of the graphic.
        // Here we shrink the original box by 25% on each side (i.e., keep the central 50% area).
        float llx = originalBox[0];
        float lly = originalBox[1];
        float urx = originalBox[2];
        float ury = originalBox[3];

        float width = urx - llx;
        float height = ury - lly;

        float marginX = width * 0.25f;
        float marginY = height * 0.25f;

        float[] cropBox = new float[]
        {
            llx + marginX,      // new lower‑left X
            lly + marginY,      // new lower‑left Y
            urx - marginX,      // new upper‑right X
            ury - marginY       // new upper‑right Y
        };

        // Crop the EPS and save the result
        psDoc.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
