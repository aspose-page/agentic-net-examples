// Title: Convert a Type3 font using C#
// Description: Convert a Type3 font using C# .NET API and save the resulting TTF into a directory called 'ConvertedFonts'.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputFontPath = Path.Combine("data", "type3font.pfb");
        string outputDir = "ConvertedFonts";

        try
        {
            Directory.CreateDirectory(outputDir);

            var psDoc = new PsDocument();
            psDoc.ConvertType3FontToTTF(inputFontPath, outputDir);

            string[] ttfFiles = Directory.GetFiles(outputDir, "*.ttf");
            if (ttfFiles.Length > 0)
            {
                Console.WriteLine($"Saved {ttfFiles[0]}");
            }
            else
            {
                Console.WriteLine($"No TTF files generated in {outputDir}");
            }
        }
        catch (PsDocumentException pde)
        {
            Console.WriteLine($"PsDocument error: {pde.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
