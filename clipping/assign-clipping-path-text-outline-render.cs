// Title: Assign clipping path using a text outline
// Description: Assign clipping path using a text outline, then render a patterned fill inside, then close the page and save the PS file.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, text, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "clipped_pattern.ps";

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1‑page PS document
            var document = new PsDocument(outPsStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Set clipping path using text outline
            using (var clipFont = new Font("Arial", 72, FontStyle.Bold))
            {
                document.ClipText("CLIP", clipFont, 100, 200);
            }

            // Create a hatch brush to use as a patterned fill and fill a rectangle inside the clipped area
            var hatchBrush = new System.Drawing.Drawing2D.HatchBrush(
                System.Drawing.Drawing2D.HatchStyle.Wave,
                Color.LightGray,
                Color.White);
            document.SetPaint(hatchBrush);

            var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 400, 300));
            document.Fill(rectPath);

            // Restore the previous graphics state (removes the clip)
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("clipped_pattern.ps")}");
    }
}
