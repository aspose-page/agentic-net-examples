// Title: Convert a bitmap-based Type3 font from a local source path to TTF
// Description: Convert a bitmap-based Type3 font from a local source path to TTF and save it in an output directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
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

        try
        {
            var psDoc = new PsDocument();
            psDoc.ConvertType3FontToTTF(inputPath, outputDir);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }

        string[] ttfFiles = Directory.GetFiles(outputDir, "*.ttf");
        if (ttfFiles.Length == 0)
        {
            Console.WriteLine("No TTF file was created.");
            return;
        }

        Console.WriteLine($"Saved {ttfFiles[0]}");
    }
}
