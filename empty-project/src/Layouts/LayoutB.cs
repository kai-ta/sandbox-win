using System;

namespace ContinuousDocumentPrinting.Layouts
{
    public class LayoutB
    {
        public void Print(string data)
        {
            Console.WriteLine($"[LayoutB] 印刷中: {data}");
        }
    }
}