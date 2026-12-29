// Title: Apply size
// Description: Load an EPS file, apply size and bounds transformations sequentially, and save the EPS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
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
        // Input EPS file
        string inputPath = "data/sample.eps";

        // First transformation: resize EPS to new dimensions (e.g., 600x800 points)
        string resizedPath = "resized.eps";
        var doc = new PsDocument(inputPath);
        doc.ResizeEps(resizedPath, new SizeF(600f, 800f), Units.Points);

        // Second transformation: crop EPS using its bounding box
        var resizedDoc = new PsDocument(resizedPath);
        int[] bbox = resizedDoc.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]
        float[] cropBox = new float[] { bbox[0], bbox[1], bbox[2], bbox[3] };
        string outputPath = "output.eps";
        resizedDoc.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
