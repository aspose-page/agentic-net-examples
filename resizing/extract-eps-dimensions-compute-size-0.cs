// Title: Extract EPS dimensions
// Description: Extract EPS dimensions, compute new size as 0.75 of original in inches, apply SizeF, and save file.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-20-1-release-notes/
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
        string outputPath = "scaled.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract original size (points)
        Size originalSize = document.ExtractEpsSize();

        // Convert to inches (1 inch = 72 points)
        float widthInches = originalSize.Width / 72f;
        float heightInches = originalSize.Height / 72f;

        // Compute new size at 75% of original
        SizeF newSizeInInches = new SizeF(widthInches * 0.75f, heightInches * 0.75f);

        // Resize and save the EPS
        document.ResizeEps(outputPath, newSizeInInches, Units.Inches);

        Console.WriteLine($"Saved {outputPath}");
    }
}
