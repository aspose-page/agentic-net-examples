// Title: Resize EPS using separate percentage values for width
// Description: Resize EPS using separate percentage values for width and height, then save as custom_percent.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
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
        string outputPath = "custom_percent.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Get original size
        Size originalSize = document.ExtractEpsSize();

        // Define percentage values for width and height
        float widthPercent = 150f;  // 150% of original width
        float heightPercent = 80f;  // 80% of original height

        // Calculate new size
        SizeF newSize = new SizeF(
            originalSize.Width * widthPercent / 100f,
            originalSize.Height * heightPercent / 100f);

        // Resize and save the EPS
        document.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
