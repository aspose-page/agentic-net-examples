// Title: Resize EPS to 150 percent of original dimensions by calculating percentages
// Description: Resize EPS to 150 percent of original dimensions by calculating percentages, then save as resized_percent.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/
// Source: https://docs.aspose.com/page/net/working-with-ps/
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
        // Input EPS file
        string inputPath = "data/sample.eps";
        // Output EPS file
        string outputPath = "resized_percent.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract original size (width and height in points)
        var originalSize = document.ExtractEpsSize(); // Aspose.Page.Drawing.Size

        // Calculate 150% of original dimensions
        float newWidth = originalSize.Width * 1.5f;
        float newHeight = originalSize.Height * 1.5f;
        var newSize = new System.Drawing.SizeF(newWidth, newHeight);

        // Resize the EPS and save to the output file (using Points as units)
        document.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
