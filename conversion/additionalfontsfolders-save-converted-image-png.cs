// Title: Set AdditionalFontsFolders
// Description: Load a PS file, set AdditionalFontsFolders, and save the converted image as PNG.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, png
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

class Program
{
    static void Main()
    {
        // Prepare a simple PostScript file
        string psPath = "sample.ps";
        File.WriteAllText(psPath, "%!PS-Adobe-3.0\n/Helvetica findfont 24 scalefont setfont\n100 700 moveto (Hello, Aspose!) show\nshowpage");

        // Load the PS document
        var document = new PsDocument(psPath);

        // Set up image save options with additional fonts folder
        var options = new ImageSaveOptions();
        options.AdditionalFontsFolders = new string[] { "fonts" }; // ensure this folder exists if needed

        // Convert to PNG images (saved to current directory with prefix "output")
        string outputFolder = ".";
        string outputPrefix = "output";
        document.SaveAsImage(options, outputFolder, outputPrefix);

        // Assuming a single-page document, the output file will be output_0.png
        string outputPath = Path.Combine(outputFolder, $"{outputPrefix}_0.png");
        Console.WriteLine($"Saved {outputPath}");
    }
}
