// Title: Convert a Type1 font using C#
// Description: Convert a Type1 font using C# .NET API and output the TTF file to a folder named 'ConvertedFonts'.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-4-release-notes/
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputFontPath = Path.Combine("data", "sample.pfb");
        string outputDirectory = "ConvertedFonts" + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(outputDirectory);
        new PsDocument().ConvertType1FontToTTF(inputFontPath, outputDirectory);
        string outputFontPath = Path.Combine("ConvertedFonts", "sample.ttf");
        Console.WriteLine($"Saved {outputFontPath}");
    }
}
