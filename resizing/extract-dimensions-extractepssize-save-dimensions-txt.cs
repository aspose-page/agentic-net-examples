// Title: Extract its dimensions with ExtractEpsSize
// Description: Load an EPS file, extract its dimensions with ExtractEpsSize, and save to dimensions.txt.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        // Create a simple EPS file if it does not exist
        string epsPath = "sample.eps";
        if (!File.Exists(epsPath))
        {
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                                "%%BoundingBox: 0 0 200 100\n" +
                                "%%EndComments\n" +
                                "newpath 0 0 moveto 200 0 lineto 200 100 lineto 0 100 lineto closepath stroke\n" +
                                "showpage\n";
            File.WriteAllText(epsPath, epsContent);
        }

        // Load the EPS document
        PsDocument document = new PsDocument(epsPath);

        // Extract dimensions
        Size size = document.ExtractEpsSize();

        // Save dimensions to a text file
        string outputPath = "dimensions.txt";
        File.WriteAllText(outputPath, $"{size.Width} {size.Height}");

        // Confirmation message
        Console.WriteLine($"Saved {outputPath}");
    }
}
