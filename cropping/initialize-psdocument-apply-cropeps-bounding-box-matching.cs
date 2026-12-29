// Title: Initialize PsDocument
// Description: Initialize PsDocument, apply CropEps with bounding box matching half original height, and save half‑height EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputImage = "data/sample.tif";
        string originalEps = "original.eps";
        string croppedEps = "cropped.eps";

        // Convert the sample image to an EPS file
        PsSaveOptions saveOptions = new PsSaveOptions();
        PsDocument.SaveImageAsEps(inputImage, originalEps, saveOptions);

        // Load the generated EPS document
        PsDocument document = new PsDocument(originalEps);

        // Get original size
        Size originalSize = document.ExtractEpsSize();

        // Define bounding box with half the original height
        float halfHeight = originalSize.Height / 2f;
        float[] bbox = new float[] { 0f, 0f, originalSize.Width, halfHeight };

        // Crop and save to new EPS file
        document.CropEps(croppedEps, bbox);

        Console.WriteLine($"Saved {croppedEps}");
    }
}
