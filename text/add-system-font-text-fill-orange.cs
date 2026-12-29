// Title: Add system font text
// Description: Create a PsDocument, add system font text, fill with orange color, and save as PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default A4 size)
        var options = new PsSaveOptions();

        // Create a new PostScript document
        var document = new PsDocument(outputPath, options);

        // Create a system font
        using (var font = new Font("Arial", 48, FontStyle.Bold))
        {
            // Fill text with orange color at position (50,100)
            document.FillText("Hello, Aspose!", font, 50f, 100f, new SolidBrush(Color.Orange));
        }

        // Close the current page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
