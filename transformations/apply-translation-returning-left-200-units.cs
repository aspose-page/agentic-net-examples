// Title: Apply translation returning left
// Description: Apply translation returning left and 200 units down, fill rectangle, restore graphics state, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        var saveOptions = new PsSaveOptions();
        var document = new PsDocument("output.eps", saveOptions);
        document.OpenPage(600, 800);

        var rectPath = new GraphicsPath();
        rectPath.AddRectangle(new RectangleF(100, 100, 200, 150));

        document.SetPaint(new SolidBrush(Color.Orange));
        document.Fill(rectPath);

        document.WriteGraphicsSave();

        document.Translate(-250, 200);

        document.SetPaint(new SolidBrush(Color.Blue));
        document.Fill(rectPath);

        document.WriteGraphicsRestore();

        document.ClosePage();
        document.Save();

        Console.WriteLine("Saved output.eps");
    }
}
