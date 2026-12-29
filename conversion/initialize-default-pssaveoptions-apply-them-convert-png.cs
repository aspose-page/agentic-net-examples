// Title: Initialize default PsSaveOptions
// Description: Initialize default PsSaveOptions and apply them to convert a PNG image to EPS with standard settings.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.png";
        string outputPath = "output.eps";

        var options = new PsSaveOptions();

        PsDocument.SaveImageAsEps(inputPath, outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
