// Title: Apply a bold text outline clipping path
// Description: Apply a bold text outline clipping path, render a gradient rectangle inside, close the page, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, text, page, gradient
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define bold font
            using (Font font = new Font("Arial", 72, FontStyle.Bold))
            {
                // Apply clipping path from text outline
                document.ClipText("CLIP", font, 100, 200);
            }

            // Define rectangle dimensions
            float rectX = 100f;
            float rectY = 200f;
            float rectWidth = 300f;
            float rectHeight = 150f;

            // Create gradient brush
            LinearGradientBrush gradientBrush = new LinearGradientBrush(
                new RectangleF(0, 0, rectWidth, rectHeight),
                Color.FromArgb(255, 0, 128, 255),
                Color.FromArgb(255, 255, 128, 0),
                LinearGradientMode.Horizontal);

            // Transform brush to rectangle position
            Matrix brushTransform = new Matrix(rectWidth, 0, 0, rectHeight, rectX, rectY);
            gradientBrush.Transform = brushTransform;

            // Set paint to gradient brush
            document.SetPaint(gradientBrush);

            // Create rectangle path
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(rectX, rectY, rectWidth, rectHeight));

            // Fill rectangle (clipped by text outline)
            document.Fill(rectPath);

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
