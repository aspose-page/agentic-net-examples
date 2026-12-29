// Title: Load EPS
// Description: Load EPS, extract dimensions, set new size in millimeters using SizeF, and save as mm_resized.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string outputPath = "mm_resized.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract original size (in points)
        Size originalSize = document.ExtractEpsSize();

        // Convert points to millimeters (1 point = 1/72 inch, 1 inch = 25.4 mm)
        float widthMm = originalSize.Width * 25.4f / 72f;
        float heightMm = originalSize.Height * 25.4f / 72f;

        // Set new size in millimeters
        SizeF newSize = new SizeF(widthMm, heightMm);
        document.ResizeEps(outputPath, newSize, Units.Millimeters);

        Console.WriteLine($"Saved {outputPath}");
    }
}
