// Title: Write graphics save
// Description: Create PsDocument, write graphics save, apply rotation and shearing, fill rectangle, write graphics restore, close page, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Create save options with default values
            PsSaveOptions options = new PsSaveOptions();

            // Create a new PS document
            PsDocument document = new PsDocument(outStream, options, false);

            // Open the first page at position (0,0)
            document.OpenPage(0f, 0f);

            // Create a rectangle path
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new System.Drawing.RectangleF(0f, 0f, 200f, 100f));

            // Rotation transformation
            document.WriteGraphicsSave();
            document.Rotate(45f);
            document.SetPaint(new System.Drawing.SolidBrush(System.Drawing.Color.Green));
            document.Fill(path);
            document.WriteGraphicsRestore();

            // Shearing transformation
            document.WriteGraphicsSave();
            document.Shear(0.1f, 0.2f);
            document.SetPaint(new System.Drawing.SolidBrush(System.Drawing.Color.Pink));
            document.Fill(path);
            document.WriteGraphicsRestore();

            // Finalize page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
