// Title: Resize EPS to 100 percent using percentage method
// Description: Resize EPS to 100 percent using percentage method and save as original_size.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-9-release-notes/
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
        string outputPath = "original_size.eps";

        var document = new PsDocument(inputPath);
        document.ResizeEps(outputPath, new SizeF(100f, 100f), Units.Percents);
        Console.WriteLine($"Saved {outputPath}");
    }
}
