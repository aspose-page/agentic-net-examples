// Title: Define bounding box with 20% margin reduction from original
// Description: Define bounding box with 20% margin reduction from original, then crop EPS to produce reduced‑margin EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-10-release-notes/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-22-4-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        string outputPath = "reduced_margin.eps";

        try
        {
            // Load the EPS document
            var document = new PsDocument(inputPath);

            // Extract original bounding box: [llx, lly, urx, ury]
            int[] originalBox = document.ExtractEpsBoundingBox();
            if (originalBox == null || originalBox.Length != 4)
                throw new InvalidOperationException("Failed to extract bounding box.");

            float llx = originalBox[0];
            float lly = originalBox[1];
            float urx = originalBox[2];
            float ury = originalBox[3];

            float width = urx - llx;
            float height = ury - lly;

            // Reduce margins by 20%
            float marginX = width * 0.20f;
            float marginY = height * 0.20f;

            float newLlx = llx + marginX;
            float newLly = lly + marginY;
            float newUrx = urx - marginX;
            float newUry = ury - marginY;

            // Crop the EPS with the new bounding box
            document.CropEps(outputPath, new float[] { newLlx, newLly, newUrx, newUry });

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
