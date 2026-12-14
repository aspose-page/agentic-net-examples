// Title: Convert a vector-based Type3 font from a local source path to TTF
// Description: Convert a vector-based Type3 font from a local source path to TTF and save it in an output directory.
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
using System.Drawing;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputFontPath = Path.Combine("data", "sample.type3.ps");
        string outputDir = "fonts" + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(outputDir);

        try
        {
            new PsDocument().ConvertType3FontToTTF(inputFontPath, outputDir);
            string outputPath = Path.Combine("fonts", "sample.ttf");
            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
