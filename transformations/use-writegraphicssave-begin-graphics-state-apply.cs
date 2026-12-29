// Title: Use WriteGraphicsSave to begin graphics state
// Description: Use WriteGraphicsSave to begin graphics state, apply scaling, apply rotation, fill rectangle, WriteGraphicsRestore, and save document.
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
using Color = System.Drawing.Color;
using SolidBrush = System.Drawing.SolidBrush;
using GraphicsPath = System.Drawing.Drawing2D.GraphicsPath;
using RectangleF = System.Drawing.RectangleF;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a new page
            document.OpenPage(0, 0);

            // Create a rectangle path
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(0, 0, 200, 100));

            // Begin graphics state
            document.WriteGraphicsSave();

            // Apply scaling
            document.Scale(0.5f, 0.75f);

            // Apply rotation
            document.Rotate(45f);

            // Set paint color
            document.SetPaint(new SolidBrush(Color.Red));

            // Fill rectangle
            document.Fill(path);

            // Restore graphics state
            document.WriteGraphicsRestore();

            // Finish page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
