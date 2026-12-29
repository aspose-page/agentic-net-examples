// Title: Use default PsSaveOptions
// Description: Use default PsSaveOptions, add an ellipse with fill paint, close the page, and generate PS output.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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
        string outputPath = "ellipse_output.ps";

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Default save options
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create an ellipse path
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(new RectangleF(250, 100, 150, 100));

            // Set fill paint and fill the ellipse
            document.SetPaint(new SolidBrush(Color.Orange));
            document.Fill(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
