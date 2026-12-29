// Title: Extract EPS dimensions
// Description: Extract EPS dimensions, compute 120 percent scaling, apply new SizeF, and save as scaled_120.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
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
        string outputPath = "scaled_120.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract original size
        Size originalSize = document.ExtractEpsSize();

        // Compute 120% scaling
        SizeF newSize = new SizeF(
            (float)(originalSize.Width * 1.2),
            (float)(originalSize.Height * 1.2));

        // Resize and save to new EPS file (using Points as units)
        document.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
