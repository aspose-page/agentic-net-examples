// Title: Create PsSaveOptions with default values
// Description: Create PsSaveOptions with default values, apply scaling transformation, fill rectangle, close page, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options with default values
            PsSaveOptions options = new PsSaveOptions();

            // Create a new 1‑paged PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save the current graphics state
            document.WriteGraphicsSave();

            // Apply scaling transformation (e.g., 2x in X, 1.5x in Y)
            document.Scale(2.0f, 1.5f);

            // Create a rectangle path
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new System.Drawing.RectangleF(0, 0, 200, 100));

            // Set paint (fill color) and fill the rectangle
            document.SetPaint(new System.Drawing.SolidBrush(System.Drawing.Color.Blue));
            document.Fill(path);

            // Restore the previous graphics state
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
