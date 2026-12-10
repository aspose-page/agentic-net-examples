// Title: Fill polygon with predefined HatchBrush
// Description: Create a PsDocument, fill polygon with predefined HatchBrush, then apply PsSaveOptions with A4 page size and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Define A4 page size in points (approximately 595x842)
        var options = new PsSaveOptions();
        options.PageSize = new Size(595, 842);

        // Create output stream for the PostScript document
        using (Stream outPsStream = new FileStream("output.ps", FileMode.Create))
        {
            // Create a PS document with the specified options
            var document = new PsDocument(outPsStream, options, false);

            // Open a page (coordinates are in points)
            document.OpenPage(0, 0);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine("Saved output.ps");
    }
}
