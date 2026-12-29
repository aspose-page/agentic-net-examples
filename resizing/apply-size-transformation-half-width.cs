// Title: Apply size transformation to half its width
// Description: Load an EPS file, apply size transformation to half its width, and save the result.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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
        string outputPath = "scaled.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Get original size
        Size originalSize = document.ExtractEpsSize();

        // Create new size with half the width
        SizeF newSize = new SizeF(originalSize.Width / 2f, originalSize.Height);

        // Resize the EPS (using points as units)
        document.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
