// Title: Apply size transformation to increase height
// Description: Load an EPS file, apply size transformation to increase height, and save the taller EPS.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-20-1-release-notes/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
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
        string outputPath = "taller.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Get current size
        Size currentSize = document.ExtractEpsSize();

        // Increase height by 100 points
        float newHeight = currentSize.Height + 100f;
        SizeF newSize = new SizeF(currentSize.Width, newHeight);

        // Resize the EPS and save to a new file
        document.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
