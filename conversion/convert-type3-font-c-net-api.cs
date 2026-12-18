// Title: Convert a Type3 font using C#
// Description: Convert a Type3 font using C# .NET API and save the resulting TTF into a directory called 'ConvertedFonts'.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.type3.ps";
        string outputDir = "ConvertedFonts" + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(outputDir);

        new PsDocument().ConvertType3FontToTTF(inputPath, outputDir);

        string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(inputPath) + ".ttf");
        Console.WriteLine($"Saved {outputPath}");
    }
}
