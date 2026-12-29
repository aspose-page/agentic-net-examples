// Title: Apply a translation to the graphics state
// Description: Create a PS document, apply a translation to the graphics state, then render two rectangles using different System.Drawing.Brush subclasses, then clo…
// Prompt: Create a PS document, apply a translation to the graphics state, then render two rectangles using different System.Drawing.Brush subclasses, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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

        using (Stream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, saveOptions, false);

            // Apply translation to the graphics state
            document.Translate(100f, 100f);

            // First rectangle with a SolidBrush
            GraphicsPath rect1 = new GraphicsPath();
            rect1.AddRectangle(new RectangleF(0f, 0f, 200f, 100f));
            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(rect1);

            // Second rectangle with a HatchBrush
            GraphicsPath rect2 = new GraphicsPath();
            rect2.AddRectangle(new RectangleF(0f, 150f, 200f, 100f));
            document.SetPaint(new HatchBrush(HatchStyle.Cross, Color.Red, Color.Yellow));
            document.Fill(rect2);

            // Close page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
