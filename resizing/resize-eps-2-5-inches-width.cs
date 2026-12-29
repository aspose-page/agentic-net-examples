// Title: Resize EPS to 2
// Description: Resize EPS to 2.5 inches width and 3 inches height using SizeF, then save as resized_inches.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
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
        string outputPath = "resized_inches.eps";

        PsDocument document = new PsDocument(inputPath);
        document.ResizeEps(outputPath, new SizeF(2.5f, 3f), Units.Inches);

        Console.WriteLine($"Saved {outputPath}");
    }
}
