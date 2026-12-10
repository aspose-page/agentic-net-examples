// Title: Set ImageSaveOptions
// Description: Load a PS file, set ImageSaveOptions.Resolution to 300 DPI, and render a PNG file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, png
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Prepare a simple PostScript file
        string psPath = "input.ps";
        string psContent = "%!PS-Adobe-3.0\n" +
                           "/Helvetica findfont 24 scalefont setfont\n" +
                           "100 500 moveto (Hello, World!) show\n" +
                           "showpage\n";
        File.WriteAllText(psPath, psContent);

        // Load the PS document
        var document = new PsDocument(psPath);

        // Configure image save options
        var options = new ImageSaveOptions(ImageFormat.Png);
        options.Resolution = 300f; // DPI

        // Render to PNG
        string outputFolder = ".";      // current directory
        string filePrefix = "output";   // will produce output_0.png, etc.
        Directory.CreateDirectory(outputFolder);
        document.SaveAsImage(options, outputFolder, filePrefix);

        // Confirmation
        string resultPath = Path.Combine(outputFolder, filePrefix + "_0.png");
        Console.WriteLine($"Saved {Path.GetFullPath(resultPath)}");
    }
}
