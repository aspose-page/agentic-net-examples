// Title: Build a one‑page PsDocument
// Description: Build a one‑page PsDocument, draw an ellipse with fill paint, then close page and export.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "ellipse.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            // Create a one-page PS document (multipaged = false)
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page with desired size (e.g., 600x800 points)
            document.OpenPage(600f, 800f);

            // Create an ellipse path
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(new RectangleF(200f, 300f, 200f, 150f));

            // Set fill paint
            document.SetPaint(new SolidBrush(Color.CornflowerBlue));

            // Fill the ellipse
            document.Fill(path);

            // Close the page
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("ellipse.ps")}");
    }
}
