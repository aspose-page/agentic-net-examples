// Title: Load a Type1 font used in a PostScript document
// Description: Load a Type1 font used in a PostScript document, convert to TTF, and save alongside the PS file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, postscript, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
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
        // Path to the PostScript document that uses the Type1 font
        string psPath = "data/sample.ps";

        // Path to the Type1 font file (provided in the data folder)
        string type1FontPath = "data/sample.pfb";

        // Output directory – same folder as the PS file, must end with a separator
        string outputDir = Path.GetDirectoryName(psPath) + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(outputDir);

        // Load the PostScript document (required to have a PsDocument instance)
        var psDocument = new PsDocument(psPath);

        // Convert the Type1 font to TrueType (TTF) and save it in the output directory
        psDocument.ConvertType1FontToTTF(type1FontPath, outputDir);

        // The resulting TTF file will have the same base name as the input font
        string ttfPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(type1FontPath) + ".ttf");

        Console.WriteLine($"Saved {ttfPath}");
    }
}
