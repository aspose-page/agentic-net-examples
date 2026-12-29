// Title: Apply translation of 200 units down
// Description: Apply translation of 200 units down, then scaling, set orange paint, fill rectangle, restore graphics state, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.eps";
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outStream, options, false);

            // Open a page
            document.OpenPage(0f, 0f);

            // Create a rectangle path
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new System.Drawing.RectangleF(100f, 100f, 200f, 100f));

            // Save graphics state
            document.WriteGraphicsSave();

            // Translate 200 units down
            document.Translate(0f, 200f);

            // Scale
            document.Scale(0.5f, 0.5f);

            // Set orange paint
            document.SetPaint(new System.Drawing.SolidBrush(System.Drawing.Color.Orange));

            // Fill rectangle
            document.Fill(path);

            // Restore graphics state
            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
