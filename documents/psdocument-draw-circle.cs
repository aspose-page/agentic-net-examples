// Title: Using PsDocument
// Description: Create a new EPS document using PsDocument, draw a circle, and save the EPS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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
        string outputPath = "output.eps";

        // Create save options for EPS format
        PsSaveOptions options = new PsSaveOptions();
        options.SaveFormat = PsSaveFormat.EPS;

        // Create output stream and EPS document
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // false = single‑page EPS
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a page (width, height) in points
            document.OpenPage(500, 500);

            // Define a circle as an ellipse path
            GraphicsPath circlePath = new GraphicsPath();
            circlePath.AddEllipse(new RectangleF(100, 100, 300, 300));

            // Set fill color and fill the circle
            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(circlePath);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
