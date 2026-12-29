// Title: Initialize PsDocument
// Description: Initialize PsDocument, write graphics save, apply rotation transformation, set orange paint color, fill rectangle, write graphics restore, save docum…
// Prompt: Initialize PsDocument, write graphics save, apply rotation transformation, set orange paint color, fill rectangle, write graphics restore, save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            var saveOptions = new PsSaveOptions();
            var document = new PsDocument(outStream, saveOptions, false);

            // Open a page with arbitrary size
            document.OpenPage(600f, 800f);

            // Create a rectangle path
            var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new System.Drawing.RectangleF(100f, 100f, 200f, 150f));

            // Save graphics state
            document.WriteGraphicsSave();

            // Apply rotation
            document.Rotate(45f);

            // Set orange paint
            document.SetPaint(new System.Drawing.SolidBrush(System.Drawing.Color.Orange));

            // Fill the rectangle
            document.Fill(rectPath);

            // Restore graphics state
            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
