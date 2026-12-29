// Title: Resize it to double its size
// Description: Load an EPS file, resize it to double its size, and save the resized EPS.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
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
        string outputPath = "resized.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Get original size
        Size originalSize = document.ExtractEpsSize();

        // Calculate new size (double)
        SizeF newSize = new SizeF(originalSize.Width * 2f, originalSize.Height * 2f);

        // Resize and save to a new EPS file
        document.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
