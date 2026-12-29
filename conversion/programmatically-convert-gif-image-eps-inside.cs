// Title: Programmatically convert a GIF image to EPS inside a C# project by calling SaveImageToEps
// Description: Programmatically convert a GIF image to EPS inside a C# project by calling SaveImageToEps.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.gif");
        string outputPath = "output.eps";

        var options = new PsSaveOptions();
        PsDocument.SaveImageAsEps(inputPath, outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
