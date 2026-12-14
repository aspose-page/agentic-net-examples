// Title: Load a Type3 font file
// Description: Load a Type3 font file, convert to TrueType TTF, and store the TTF using a FileStream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputFontPath = Path.Combine("data", "sample.type3.ps");
        string outputFontPath = "sample3.ttf";

        using (var outputStream = new FileStream(outputFontPath, FileMode.Create, FileAccess.Write))
        {
            new PsDocument().ConvertType3FontToTTF(inputFontPath, outputStream);
        }

        Console.WriteLine($"Saved {outputFontPath}");
    }
}
