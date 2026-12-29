// Title: Scale EPS by a factor of two using original dimensions multiplication
// Description: Scale EPS by a factor of two using original dimensions multiplication, then save as doubled_size.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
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
        string outputPath = "doubled_size.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Get original size
        Size originalSize = document.ExtractEpsSize();

        // Calculate new size (double the dimensions)
        SizeF newSize = new SizeF(originalSize.Width * 2f, originalSize.Height * 2f);

        // Resize EPS (scales content)
        document.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
