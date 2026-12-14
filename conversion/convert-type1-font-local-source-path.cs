// Title: Convert a Type1 font from a local source path
// Description: Convert a Type1 font from a local source path and save the TTF in the selected output directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-4-release-notes/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputFontPath = Path.Combine("data", "sample.pfb");
        string outputDirectory = "fonts" + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(outputDirectory);

        try
        {
            var psDoc = new PsDocument();
            psDoc.ConvertType1FontToTTF(inputFontPath, outputDirectory);
            string outputFontPath = Path.Combine(outputDirectory, "sample.ttf");
            Console.WriteLine($"Saved {outputFontPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
