// Title: Open GIF input FileStream in read mode
// Description: Open GIF input FileStream in read mode, open EPS output FileStream in write mode, and perform conversion.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "input.gif";
        string outputPath = "output.eps";

        // Minimal 1x1 pixel GIF data
        byte[] gifData = new byte[]
        {
            71,73,70,56,57,97,1,0,1,0,128,0,0,0,0,0,255,255,255,33,249,4,1,0,0,1,0,44,0,0,0,0,1,0,1,0,0,2,2,68,1,0,59
        };
        File.WriteAllBytes(inputPath, gifData);

        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument.SaveImageAsEps(inputStream, outputStream, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
