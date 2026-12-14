// Title: Perform Type1 to TTF conversion using C#
// Description: Perform Type1 to TTF conversion using C# .NET API and output the resulting TTF to a user‑specified folder.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-4-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main(string[] args)
    {
        string outputFolder = args.Length > 0 ? args[0] : "fonts";
        if (!outputFolder.EndsWith(Path.DirectorySeparatorChar.ToString()))
        {
            outputFolder += Path.DirectorySeparatorChar;
        }

        Directory.CreateDirectory(outputFolder);

        string inputFontPath = Path.Combine("data", "sample.pfb");
        var psDocument = new PsDocument();
        psDocument.ConvertType1FontToTTF(inputFontPath, outputFolder);

        string outputPath = Path.Combine(outputFolder, "sample.ttf");
        Console.WriteLine($"Saved {outputPath}");
    }
}
