// Title: Resize EPS to exact 300 points width
// Description: Resize EPS to exact 300 points width, adjust height proportionally, then write to proportional_width.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-23-4-release-notes/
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
        string outputPath = "proportional_width.eps";

        PsDocument document = new PsDocument(inputPath);
        Size originalSize = document.ExtractEpsSize();

        float originalWidth = originalSize.Width;
        float originalHeight = originalSize.Height;

        float newWidth = 300f;
        float newHeight = originalHeight * (newWidth / originalWidth);

        SizeF newSize = new SizeF(newWidth, newHeight);
        document.ResizeEps(outputPath, newSize, Units.Points);

        Console.WriteLine($"Saved {outputPath}");
    }
}
