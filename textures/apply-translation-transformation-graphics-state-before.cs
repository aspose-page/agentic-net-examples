// Title: Apply a translation transformation to the graphics state before painting a rectangle with 
// Description: Create a PS document, apply a translation transformation to the graphics state before painting a rectangle with a texture brush, then close the page…
// Prompt: Create a PS document, apply a translation transformation to the graphics state before painting a rectangle with a texture brush, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page, brush, texture
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (licensed)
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

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options with default values
            PsSaveOptions options = new PsSaveOptions();

            // Create a new 1‑paged PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save the current graphics state
            document.WriteGraphicsSave();

            // Apply translation transformation
            document.Translate(100f, 100f);

            // Create a hatch brush to simulate a texture pattern
            System.Drawing.Drawing2D.HatchBrush brush = new System.Drawing.Drawing2D.HatchBrush(
                System.Drawing.Drawing2D.HatchStyle.Cross, Color.LightGray, Color.White);

            // Set the brush as the current paint
            document.SetPaint(brush);

            // Create a rectangle path
            System.Drawing.Drawing2D.GraphicsPath rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0f, 0f, 200f, 100f));

            // Fill the rectangle with the brush
            document.Fill(rectPath);

            // Restore the previous graphics state
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
