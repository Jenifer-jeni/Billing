using MySql.Data.MySqlClient;

namespace GroceryBilling
{
    public class ProductsPanel : Panel
    {
        private TextBox txtName = null!;
        private TextBox txtCategory = null!;
        private ComboBox cboUnit = null!;
        private TextBox txtPurchasePrice = null!;
        private TextBox txtSellingPrice = null!;
        private TextBox txtStockQty = null!;
        private TextBox txtBarcode = null!;
        private Button btnSave = null!;
        private Button btnClear = null!;
        private Button btnDelete = null!;
        private DataGridView grid = null!;
        private int editingId = 0;

        public ProductsPanel()
        {
            this.BackColor = Color.Transparent;
            this.AutoScroll = true;
            BuildUI();
            LoadProducts();
        }

        private void BuildUI()
        {
            // Form card
            var pnlForm = new Panel
            {
                BackColor = Color.White,
                Top = 0,
                Left = 0,
                Width = 480,
                Height = 440,
                Padding = new Padding(20)
            };
            AddShadow(pnlForm);

            var lblHeading = new Label
            {
                Text = "Product Details",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 87),
                AutoSize = true,
                Top = 15, Left = 20
            };

            txtName          = MakeField(pnlForm, "Product Name *",   50,  220);
            txtCategory      = MakeField(pnlForm, "Category",         100, 220);
            cboUnit          = MakeCombo(pnlForm, "Unit",             150, 220);
            txtPurchasePrice = MakeField(pnlForm, "Purchase Price *", 200, 100);
            txtSellingPrice  = MakeField(pnlForm, "Selling Price *",  200, 100, 320);
            txtStockQty      = MakeField(pnlForm, "Stock Qty",        250, 100);
            txtBarcode       = MakeField(pnlForm, "Barcode",          250, 100, 320);

            // Buttons row
            btnSave = new Button
            {
                Text = "💾 Save",
                Top = 310, Left = 20, Width = 130, Height = 38,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(34, 139, 87),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;

            btnClear = new Button
            {
                Text = "↺ Clear",
                Top = 310, Left = 160, Width = 110, Height = 38,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;

            btnDelete = new Button
            {
                Text = "🗑 Delete",
                Top = 310, Left = 280, Width = 120, Height = 38,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = false
            };
            btnDelete.FlatAppearance.BorderSize = 0;

            pnlForm.Controls.AddRange(new Control[] { lblHeading, btnSave, btnClear, btnDelete });

            // Grid card
            var pnlGrid = new Panel
            {
                BackColor = Color.White,
                Top = 0,
                Left = 500,
                Width = 700,
                Height = 440
            };
            AddShadow(pnlGrid);

            var lblList = new Label
            {
                Text = "Product List",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 87),
                AutoSize = true,
                Top = 15, Left = 20
            };

            var txtSearch = new TextBox
            {
                Top = 13, Left = 180, Width = 200, Height = 30,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Search products..."
            };

            grid = new DataGridView
            {
                Top = 50, Left = 10, Width = 680, Height = 380,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            MainDashboard.StyleGrid(grid);

            txtSearch.TextChanged += (s, e) => LoadProducts(txtSearch.Text);
            grid.CellDoubleClick += Grid_CellDoubleClick;

            pnlGrid.Controls.AddRange(new Control[] { lblList, txtSearch, grid });

            this.Controls.AddRange(new Control[] { pnlForm, pnlGrid });

            btnSave.Click  += BtnSave_Click;
            btnClear.Click += (s, e) => ClearForm();
            btnDelete.Click += BtnDelete_Click;
        }

        private TextBox MakeField(Panel parent, string label, int top, int width, int left = 20)
        {
            var lbl = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.Gray,
                AutoSize = true,
                Top = top, Left = left
            };
            var txt = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(248, 249, 250),
                Top = top + 18, Left = left, Width = width - 5
            };
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }

        private ComboBox MakeCombo(Panel parent, string label, int top, int width, int left = 20)
        {
            var lbl = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.Gray,
                AutoSize = true,
                Top = top, Left = left
            };
            var cbo = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(248, 249, 250),
                Top = top + 18, Left = left, Width = width - 5,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbo.Items.AddRange(new object[] { "Kg", "Gram", "Litre", "ML", "Pkt", "Dozen", "Piece", "Bundle" });
            cbo.SelectedIndex = 0;
            parent.Controls.Add(lbl);
            parent.Controls.Add(cbo);
            return cbo;
        }

        private void AddShadow(Panel p)
        {
            p.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, p.ClientRectangle,
                    Color.FromArgb(220, 220, 220), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(220, 220, 220), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(220, 220, 220), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(220, 220, 220), 1, ButtonBorderStyle.Solid);
            };
        }

        private void LoadProducts(string search = "")
        {
            try
            {
                string sql = @"SELECT id AS ID, name AS Name, category AS Category,
                               unit AS Unit, purchase_price AS 'Purchase ₹', 
                               selling_price AS 'Selling ₹', stock_qty AS 'Stock',
                               barcode AS Barcode FROM products";
                if (!string.IsNullOrEmpty(search))
                    sql += " WHERE name LIKE @s OR category LIKE @s OR barcode LIKE @s";
                sql += " ORDER BY name";
                var dt = string.IsNullOrEmpty(search)
                    ? DatabaseHelper.ExecuteQuery(sql)
                    : DatabaseHelper.ExecuteQuery(sql, new MySqlParameter("@s", $"%{search}%"));
                grid.DataSource = dt;
                if (grid.Columns.Count > 0)
                    grid.Columns[0].Visible = false; // hide ID
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = grid.Rows[e.RowIndex];
            editingId = Convert.ToInt32(((System.Data.DataRowView)row.DataBoundItem!)["ID"]);

            try
            {
                var dt = DatabaseHelper.ExecuteQuery(
                    "SELECT * FROM products WHERE id=@id", new MySqlParameter("@id", editingId));
                if (dt.Rows.Count == 0) return;
                var dr = dt.Rows[0];
                txtName.Text          = dr["name"].ToString()!;
                txtCategory.Text      = dr["category"].ToString()!;
                cboUnit.Text          = dr["unit"].ToString()!;
                txtPurchasePrice.Text = dr["purchase_price"].ToString()!;
                txtSellingPrice.Text  = dr["selling_price"].ToString()!;
                txtStockQty.Text      = dr["stock_qty"].ToString()!;
                txtBarcode.Text       = dr["barcode"].ToString()!;
                btnSave.Text          = "✏️ Update";
                btnDelete.Visible     = true;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { MessageBox.Show("Product name is required."); return; }
            if (!decimal.TryParse(txtPurchasePrice.Text, out decimal pp))
            { MessageBox.Show("Invalid purchase price."); return; }
            if (!decimal.TryParse(txtSellingPrice.Text, out decimal sp))
            { MessageBox.Show("Invalid selling price."); return; }
            decimal qty = 0;
            decimal.TryParse(txtStockQty.Text, out qty);

            try
            {
                if (editingId == 0)
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "INSERT INTO products (name,category,unit,purchase_price,selling_price,stock_qty,barcode) VALUES(@n,@c,@u,@pp,@sp,@q,@b)",
                        new MySqlParameter("@n", txtName.Text.Trim()),
                        new MySqlParameter("@c", txtCategory.Text.Trim()),
                        new MySqlParameter("@u", cboUnit.Text),
                        new MySqlParameter("@pp", pp),
                        new MySqlParameter("@sp", sp),
                        new MySqlParameter("@q", qty),
                        new MySqlParameter("@b", txtBarcode.Text.Trim()));
                    MessageBox.Show("Product saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE products SET name=@n,category=@c,unit=@u,purchase_price=@pp,selling_price=@sp,stock_qty=@q,barcode=@b WHERE id=@id",
                        new MySqlParameter("@n", txtName.Text.Trim()),
                        new MySqlParameter("@c", txtCategory.Text.Trim()),
                        new MySqlParameter("@u", cboUnit.Text),
                        new MySqlParameter("@pp", pp),
                        new MySqlParameter("@sp", sp),
                        new MySqlParameter("@q", qty),
                        new MySqlParameter("@b", txtBarcode.Text.Trim()),
                        new MySqlParameter("@id", editingId));
                    MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                ClearForm();
                LoadProducts();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (editingId == 0) return;
            if (MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM products WHERE id=@id", new MySqlParameter("@id", editingId));
                MessageBox.Show("Product deleted.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadProducts();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void ClearForm()
        {
            editingId = 0;
            txtName.Clear(); txtCategory.Clear();
            txtPurchasePrice.Clear(); txtSellingPrice.Clear();
            txtStockQty.Clear(); txtBarcode.Clear();
            cboUnit.SelectedIndex = 0;
            btnSave.Text = "💾 Save";
            btnDelete.Visible = false;
        }
    }
}
