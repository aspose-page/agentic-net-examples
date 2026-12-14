// Title: Load a Type1
// Description: Load a Type1 .PFB file, convert it to TrueType TTF, and save the TTF output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert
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
        string inputPath = Path.Combine("data", "sample.pfb");
        string outDir = "fonts" + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(outDir);

        try
        {
            new PsDocument().ConvertType1FontToTTF(inputPath, outDir);
            string outputPath = Path.Combine(outDir, "sample.ttf");
            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
