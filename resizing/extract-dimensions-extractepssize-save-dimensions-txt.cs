// Title: Extract its dimensions with ExtractEpsSize
// Description: Load an EPS file, extract its dimensions with ExtractEpsSize, and save to dimensions.txt.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        PsDocument document = new PsDocument(inputPath);
        Size size = document.ExtractEpsSize();

        string outputPath = "dimensions.txt";
        File.WriteAllText(outputPath, $"Width={size.Width}, Height={size.Height}");

        Console.WriteLine($"Saved {outputPath}");
    }
}
