using System;

namespace ContinuousDocumentPrinting.Layouts
{
    public class LayoutA
    {
        public void Print(string data)
        {
            Console.WriteLine($"[LayoutA] 印刷中: {data}");
        }
    }
}