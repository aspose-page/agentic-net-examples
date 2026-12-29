// Title: Create an output stream
// Description: Create an output stream, instantiate a PsDocument, fill multiple shapes each with different predefined HatchBrush styles, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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

        using (Stream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options);

            int startX = 20;
            int startY = 20;
            int squareSize = 50;
            int margin = 10;
            int columns = 5;

            document.WriteGraphicsSave();
            document.Translate(startX, startY);

            HatchStyle[] styles = new HatchStyle[]
            {
                HatchStyle.Horizontal,
                HatchStyle.Vertical,
                HatchStyle.ForwardDiagonal,
                HatchStyle.BackwardDiagonal,
                HatchStyle.Cross,
                HatchStyle.DiagonalCross,
                HatchStyle.Percent50,
                HatchStyle.LightDownwardDiagonal,
                HatchStyle.DarkHorizontal,
                HatchStyle.Wave
            };

            int col = 0;
            int row = 0;
            Pen outlinePen = new Pen(Color.Black, 1);

            foreach (HatchStyle style in styles)
            {
                // Create hatch brush
                HatchBrush brush = new HatchBrush(style, Color.Black, Color.White);
                document.SetPaint(brush);

                // Create rectangle path
                GraphicsPath path = new GraphicsPath();
                float x = col * (squareSize + margin);
                float y = row * (squareSize + margin);
                path.AddRectangle(new RectangleF(x, y, squareSize, squareSize));

                // Fill rectangle with hatch pattern
                document.Fill(path);

                // Outline rectangle
                document.SetStroke(outlinePen);
                document.Draw(path);

                col++;
                if (col >= columns)
                {
                    col = 0;
                    row++;
                }
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
