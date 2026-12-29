// Title: Crop a square region
// Description: Load an EPS file, crop a square region, then resize it, and save the final EPS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, crop, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string croppedPath = "cropped.eps";
        string outputPath = "final.eps";

        // Define a square crop box: left, bottom, right, top
        float left = 0f;
        float bottom = 0f;
        float right = 200f;
        float top = 200f;
        float[] cropBox = new float[] { left, bottom, right, top };

        // Load the original EPS and crop it
        var doc = new PsDocument(inputPath);
        doc.CropEps(croppedPath, cropBox);

        // Load the cropped EPS and resize it to a new square size
        var croppedDoc = new PsDocument(croppedPath);
        SizeF newSize = new SizeF(400f, 400f); // new width and height in points
        croppedDoc.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
