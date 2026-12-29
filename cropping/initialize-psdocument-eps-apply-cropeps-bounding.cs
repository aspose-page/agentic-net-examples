// Title: Initialize PsDocument with EPS
// Description: Initialize PsDocument with EPS, apply CropEps using a bounding box matching original dimensions, and save unchanged EPS.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Paths
        string imagePath = Path.Combine("data", "sample.png");
        string epsPath = "input.eps";
        string outputPath = "output.eps";

        // Create an EPS file from a sample image
        var saveOptions = new PsSaveOptions();
        saveOptions.SaveFormat = PsSaveFormat.EPS;
        PsDocument.SaveImageAsEps(imagePath, epsPath, saveOptions);

        // Load the EPS document
        var document = new PsDocument(epsPath);

        // Get the original bounding box
        int[] bbox = document.ExtractEpsBoundingBox();
        float[] bboxF = new float[bbox.Length];
        for (int i = 0; i < bbox.Length; i++)
        {
            bboxF[i] = bbox[i];
        }

        // Apply CropEps with the same bounding box (no actual change) and save to output
        document.CropEps(outputPath, bboxF);

        Console.WriteLine($"Saved {outputPath}");
    }
}
