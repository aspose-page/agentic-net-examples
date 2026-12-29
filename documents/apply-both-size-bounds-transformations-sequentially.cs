// Title: Apply both size
// Description: Load an EPS file, apply both size and bounds transformations sequentially, and save.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string resizedPath = "resized.eps";
        string outputPath = "transformed.eps";

        // Resize EPS to 500x500 points
        var resizeDoc = new PsDocument(inputPath);
        resizeDoc.ResizeEps(resizedPath, new SizeF(500, 500), Units.Points);

        // Crop the resized EPS to a 200x200 region starting at (0,0)
        var cropDoc = new PsDocument(resizedPath);
        float[] cropBox = new float[] { 0f, 0f, 200f, 200f };
        cropDoc.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
