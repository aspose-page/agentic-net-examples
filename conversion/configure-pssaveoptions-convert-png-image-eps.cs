// Title: Configure PsSaveOptions
// Description: Configure PsSaveOptions and convert a PNG image to EPS, saving result to a FileStream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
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
        options.PageSize = new Aspose.Page.Drawing.Size(595, 842);
        options.BackgroundColor = Aspose.Page.Drawing.Color.FromArgb(System.Drawing.Color.White.ToArgb());

        using (FileStream imageStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream epsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(imageStream, epsStream, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
