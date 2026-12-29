// Title: Add text
// Description: Create a PsDocument, add text, then set page size to A4 via PsSaveOptions, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options and set A4 page size (595x842 points)
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = new Aspose.Page.Drawing.Size(595, 842);

        // Create a PostScript document with the specified options
        PsDocument document = new PsDocument(outputPath, options);

        // Add some text to the document
        using (Font font = new Font("Times New Roman", 48, FontStyle.Bold))
        {
            document.FillText("Hello, Aspose!", font, 100, 200);
        }

        // Save the document
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
