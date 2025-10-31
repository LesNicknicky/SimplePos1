namespace hardwareDotMatrix
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnGenerateItems = new System.Windows.Forms.Button();
            this.cbItems = new System.Windows.Forms.ComboBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.SuspendLayout();

            // 
            // btnGenerateItems
            // 
            this.btnGenerateItems.Location = new System.Drawing.Point(30, 20);
            this.btnGenerateItems.Size = new System.Drawing.Size(140, 30);
            this.btnGenerateItems.Text = "Generate Items";
            this.btnGenerateItems.Click += new System.EventHandler(this.btnGenerateItems_Click);

            // 
            // cbItems
            // 
            this.cbItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbItems.Location = new System.Drawing.Point(30, 80);
            this.cbItems.Size = new System.Drawing.Size(180, 24);
            this.cbItems.SelectedIndexChanged += new System.EventHandler(this.cbItems_SelectedIndexChanged);

            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(230, 80);
            this.txtQuantity.Size = new System.Drawing.Size(80, 24);

            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(330, 80);
            this.txtPrice.Size = new System.Drawing.Size(100, 24);
            this.txtPrice.ReadOnly = true;

            // 
            // btnAddToCart
            // 
            this.btnAddToCart.Location = new System.Drawing.Point(450, 75);
            this.btnAddToCart.Size = new System.Drawing.Size(100, 30);
            this.btnAddToCart.Text = "Add to Cart";
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);

            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCart.Location = new System.Drawing.Point(30, 130);
            this.dgvCart.Size = new System.Drawing.Size(520, 200);
            this.dgvCart.Columns.Add("Item", "Item");
            this.dgvCart.Columns.Add("Quantity", "Qty");
            this.dgvCart.Columns.Add("Price", "Price");
            this.dgvCart.Columns.Add("Subtotal", "Subtotal");

            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(30, 350);
            this.btnClear.Size = new System.Drawing.Size(80, 30);
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(130, 350);
            this.btnPrint.Size = new System.Drawing.Size(80, 30);
            this.btnPrint.Text = "Print";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);

            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(400, 350);
            this.lblTotal.Size = new System.Drawing.Size(150, 30);
            this.lblTotal.Text = "₱ 0.00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(600, 420);
            this.Controls.Add(this.btnGenerateItems);
            this.Controls.Add(this.cbItems);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.btnAddToCart);
            this.Controls.Add(this.dgvCart);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.lblTotal);
            this.Name = "Form1";
            this.Text = "Simple Hardware POS";

            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnGenerateItems;
        private System.Windows.Forms.ComboBox cbItems;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}
