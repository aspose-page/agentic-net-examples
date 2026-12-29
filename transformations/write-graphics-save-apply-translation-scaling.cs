// Title: Write graphics save
// Description: Create PsDocument, write graphics save, apply translation and scaling, fill rectangle, write graphics restore, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create a file stream for the PostScript document
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Create save options with default values
            PsSaveOptions options = new PsSaveOptions();

            // Create a new PS document (single page)
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page (default size)
            document.OpenPage(0, 0);

            // Create a rectangle path
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(0, 0, 200, 100));

            // Save graphics state
            document.WriteGraphicsSave();

            // Apply translation and scaling
            document.Translate(100, 100);
            document.Scale(1.5f, 1.5f);

            // Set paint and fill the rectangle
            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(path);

            // Restore graphics state
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
