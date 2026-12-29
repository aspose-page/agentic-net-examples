// Title: Define a bounding box trimming 15 points from each side
// Description: Define a bounding box trimming 15 points from each side and apply CropEps to create cropped EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        string outputPath = "cropped.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract the original bounding box
        int[] originalBox = document.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]

        if (originalBox == null || originalBox.Length != 4)
        {
            throw new InvalidOperationException("Failed to extract EPS bounding box.");
        }

        // Trim 15 points from each side
        float[] cropBox = new float[4];
        cropBox[0] = originalBox[0] + 15f; // llx
        cropBox[1] = originalBox[1] + 15f; // lly
        cropBox[2] = originalBox[2] - 15f; // urx
        cropBox[3] = originalBox[3] - 15f; // ury

        // Apply cropping and save the new EPS file
        document.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
