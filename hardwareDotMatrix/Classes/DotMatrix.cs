using hardwareDotMatrix.Classes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace hardwareDotMatrix.Classes
{
    public class DotMatrixPrinter
    {
        private List<Order> _orders;
        private decimal _totalPrice;
        private PrintDocument _printDoc;

        public void Print(List<Order> orders, decimal totalPrice)
        {
            _orders = orders;
            _totalPrice = totalPrice;

            _printDoc = new PrintDocument();
            _printDoc.PrintPage += PrintDoc_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = _printDoc;
            preview.Width = 800;
            preview.Height = 600;
            preview.ShowDialog();
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            int pageWidth = e.PageBounds.Width;

            int contentWidth = 500; 
            int leftMargin = (pageWidth - contentWidth) / 2;
            int rightMargin = leftMargin + contentWidth;
            int y = 70;

        
            Font storeFont = new Font("Consolas", 20, FontStyle.Bold);
            Font headerFont = new Font("Consolas", 15, FontStyle.Bold);
            Font subHeaderFont = new Font("Consolas", 12, FontStyle.Regular);
            Font tableFont = new Font("Consolas", 12, FontStyle.Regular);
            Font totalFont = new Font("Consolas", 16, FontStyle.Bold);

            StringFormat centerAlign = new StringFormat { Alignment = StringAlignment.Center };

       
            e.Graphics.DrawString("RHINSON COCO LUMBER & CONSTRUCTION SUPPLY", storeFont, Brushes.Black, pageWidth / 2, y, centerAlign);
            y += 40;
            e.Graphics.DrawString("Blk 143 B15 H12 Barangay 188 Tala, Caloocan City", subHeaderFont, Brushes.Black, pageWidth / 2, y, centerAlign);
            y += 25;
            e.Graphics.DrawString("NON-VAT Reg. TIN: 152-263-82-000", subHeaderFont, Brushes.Black, pageWidth / 2, y, centerAlign);
            y += 35;
            e.Graphics.DrawString("SALES INVOICE", headerFont, Brushes.Black, pageWidth / 2, y, centerAlign);
            y += 40;

            e.Graphics.DrawString($"Date: {DateTime.Now:MM/dd/yyyy}", subHeaderFont, Brushes.Black, leftMargin, y);
            y += 30;

            int colQty = leftMargin;
            int colItem = colQty + 70;
            int colPrice = colItem + 230;
            int colAmount = colPrice + 100;

            e.Graphics.DrawString("QTY", tableFont, Brushes.Black, colQty, y);
            e.Graphics.DrawString("ITEM", tableFont, Brushes.Black, colItem, y);
            e.Graphics.DrawString("PRICE", tableFont, Brushes.Black, colPrice, y);
            e.Graphics.DrawString("AMOUNT", tableFont, Brushes.Black, colAmount, y);
            y += 20;

            e.Graphics.DrawLine(Pens.Black, leftMargin, y, rightMargin, y);
            y += 15;

          
            foreach (var item in _orders)
            {
                e.Graphics.DrawString(item.Quantity.ToString(), tableFont, Brushes.Black, colQty, y);
                e.Graphics.DrawString(item.Item, tableFont, Brushes.Black, colItem, y);
                e.Graphics.DrawString($"₱{item.Price:0.00}", tableFont, Brushes.Black, colPrice, y);
                e.Graphics.DrawString($"₱{item.Subtotal:0.00}", tableFont, Brushes.Black, colAmount, y);
                y += 25;
            }

            y += 10;
            e.Graphics.DrawLine(Pens.Black, leftMargin, y, rightMargin, y);
            y += 30;

  
            string totalText = $"TOTAL: ₱{_totalPrice:0.00}";
            SizeF totalSize = e.Graphics.MeasureString(totalText, totalFont);
            e.Graphics.DrawString(totalText, totalFont, Brushes.Black, rightMargin - totalSize.Width, y);
            y += 50;

            e.Graphics.DrawString("Thank you for your purchase!", subHeaderFont, Brushes.Black, pageWidth / 2, y, centerAlign);
            y += 30;
            e.Graphics.DrawString("Please come again!", subHeaderFont, Brushes.Black, pageWidth / 2, y, centerAlign);
        


          }
    }
}