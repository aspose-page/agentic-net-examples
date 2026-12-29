// Title: With landscape orientation by using PageConstants
// Description: Create a PS document with landscape orientation by using PageConstants, then save the file with default margins.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options with landscape A4 size
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = PageConstants.GetSize("A4", "Landscape");
        // Default margins are used automatically

        // Create the PS document
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // single-page document (multiPaged = false)
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a page (default size already set)
            document.OpenPage();

            // (Optional) add simple content, e.g., a rectangle
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new RectangleF(100, 100, 200, 150));
            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(path);
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
