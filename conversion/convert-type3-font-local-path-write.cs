// Title: Convert a Type3 font from a local path
// Description: Convert a Type3 font from a local path and write the resulting TTF to an output FileStream.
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
        string outputPath = "sample3.ttf";

        using (var outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            var psDocument = new PsDocument();
            psDocument.ConvertType3FontToTTF(inputPath, outputStream);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
