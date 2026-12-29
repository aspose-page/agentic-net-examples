// Title: Add text using System
// Description: Create a PsDocument, add text using System.Drawing.Font, then embed custom font folder, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        string outputPath = "output.ps";

        // Prepare a custom fonts folder and copy a system font into it
        string customFontsFolder = "customfonts";
        Directory.CreateDirectory(customFontsFolder);
        string systemFontsDir = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string sourceFontPath = Path.Combine(systemFontsDir, "arial.ttf");
        if (File.Exists(sourceFontPath))
        {
            File.Copy(sourceFontPath, Path.Combine(customFontsFolder, "arial.ttf"), true);
        }

        // Configure save options to use the custom fonts folder and embed fonts
        PsSaveOptions options = new PsSaveOptions();
        options.AdditionalFontsFolders = new string[] { Path.GetFullPath(customFontsFolder) };
        options.EmbedFonts = true;

        // Create a new PostScript document with the specified options
        PsDocument document = new PsDocument(outputPath, options);

        // Add text using a System.Drawing.Font
        string text = "Hello, Aspose!";
        using (Font font = new Font("Arial", 48, FontStyle.Bold))
        {
            document.FillText(text, font, 50, 100);
        }

        // Finalize and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
