// Title: Crop it to portrait orientation
// Description: Load an EPS file, crop it to portrait orientation, and save the portrait EPS.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "portrait.eps";

        // Load the EPS document
        var document = new PsDocument(inputPath);

        // Extract the bounding box [llx, lly, urx, ury]
        int[] bbox = document.ExtractEpsBoundingBox();
        if (bbox == null || bbox.Length != 4)
            throw new InvalidOperationException("Unable to extract EPS bounding box.");

        int llx = bbox[0];
        int lly = bbox[1];
        int urx = bbox[2];
        int ury = bbox[3];

        int width = urx - llx;
        int height = ury - lly;

        // Determine portrait crop box
        float newLlX = llx;
        float newUrX = urx;

        if (width > height)
        {
            // Crop width to match height, centered horizontally
            float diff = width - height;
            newLlX = llx + diff / 2f;
            newUrX = newLlX + height;
        }

        float[] cropBox = new float[] { newLlX, lly, newUrX, ury };

        // Crop and save the portrait EPS
        document.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
