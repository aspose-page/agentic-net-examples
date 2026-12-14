// Title: Convert a local Type3 font to TTF
// Description: Convert a local Type3 font to TTF, then rename the saved file by appending '_ttf' to its base name.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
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
            string inputFontPath = Path.Combine("data", "sample.type3.ps");
            string outputDir = "fonts" + Path.DirectorySeparatorChar;
            Directory.CreateDirectory(outputDir);

            var psDoc = new PsDocument();
            psDoc.ConvertType3FontToTTF(inputFontPath, outputDir);

            string[] ttfFiles = Directory.GetFiles(outputDir, "*.ttf");
            if (ttfFiles.Length == 0)
                throw new FileNotFoundException("Converted TTF file not found.");

            string originalTtfPath = ttfFiles[0];
            string renamedTtfPath = Path.Combine(outputDir,
                Path.GetFileNameWithoutExtension(originalTtfPath) + "_ttf.ttf");

            if (File.Exists(renamedTtfPath))
                File.Delete(renamedTtfPath);
            File.Move(originalTtfPath, renamedTtfPath);

            Console.WriteLine($"Saved {renamedTtfPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
