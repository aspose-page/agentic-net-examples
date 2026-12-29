// Title: Resize EPS by specifying width in points
// Description: Resize EPS by specifying width in points and height as 80 percent of original, then save output.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-8-release-notes/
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
        string outputPath = "resized.eps";

        // Load the EPS document
        var psDoc = new PsDocument(inputPath);

        // Get original size (width and height in points)
        var originalSize = psDoc.ExtractEpsSize(); // returns Aspose.Page.Drawing.Size

        // Calculate new dimensions: width unchanged, height 80% of original
        float newWidth = originalSize.Width;
        float newHeight = originalSize.Height * 0.8f;

        // Resize the EPS and save to output file (using points as units)
        var newSize = new System.Drawing.SizeF(newWidth, newHeight);
        psDoc.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
