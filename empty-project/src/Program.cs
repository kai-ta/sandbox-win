using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using ContinuousDocumentPrinting.Layouts;

namespace ContinuousDocumentPrinting
{
    class Program
    {
        static void Main(string[] args)
        {
            // コンソールの出力エンコーディングをUTF-8に設定
            Console.OutputEncoding = Encoding.UTF8;
            
            Console.WriteLine("連続ドキュメント型印刷プログラムを開始します。");

            // 印刷ジョブのキューを作成
            var printQueue = new Queue<(string Data, string LayoutType)>();

            // サンプルデータをキューに追加
            printQueue.Enqueue(("顧客Aの請求書データ", "LayoutA"));
            printQueue.Enqueue(("顧客Aの納品書データ", "LayoutB"));
            printQueue.Enqueue(("顧客Bの請求書データ", "LayoutA"));

            // PrintManagerを使用して印刷を開始
            var printManager = new PrintManager(printQueue);
            printManager.StartPrinting();
        }
    }

    public class PrintManager
    {
        private Queue<(string Data, string LayoutType)> _printQueue;

        public PrintManager(Queue<(string Data, string LayoutType)> printQueue)
        {
            _printQueue = printQueue;
        }

        public void StartPrinting()
        {
            while (_printQueue.Count > 0)
            {
                var (data, layoutType) = _printQueue.Dequeue();

                // レイアウトタイプに応じて処理を分岐
                switch (layoutType)
                {
                    case "LayoutA":
                        PrintDocument(data, "LayoutA");
                        break;
                    case "LayoutB":
                        PrintDocument(data, "LayoutB");
                        break;
                    default:
                        Console.WriteLine($"不明なレイアウトタイプ: {layoutType}");
                        break;
                }
            }

            Console.WriteLine("すべての印刷ジョブが完了しました。");
        }

        private void PrintDocument(string data, string layoutType)
        {
            PrintDocument printDoc = new PrintDocument();

            // 印刷イベントの設定
            printDoc.PrintPage += (sender, e) =>
            {
                // 印刷内容を描画
                e.Graphics.DrawString(
                    $"レイアウト: {layoutType}\nデータ: {data}",
                    new Font("Arial", 12),
                    Brushes.Black,
                    new PointF(100, 100)
                );
            };

            // 印刷を実行
            try
            {
                printDoc.Print();
                Console.WriteLine($"印刷ジョブを送信しました: レイアウト {layoutType} - データ: {data}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"印刷中にエラーが発生しました: {ex.Message}");
            }
        }
    }
}
