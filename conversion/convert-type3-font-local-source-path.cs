// Title: Convert a Type3 font from a local source path
// Description: Convert a Type3 font from a local source path and save the TTF in the selected output directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.type3.ps");
        string outputDir = "fonts" + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(outputDir);
        new PsDocument().ConvertType3FontToTTF(inputPath, outputDir);
        string outputPath = Path.Combine(outputDir, "sample.ttf");
        Console.WriteLine($"Saved {outputPath}");
    }
}
