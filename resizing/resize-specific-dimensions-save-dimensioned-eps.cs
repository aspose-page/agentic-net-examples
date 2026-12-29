// Title: Resize it to specific dimensions
// Description: Load an EPS file, resize it to specific dimensions, and save the dimensioned EPS.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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

        // Desired dimensions in points (1 point = 1/72 inch)
        SizeF newSize = new SizeF(600f, 800f);

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Resize and save to a new EPS file
        document.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
