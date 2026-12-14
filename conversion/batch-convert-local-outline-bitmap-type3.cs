// Title: Batch convert local outline
// Description: Batch convert local outline and bitmap Type3 font files to TTF and save the converted fonts.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string dataDir = "data";
        string[] psFiles = Directory.GetFiles(dataDir, "*.ps");
        string outDir = "converted_fonts" + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(outDir);

        foreach (string psFile in psFiles)
        {
            try
            {
                // Convert each PostScript file assuming it contains a Type3 font
                new PsDocument().ConvertType3FontToTTF(psFile, outDir);

                string ttfPath = Path.Combine(outDir, Path.GetFileNameWithoutExtension(psFile) + ".ttf");
                Console.WriteLine($"Saved {ttfPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
