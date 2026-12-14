// Title: Batch convert local Type1 PFB files to TTF
// Description: Batch convert local Type1 PFB files to TTF and save the converted fonts in an output directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string dataDir = "data";
        string[] pfbFiles = Directory.GetFiles(dataDir, "*.pfb");
        string outDir = "fonts" + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(outDir);

        foreach (string pfbPath in pfbFiles)
        {
            // Convert Type1 PFB to TTF
            new PsDocument().ConvertType1FontToTTF(pfbPath, outDir);

            string ttfPath = Path.Combine(outDir, Path.GetFileNameWithoutExtension(pfbPath) + ".ttf");
            Console.WriteLine($"Saved {ttfPath}");
        }
    }
}
