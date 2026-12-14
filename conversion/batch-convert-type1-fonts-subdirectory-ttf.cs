// Title: Batch convert Type1 fonts from a subdirectory to TTF
// Description: Batch convert Type1 fonts from a subdirectory to TTF and save each result in an output directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputDir = "data";
        string outputDir = "ttf" + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(outputDir);

        var pfbFiles = Directory.GetFiles(inputDir, "*.pfb");
        var pfaFiles = Directory.GetFiles(inputDir, "*.pfa");
        var fontFiles = pfbFiles.Concat(pfaFiles);

        foreach (var fontPath in fontFiles)
        {
            new PsDocument().ConvertType1FontToTTF(fontPath, outputDir);
            string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(fontPath) + ".ttf");
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
