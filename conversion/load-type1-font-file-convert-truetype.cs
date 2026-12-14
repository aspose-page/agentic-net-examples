// Title: Load a Type1 font file
// Description: Load a Type1 font file, convert to TrueType TTF, and save the TTF using a file path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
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
        string outputDir = "fonts" + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(outputDir);

        var psDoc = new PsDocument();
        psDoc.ConvertType1FontToTTF(inputFontPath, outputDir);

        string outputFontPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(inputFontPath) + ".ttf");
        Console.WriteLine($"Saved {outputFontPath}");
    }
}
