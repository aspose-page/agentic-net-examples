// Title: Load EPS
// Description: Load EPS, apply CropEps with bounding box removing 5 points from each edge, and save trimmed EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "trimmed.eps";

        var document = new PsDocument(inputPath);
        int[] bbox = document.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]

        if (bbox.Length != 4)
        {
            Console.WriteLine("Failed to read bounding box.");
            return;
        }

        float llx = bbox[0] + 5;
        float lly = bbox[1] + 5;
        float urx = bbox[2] - 5;
        float ury = bbox[3] - 5;

        Single[] newBox = new Single[] { llx, lly, urx, ury };
        document.CropEps(outputPath, newBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
