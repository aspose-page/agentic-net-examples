// Title: Extract EPS size
// Description: Extract EPS size, convert dimensions to points, increase width by 50 points, keep height unchanged, then save.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-20-1-release-notes/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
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
        string outputPath = "output.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract current size (in points)
        Size originalSize = document.ExtractEpsSize();
        float originalWidth = originalSize.Width;
        float originalHeight = originalSize.Height;

        // Increase width by 50 points
        float newWidth = originalWidth + 50f;
        SizeF newSize = new SizeF(newWidth, originalHeight);

        // Resize and save the EPS
        document.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
