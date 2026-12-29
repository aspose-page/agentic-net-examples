// Title: Scale EPS by three times original size using multiplicative factor
// Description: Scale EPS by three times original size using multiplicative factor, apply new SizeF, and output scaled_tripled.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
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
        string outputPath = "scaled_tripled.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract original size
        Size originalSize = document.ExtractEpsSize();

        // Calculate new size (3 times larger)
        SizeF newSize = new SizeF(originalSize.Width * 3f, originalSize.Height * 3f);

        // Resize and save to new file (using Points as units)
        document.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
