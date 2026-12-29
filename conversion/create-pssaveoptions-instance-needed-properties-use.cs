// Title: Create a PsSaveOptions instance
// Description: Create a PsSaveOptions instance, set needed properties, and use it to convert an EMF stream to EPS stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.emf");
        string outputPath = "output.eps";

        var options = new PsSaveOptions();
        options.Transparent = true;
        options.BackgroundColor = Color.White;

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(input, output, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
