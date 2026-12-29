// Title: Set current paint color to red
// Description: Set current paint color to red, apply shearing transformation, fill rectangle, and save the document.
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
        string outputPath = "output.ps";
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a rectangle path
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new System.Drawing.RectangleF(0, 0, 200, 100));

            // Save graphics state
            document.WriteGraphicsSave();

            // Apply shearing transformation
            document.Shear(0.1f, 0.2f);

            // Set paint color to red
            document.SetPaint(new System.Drawing.SolidBrush(System.Drawing.Color.Red));

            // Fill the rectangle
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
