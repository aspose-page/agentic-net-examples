// Title: Perform Type3 to TTF conversion using C#
// Description: Perform Type3 to TTF conversion using C# .NET API and store the TTF in a designated output directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-23-2-release-notes/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        // Input PostScript/EPS file that contains Type3 fonts
        string inputPath = "data/sample.eps";
        // Output directory where the converted TTF files will be stored
        string outputDir = "output";

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the document
        var psDocument = new PsDocument(inputPath);

        // Convert Type3 fonts to TrueType (TTF) and store them in the output directory
        psDocument.ConvertType3FontToTTF(inputPath, outputDir);

        Console.WriteLine($"Saved TTF files to {outputDir}");
    }
}
