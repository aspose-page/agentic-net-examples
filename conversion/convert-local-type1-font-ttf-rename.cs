// Title: Convert a local Type1 font to TTF
// Description: Convert a local Type1 font to TTF, then rename the saved file by appending '_converted' to its base name.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-4-release-notes/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        try
        {
            string fontPath = Path.Combine("data", "sample.pfb");
            string outDir = "fonts" + Path.DirectorySeparatorChar;
            Directory.CreateDirectory(outDir);

            // Convert Type1 font to TTF
            new PsDocument().ConvertType1FontToTTF(fontPath, outDir);

            // Original TTF file name
            string originalTtf = Path.Combine(outDir, "sample.ttf");
            // New file name with '_converted' suffix
            string convertedTtf = Path.Combine(outDir, "sample_converted.ttf");

            // Rename the file
            File.Move(originalTtf, convertedTtf);

            Console.WriteLine($"Saved {convertedTtf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
