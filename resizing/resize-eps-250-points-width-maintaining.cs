// Title: Resize EPS to 250 points width while maintaining original height using SizeF
// Description: Resize EPS to 250 points width while maintaining original height using SizeF, then save as width_fixed.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string outputPath = "width_fixed.eps";

        var document = new PsDocument(inputPath);
        Size originalSize = document.ExtractEpsSize();
        float originalHeight = originalSize.Height;

        SizeF newSize = new SizeF(250f, originalHeight);
        document.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
