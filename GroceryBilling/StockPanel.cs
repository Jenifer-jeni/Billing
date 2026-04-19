using MySql.Data.MySqlClient;

namespace GroceryBilling
{
    public class StockPanel : Panel
    {
        private DataGridView grid = null!;
        private TextBox txtSearch = null!;
        private ComboBox cboFilter = null!;
        private Label lblTotal = null!;
        private Label lblLowCount = null!;

        public StockPanel()
        {
            this.BackColor = Color.Transparent;
            this.AutoScroll = true;
            BuildUI();
            LoadStock();
        }

        private void BuildUI()
        {
            // Summary cards row
            var pnlCards = new Panel { Top = 0, Left = 0, Width = 1100, Height = 90, BackColor = Color.Transparent };

            var card1 = MakeStatCard("Total Products", "0", Color.FromArgb(52, 152, 219));
            card1.Left = 0; card1.Name = "cardTotal";
            var card2 = MakeStatCard("Low Stock (≤10)", "0", Color.FromArgb(231, 76, 60));
            card2.Left = 215; card2.Name = "cardLow";
            var card3 = MakeStatCard("Out of Stock", "0", Color.FromArgb(149, 165, 166));
            card3.Left = 430; card3.Name = "cardOut";
            var card4 = MakeStatCard("Stock Value (Cost)", "₹0", Color.FromArgb(155, 89, 182));
            card4.Left = 645; card4.Name = "cardVal";

            pnlCards.Controls.AddRange(new Control[] { card1, card2, card3, card4 });

            // Toolbar
            var pnlToolbar = new Panel { Top = 100, Left = 0, Width = 1100, Height = 40, BackColor = Color.Transparent };

            var lblSearch = new Label
            {
                Text = "Search:", Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray, Top = 10, Left = 0, AutoSize = true
            };
            txtSearch = new TextBox
            {
                Top = 7, Left = 55, Width = 220, Height = 26,
                Font = new Font("Segoe UI", 9), BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Name, category, barcode..."
            };

            var lblFilter = new Label
            {
                Text = "Filter:", Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray, Top = 10, Left = 295, AutoSize = true
            };
            cboFilter = new ComboBox
            {
                Top = 7, Left = 335, Width = 150, Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboFilter.Items.AddRange(new object[] { "All Products", "Low Stock (≤10)", "Out of Stock", "Good Stock (>10)" });
            cboFilter.SelectedIndex = 0;

            var btnAddStock = new Button
            {
                Text = "➕ Adjust Stock",
                Top = 5, Left = 510, Width = 130, Height = 32,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(34, 139, 87),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAddStock.FlatAppearance.BorderSize = 0;

            var btnRefresh = new Button
            {
                Text = "↻ Refresh",
                Top = 5, Left = 650, Width = 100, Height = 32,
                Font = new Font("Segoe UI", 9),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;

            pnlToolbar.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblFilter, cboFilter, btnAddStock, btnRefresh });

            // Grid
            var pnlGrid = new Panel
            {
                Top = 148, Left = 0, Width = 1100, Height = 450,
                BackColor = Color.White,
                AutoScroll = true
            };

            grid = new DataGridView
            {
                Top = 0, Left = 0, Width = 1090, Height = 450,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                ScrollBars = ScrollBars.Both
            };
            MainDashboard.StyleGrid(grid);

            // Color low stock rows
            grid.RowPrePaint += Grid_RowPrePaint;
            pnlGrid.Controls.Add(grid);

            this.Controls.AddRange(new Control[] { pnlCards, pnlToolbar, pnlGrid });

            txtSearch.TextChanged += (s, e) => LoadStock();
            cboFilter.SelectedIndexChanged += (s, e) => LoadStock();
            btnRefresh.Click += (s, e) => LoadStock();
            btnAddStock.Click += BtnAddStock_Click;
        }

        private Panel MakeStatCard(string title, string value, Color color)
        {
            var card = new Panel
            {
                Width = 200, Height = 80, BackColor = Color.White, Top = 5
            };
            card.Paint += (s, e) =>
                e.Graphics.FillRectangle(new SolidBrush(color), 0, 0, 6, card.Height);

            var lv = new Label
            {
                Text = value, Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 40, 60),
                Left = 18, Top = 12, AutoSize = true, Name = "valLabel"
            };
            var lt = new Label
            {
                Text = title, Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray,
                Left = 18, Top = 48, AutoSize = true
            };
            card.Controls.AddRange(new Control[] { lv, lt });
            return card;
        }

        private void LoadStock(string search = "")
        {
            try
            {
                string where = " WHERE 1=1";
                var ps = new List<MySqlParameter>();

                if (!string.IsNullOrEmpty(txtSearch?.Text))
                {
                    where += " AND (name LIKE @s OR category LIKE @s OR barcode LIKE @s)";
                    ps.Add(new MySqlParameter("@s", $"%{txtSearch.Text}%"));
                }

                if (cboFilter?.SelectedIndex == 1) where += " AND stock_qty <= 10 AND stock_qty > 0";
                else if (cboFilter?.SelectedIndex == 2) where += " AND stock_qty = 0";
                else if (cboFilter?.SelectedIndex == 3) where += " AND stock_qty > 10";

                string sql = $"SELECT id, name AS 'Product Name', category AS Category, unit AS Unit, " +
                             $"purchase_price AS 'Cost ₹', selling_price AS 'Price ₹', " +
                             $"stock_qty AS 'Stock Qty', barcode AS Barcode FROM products{where} ORDER BY name";

                var dt = DatabaseHelper.ExecuteQuery(sql, ps.ToArray());
                grid.DataSource = dt;
                if (grid.Columns.Count > 0) grid.Columns[0].Visible = false;

                // Stats
                var total   = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM products") ?? 0;
                var low     = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM products WHERE stock_qty <= 10 AND stock_qty > 0") ?? 0;
                var outOf   = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM products WHERE stock_qty = 0") ?? 0;
                var val     = DatabaseHelper.ExecuteScalar("SELECT IFNULL(SUM(purchase_price*stock_qty),0) FROM products") ?? 0m;

                UpdateCard("cardTotal", total.ToString()!);
                UpdateCard("cardLow",   low.ToString()!);
                UpdateCard("cardOut",   outOf.ToString()!);
                UpdateCard("cardVal",   "₹" + decimal.Parse(val.ToString()!).ToString("N2"));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading stock: " + ex.Message);
            }
        }

        private void UpdateCard(string cardName, string value)
        {
            var pnlCards = this.Controls[0] as Panel;
            if (pnlCards == null) return;
            foreach (Control c in pnlCards.Controls)
            {
                if (c.Name == cardName)
                {
                    foreach (Control lbl in c.Controls)
                        if (lbl.Name == "valLabel") lbl.Text = value;
                }
            }
        }

        private void Grid_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (grid.Rows[e.RowIndex].DataBoundItem is System.Data.DataRowView drv)
            {
                decimal qty = Convert.ToDecimal(drv["Stock Qty"]);
                if (qty == 0)
                    grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                else if (qty <= 10)
                    grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 250, 220);
            }
        }

        private void BtnAddStock_Click(object? sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0)
            { MessageBox.Show("Please select a product to adjust stock."); return; }

            var drv = (System.Data.DataRowView)grid.SelectedRows[0].DataBoundItem!;
            int id = Convert.ToInt32(drv["id"]);
            string name = drv["Product Name"].ToString()!;
            decimal current = Convert.ToDecimal(drv["Stock Qty"]);

            using var dlg = new StockAdjustDialog(id, name, current);
            if (dlg.ShowDialog() == DialogResult.OK)
                LoadStock();
        }
    }

    // ── Stock Adjust Dialog ────────────────────────────────────────────────────
    public class StockAdjustDialog : Form
    {
        private readonly int _productId;
        private NumericUpDown nudQty = null!;
        private RadioButton rbAdd = null!, rbSet = null!, rbReduce = null!;

        public StockAdjustDialog(int productId, string productName, decimal current)
        {
            _productId = productId;
            this.Text = "Adjust Stock";
            this.Size = new Size(360, 280);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            var lblProd = new Label
            {
                Text = productName,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 87),
                Top = 15, Left = 20, AutoSize = true
            };
            var lblCurrent = new Label
            {
                Text = $"Current stock: {current}",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Top = 42, Left = 20, AutoSize = true
            };

            rbAdd    = new RadioButton { Text = "Add to stock",     Top = 75,  Left = 20, Checked = true, Font = new Font("Segoe UI", 9) };
            rbReduce = new RadioButton { Text = "Reduce from stock", Top = 98,  Left = 20, Font = new Font("Segoe UI", 9) };
            rbSet    = new RadioButton { Text = "Set exact qty",    Top = 121, Left = 20, Font = new Font("Segoe UI", 9) };

            var lblQty = new Label { Text = "Quantity:", Top = 155, Left = 20, AutoSize = true, Font = new Font("Segoe UI", 9) };
            nudQty = new NumericUpDown
            {
                Top = 152, Left = 100, Width = 120, Height = 28,
                Font = new Font("Segoe UI", 10),
                Minimum = 0, Maximum = 99999, DecimalPlaces = 2
            };

            var btnOk = new Button
            {
                Text = "Apply", Top = 195, Left = 80, Width = 100, Height = 35,
                BackColor = Color.FromArgb(34, 139, 87), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK, Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnOk.FlatAppearance.BorderSize = 0;
            var btnCancel = new Button
            {
                Text = "Cancel", Top = 195, Left = 195, Width = 90, Height = 35,
                BackColor = Color.Gray, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.Cancel, Font = new Font("Segoe UI", 10)
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            btnOk.Click += (s, e) =>
            {
                try
                {
                    string op = rbAdd.Checked ? "+@q" : (rbReduce.Checked ? "-@q" : "@q");
                    DatabaseHelper.ExecuteNonQuery(
                        $"UPDATE products SET stock_qty = stock_qty {(rbSet.Checked ? "= @q" : (rbAdd.Checked ? "+ @q" : "- @q"))} WHERE id=@id",
                        new MySqlParameter("@q", nudQty.Value),
                        new MySqlParameter("@id", _productId));
                    this.DialogResult = DialogResult.OK;
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };

            this.Controls.AddRange(new Control[] { lblProd, lblCurrent, rbAdd, rbReduce, rbSet, lblQty, nudQty, btnOk, btnCancel });
        }
    }
}
