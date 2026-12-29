// Title: Call SaveImageToEps with a string output path to convert a JPG image to EPS
// Description: Call SaveImageToEps with a string output path to convert a JPG image to EPS.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.jpg";
        string outputPath = "output.eps";

        PsDocument.SaveImageAsEps(inputPath, outputPath, new PsSaveOptions());

        Console.WriteLine($"Saved {outputPath}");
    }
}
