// Title: Convert an EMF image to EPS without requesting font embedding
// Description: Convert an EMF image to EPS without requesting font embedding, and save the EPS file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.emf");
        string outputPath = "output.eps";

        var options = new PsSaveOptions();
        options.EmbedFonts = false;

        PsDocument.SaveImageAsEps(inputPath, outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
