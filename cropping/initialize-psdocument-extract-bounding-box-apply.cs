// Title: Initialize PsDocument
// Description: Initialize PsDocument, extract bounding box, apply 30‑point inset on all sides, and crop to generate inset EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/working-with-ps/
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
        string outputPath = "inset_output.eps";

        try
        {
            // Open the existing EPS document
            PsDocument document = new PsDocument(inputPath);

            // Extract the original bounding box [llx, lly, urx, ury]
            int[] bbox = document.ExtractEpsBoundingBox();
            if (bbox == null || bbox.Length != 4)
                throw new InvalidOperationException("Failed to extract bounding box.");

            // Apply a 30-point inset on all sides
            float inset = 30f;
            float newLlx = bbox[0] + inset;
            float newLly = bbox[1] + inset;
            float newUrx = bbox[2] - inset;
            float newUry = bbox[3] - inset;

            // Ensure the new box is valid
            if (newLlx >= newUrx || newLly >= newUry)
                throw new InvalidOperationException("Inset is larger than the original bounding box.");

            // Crop the EPS using the new bounding box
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
