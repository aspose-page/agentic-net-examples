// Title: Initialize a PsDocument with the EPS file
// Description: Initialize a PsDocument with the EPS file, extract its bounding box, and crop to produce a new EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "cropped.eps";

        // Initialize PsDocument from the EPS file
        PsDocument document = new PsDocument(inputPath);

        // Extract the bounding box (llx, lly, urx, ury)
        int[] bbox = document.ExtractEpsBoundingBox();

        // Convert to float array required by CropEps
        float[] cropBox = new float[bbox.Length];
        for (int i = 0; i < bbox.Length; i++)
        {
            cropBox[i] = bbox[i];
        }

        // Crop the EPS using the extracted bounding box
        document.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
