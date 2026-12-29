// Title: Load EPS
// Description: Load EPS, calculate new dimensions in inches based on 2x scaling, apply SizeF, and save result.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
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
        string outputPath = "scaled_output.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Get original size in points (1 point = 1/72 inch)
        Size originalSize = document.ExtractEpsSize();

        // Calculate new dimensions in inches with 2x scaling
        float newWidthInches = (originalSize.Width / 72f) * 2f;
        float newHeightInches = (originalSize.Height / 72f) * 2f;

        // Apply new size using SizeF and Units.Inches
        SizeF newSize = new SizeF(newWidthInches, newHeightInches);
        document.ResizeEps(outputPath, newSize, Units.Inches);

        Console.WriteLine($"Saved {outputPath}");
    }
}
