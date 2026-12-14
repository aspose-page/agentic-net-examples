// Title: Convert a local Type1 font file to TTF
// Description: Convert a local Type1 font file to TTF and save the converted font in an output directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-4-release-notes/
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

        var psDocument = new PsDocument();
        psDocument.ConvertType1FontToTTF(inputFontPath, outputDir);

        string outputFontPath = Path.Combine(outputDir, "sample.ttf");
        Console.WriteLine($"Saved {outputFontPath}");
    }
}
