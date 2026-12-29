// Title: Extract EPS size
// Description: Extract EPS size, increase dimensions by 10 percent, create SizeF, and save as increased_10pct.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-20-1-release-notes/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        // Input EPS file
        string inputPath = "data/sample.eps";
        // Output EPS file with increased size
        string outputPath = "increased_10pct.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract original size (in points)
        Size originalSize = document.ExtractEpsSize();

        // Increase dimensions by 10%
        float newWidth = originalSize.Width * 1.1f;
        float newHeight = originalSize.Height * 1.1f;
        SizeF newSize = new SizeF(newWidth, newHeight);

        // Resize and save to new EPS file (using Points as units)
        document.ResizeEps(outputPath, newSize, Aspose.Page.Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
