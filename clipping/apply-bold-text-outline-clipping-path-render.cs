// Title: Apply a bold text outline clipping path
// Description: Apply a bold text outline clipping path, render a gradient background inside, then close the page and save the PS file.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, text, page, gradient
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        try
        {
            using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
            {
                PsSaveOptions options = new PsSaveOptions();
                PsDocument document = new PsDocument(outPsStream, options);

                // Open a page with desired size (width, height)
                float pageWidth = 600f;
                float pageHeight = 800f;
                document.OpenPage(pageWidth, pageHeight);

                // Create a bold text outline as clipping path
                string text = "CLIP";
                FontFamily fontFamily = new FontFamily("Arial");
                FontStyle fontStyle = FontStyle.Bold;
                float emSize = 200f;
                PointF textPosition = new PointF(100f, 300f);
                GraphicsPath textPath = new GraphicsPath();
                textPath.AddString(text, fontFamily, (int)fontStyle, emSize, textPosition, StringFormat.GenericDefault);

                // Apply clipping using the text outline
                document.Clip(textPath);

                // Create a linear gradient brush for background
                LinearGradientBrush gradientBrush = new LinearGradientBrush(
                    new RectangleF(0, 0, pageWidth, pageHeight),
                    Color.FromArgb(255, 70, 130, 180),   // SteelBlue
                    Color.FromArgb(255, 255, 255, 255), // White
                    LinearGradientMode.Vertical);

                // Set the gradient as current paint
                document.SetPaint(gradientBrush);

                // Fill the entire page (will be limited by clipping path)
                GraphicsPath pageRect = new GraphicsPath();
                pageRect.AddRectangle(new RectangleF(0, 0, pageWidth, pageHeight));
                document.Fill(pageRect);

                // Close the page and save the document
                document.ClosePage();
                document.Save();
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
