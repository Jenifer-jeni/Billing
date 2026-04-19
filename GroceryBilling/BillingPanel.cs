using MySql.Data.MySqlClient;
using System.Data;

namespace GroceryBilling
{
    public class BillingPanel : Panel
    {
        // Cart
        private DataTable cartTable = null!;
        private DataGridView gridCart = null!;

        // Product search
        private TextBox txtProductSearch = null!;
        private ListBox lstProducts = null!;
        private DataTable allProducts = null!;

        // Qty & add
        private NumericUpDown nudQty = null!;
        private Label lblUnit = null!;
        private Label lblPrice = null!;
        private Button btnAddToCart = null!;

        // Bill details
        private TextBox txtCustomerName = null!;
        private TextBox txtCustomerPhone = null!;
        private TextBox txtDiscount = null!;

        // Totals
        private Label lblSubtotal = null!;
        private Label lblDiscountAmt = null!;
        private Label lblNetTotal = null!;
        private Label lblBillNo = null!;
        private TextBox txtPaidAmount = null!;
        private Label lblChange = null!;

        private int selectedProductId = 0;
        private decimal selectedPrice = 0;
        private decimal selectedPurchasePrice = 0;

        public BillingPanel()
        {
            this.BackColor = Color.Transparent;
            this.AutoScroll = true;
            InitCart();
            BuildUI();
            LoadProducts();
            GenerateBillNo();
        }

        private void InitCart()
        {
            cartTable = new DataTable();
            cartTable.Columns.Add("ProdId", typeof(int));
            cartTable.Columns.Add("Product", typeof(string));
            cartTable.Columns.Add("Qty", typeof(decimal));
            cartTable.Columns.Add("Unit", typeof(string));
            cartTable.Columns.Add("Price", typeof(decimal));
            cartTable.Columns.Add("CostPrice", typeof(decimal));
            cartTable.Columns.Add("Total", typeof(decimal));
        }

        private void BuildUI()
        {
            // ── LEFT: Product Selection ────────────────────────────────────
            var pnlLeft = new Panel
            {
                Top = 0, Left = 0, Width = 380, Height = 620,
                BackColor = Color.White
            };

            var lblProdSearch = new Label
            {
                Text = "Add Product to Cart",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 87),
                Top = 12, Left = 15, AutoSize = true
            };

            txtProductSearch = new TextBox
            {
                Top = 42, Left = 15, Width = 348, Height = 28,
                Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Search product name or barcode..."
            };

            lstProducts = new ListBox
            {
                Top = 75, Left = 15, Width = 348, Height = 195,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                HorizontalScrollbar = true
            };

            var pnlProductDetail = new Panel
            {
                Top = 278, Left = 15, Width = 348, Height = 100,
                BackColor = Color.FromArgb(245, 252, 248),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblPriceLabel = new Label
            {
                Text = "Selling Price:", Font = new Font("Segoe UI", 9), ForeColor = Color.Gray,
                Top = 8, Left = 10, AutoSize = true
            };
            lblPrice = new Label
            {
                Text = "₹0.00", Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 87), Top = 8, Left = 120, AutoSize = true
            };
            var lblUnitLbl = new Label
            {
                Text = "Unit:", Font = new Font("Segoe UI", 9), ForeColor = Color.Gray,
                Top = 42, Left = 10, AutoSize = true
            };
            lblUnit = new Label
            {
                Text = "-", Font = new Font("Segoe UI", 10), ForeColor = Color.Black,
                Top = 42, Left = 120, AutoSize = true
            };
            var lblQtyLbl = new Label
            {
                Text = "Quantity:", Font = new Font("Segoe UI", 9), ForeColor = Color.Gray,
                Top = 68, Left = 10, AutoSize = true
            };
            nudQty = new NumericUpDown
            {
                Top = 65, Left = 120, Width = 80, Height = 26,
                Font = new Font("Segoe UI", 10), Minimum = (decimal)0.25, Maximum = 9999,
                DecimalPlaces = 2, Value = 1, Increment = (decimal)0.5
            };

            pnlProductDetail.Controls.AddRange(new Control[] { lblPriceLabel, lblPrice, lblUnitLbl, lblUnit, lblQtyLbl, nudQty });

            btnAddToCart = new Button
            {
                Text = "➕ Add to Cart",
                Top = 385, Left = 15, Width = 348, Height = 40,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(34, 139, 87),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnAddToCart.FlatAppearance.BorderSize = 0;

            // Customer
            var lblCust = new Label
            {
                Text = "Customer Details", Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 87), Top = 438, Left = 15, AutoSize = true
            };
            var lblCustName = new Label
            {
                Text = "Name:", Font = new Font("Segoe UI", 8), ForeColor = Color.Gray,
                Top = 463, Left = 15, AutoSize = true
            };
            txtCustomerName = new TextBox
            {
                Top = 460, Left = 75, Width = 288, Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "Customer name (optional)"
            };
            var lblCustPhone = new Label
            {
                Text = "Phone:", Font = new Font("Segoe UI", 8), ForeColor = Color.Gray,
                Top = 493, Left = 15, AutoSize = true
            };
            txtCustomerPhone = new TextBox
            {
                Top = 490, Left = 75, Width = 288, Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "Phone number (optional)"
            };

            pnlLeft.Controls.AddRange(new Control[] { lblProdSearch, txtProductSearch, lstProducts,
                pnlProductDetail, btnAddToCart, lblCust, lblCustName, txtCustomerName, lblCustPhone, txtCustomerPhone });

            // ── CENTER: Cart ───────────────────────────────────────────────
            var pnlCenter = new Panel
            {
                Top = 0, Left = 390, Width = 580, Height = 690,
                BackColor = Color.White
            };

            lblBillNo = new Label
            {
                Text = "Bill No: ---",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Gray, Top = 12, Left = 15, AutoSize = true
            };

            var lblCart = new Label
            {
                Text = "Shopping Cart",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 87),
                Top = 12, Left = 140, AutoSize = true
            };

            var btnRemove = new Button
            {
                Text = "🗑 Remove Item", Top = 8, Left = 390, Width = 130, Height = 30,
                Font = new Font("Segoe UI", 8), BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnRemove.FlatAppearance.BorderSize = 0;

            var btnClear = new Button
            {
                Text = "✖ Clear Cart", Top = 8, Left = 530, Width = 110, Height = 30,
                Font = new Font("Segoe UI", 8), BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;

            gridCart = new DataGridView
            {
                Top = 45, Left = 10, Width = 558, Height = 360,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, AllowUserToAddRows = false,
                ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            MainDashboard.StyleGrid(gridCart);

            // Totals
            var pnlTotals = new Panel
            {
                Top = 415, Left = 10, Width = 558, Height = 200,
                BackColor = Color.FromArgb(245, 252, 248),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblDiscLbl = new Label { Text = "Discount (₹):", Top = 12, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 9), ForeColor = Color.Gray };
            txtDiscount = new TextBox { Top = 9, Left = 130, Width = 100, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle, Text = "0" };
            var lblPaidLbl = new Label { Text = "Paid Amount:", Top = 45, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 9), ForeColor = Color.Gray };
            txtPaidAmount = new TextBox { Top = 42, Left = 130, Width = 100, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle, Text = "0" };
            var lblChgLbl = new Label { Text = "Change:", Top = 78, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 9), ForeColor = Color.Gray };
            lblChange = new Label { Text = "₹0.00", Top = 78, Left = 130, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DarkBlue };

            var sep = new Panel { Top = 98, Left = 0, Width = 558, Height = 1, BackColor = Color.FromArgb(200, 230, 210) };

            var lblSubLbl = new Label { Text = "Subtotal:", Top = 108, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 9), ForeColor = Color.Gray };
            lblSubtotal = new Label { Text = "₹0.00", Top = 108, Left = 130, AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = Color.Black };
            var lblDiscAmtLbl = new Label { Text = "Discount:", Top = 130, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 9), ForeColor = Color.Gray };
            lblDiscountAmt = new Label { Text = "₹0.00", Top = 130, Left = 130, AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = Color.Crimson };
            var lblNetLbl = new Label { Text = "NET TOTAL:", Top = 152, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.Black };
            lblNetTotal = new Label { Text = "₹0.00", Top = 150, Left = 130, AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(34, 139, 87) };

            pnlTotals.Controls.AddRange(new Control[] { lblDiscLbl, txtDiscount, lblPaidLbl, txtPaidAmount, lblChgLbl, lblChange,
                sep, lblSubLbl, lblSubtotal, lblDiscAmtLbl, lblDiscountAmt, lblNetLbl, lblNetTotal });

            var btnGenerateBill = new Button
            {
                Text = "✅ Generate Bill & Print",
                Top = 630, Left = 10, Width = 558, Height = 46,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(34, 139, 87),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnGenerateBill.FlatAppearance.BorderSize = 0;

            pnlCenter.Controls.AddRange(new Control[] { lblBillNo, lblCart, btnRemove, btnClear, gridCart, pnlTotals, btnGenerateBill });

            this.Controls.AddRange(new Control[] { pnlLeft, pnlCenter });

            // Events
            txtProductSearch.TextChanged += (s, e) => FilterProducts();
            lstProducts.SelectedIndexChanged += LstProducts_SelectedIndexChanged;
            btnAddToCart.Click += BtnAddToCart_Click;
            btnRemove.Click += (s, e) => RemoveCartItem();
            btnClear.Click += (s, e) => { cartTable.Clear(); UpdateTotals(); };
            txtDiscount.TextChanged += (s, e) => UpdateTotals();
            txtPaidAmount.TextChanged += (s, e) => UpdateChange();
            btnGenerateBill.Click += BtnGenerateBill_Click;
        }

        private void LoadProducts()
        {
            allProducts = DatabaseHelper.ExecuteQuery(
                "SELECT id, name, unit, selling_price, purchase_price, stock_qty FROM products ORDER BY name");
            FilterProducts();
        }

        private void FilterProducts()
        {
            lstProducts.Items.Clear();
            string q = txtProductSearch.Text.ToLower();
            foreach (DataRow dr in allProducts.Rows)
            {
                string name = dr["name"].ToString()!;
                if (string.IsNullOrEmpty(q) || name.ToLower().Contains(q))
                    lstProducts.Items.Add($"{name} - ₹{dr["selling_price"]} ({dr["unit"]}) [Stock:{dr["stock_qty"]}]");
            }
        }

        private void LstProducts_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int idx = lstProducts.SelectedIndex;
            if (idx < 0) return;

            // Map to allProducts filtered rows
            string q = txtProductSearch.Text.ToLower();
            var filtered = allProducts.AsEnumerable()
                .Where(r => string.IsNullOrEmpty(q) || r["name"].ToString()!.ToLower().Contains(q))
                .ToArray();

            if (idx >= filtered.Length) return;
            var dr = filtered[idx];
            selectedProductId      = Convert.ToInt32(dr["id"]);
            selectedPrice          = Convert.ToDecimal(dr["selling_price"]);
            selectedPurchasePrice  = Convert.ToDecimal(dr["purchase_price"]);
            lblPrice.Text = $"₹{selectedPrice:N2}";
            lblUnit.Text  = dr["unit"].ToString()!;
            nudQty.Value  = 1;
        }

        private void BtnAddToCart_Click(object? sender, EventArgs e)
        {
            if (selectedProductId == 0) { MessageBox.Show("Please select a product."); return; }
            decimal qty = nudQty.Value;

            // Check stock
            var stockRow = allProducts.AsEnumerable().FirstOrDefault(r => Convert.ToInt32(r["id"]) == selectedProductId);
            if (stockRow != null)
            {
                decimal available = Convert.ToDecimal(stockRow["stock_qty"]);
                if (qty > available)
                {
                    MessageBox.Show($"Only {available} in stock!", "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Check if already in cart
            var existing = cartTable.AsEnumerable().FirstOrDefault(r => Convert.ToInt32(r["ProdId"]) == selectedProductId);
            if (existing != null)
            {
                existing["Qty"] = Convert.ToDecimal(existing["Qty"]) + qty;
                existing["Total"] = Convert.ToDecimal(existing["Qty"]) * selectedPrice;
            }
            else
            {
                string prodName = lstProducts.SelectedItem?.ToString()?.Split('-')[0].Trim() ?? "";
                cartTable.Rows.Add(selectedProductId, prodName, qty, lblUnit.Text, selectedPrice, selectedPurchasePrice, qty * selectedPrice);
            }

            UpdateTotals();
            gridCart.DataSource = null;
            gridCart.DataSource = cartTable;
            HideCartColumns();
        }

        private void HideCartColumns()
        {
            if (gridCart.Columns.Contains("ProdId"))   gridCart.Columns["ProdId"]!.Visible = false;
            if (gridCart.Columns.Contains("CostPrice")) gridCart.Columns["CostPrice"]!.Visible = false;
        }

        private void RemoveCartItem()
        {
            if (gridCart.SelectedRows.Count == 0) return;
            int idx = gridCart.SelectedRows[0].Index;
            cartTable.Rows[idx].Delete();
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal sub = cartTable.AsEnumerable().Where(r => r.RowState != DataRowState.Deleted)
                .Sum(r => Convert.ToDecimal(r["Total"]));
            decimal.TryParse(txtDiscount.Text, out decimal disc);
            decimal net = sub - disc;
            if (net < 0) net = 0;
            lblSubtotal.Text    = $"₹{sub:N2}";
            lblDiscountAmt.Text = $"₹{disc:N2}";
            lblNetTotal.Text    = $"₹{net:N2}";
            UpdateChange();
        }

        private void UpdateChange()
        {
            decimal.TryParse(txtPaidAmount.Text, out decimal paid);
            decimal.TryParse(txtDiscount.Text, out decimal disc);
            decimal sub = cartTable.AsEnumerable().Where(r => r.RowState != DataRowState.Deleted)
                .Sum(r => Convert.ToDecimal(r["Total"]));
            decimal net = sub - disc;
            if (net <= 0 || paid == 0)
            {
                lblChange.Text = "—";
                lblChange.ForeColor = Color.Gray;
            }
            else if (paid < net)
            {
                decimal due = net - paid;
                lblChange.Text = $"Balance Due: ₹{due:N2}";
                lblChange.ForeColor = Color.OrangeRed;
            }
            else
            {
                decimal change = paid - net;
                lblChange.Text = $"₹{change:N2}";
                lblChange.ForeColor = Color.DarkGreen;
            }
        }

        private void GenerateBillNo()
        {
            string billNo = $"BILL{DateTime.Now:yyyyMMddHHmmss}";
            lblBillNo.Text = $"Bill No: {billNo}";
        }

        private void BtnGenerateBill_Click(object? sender, EventArgs e)
        {
            var activeRows = cartTable.AsEnumerable().Where(r => r.RowState != DataRowState.Deleted).ToList();
            if (activeRows.Count == 0) { MessageBox.Show("Cart is empty!"); return; }

            decimal.TryParse(txtDiscount.Text, out decimal disc);
            decimal sub = activeRows.Sum(r => Convert.ToDecimal(r["Total"]));
            decimal net = sub - disc;
            decimal.TryParse(txtPaidAmount.Text, out decimal paid);
            string billNo = lblBillNo.Text.Replace("Bill No: ", "").Trim();

            try
            {
                // Insert bill
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO bills (bill_no,customer_name,customer_phone,total_amount,discount,net_amount,paid_amount) VALUES(@bn,@cn,@cp,@ta,@d,@na,@pa)",
                    new MySqlParameter("@bn", billNo),
                    new MySqlParameter("@cn", txtCustomerName.Text.Trim()),
                    new MySqlParameter("@cp", txtCustomerPhone.Text.Trim()),
                    new MySqlParameter("@ta", sub),
                    new MySqlParameter("@d", disc),
                    new MySqlParameter("@na", net),
                    new MySqlParameter("@pa", paid));

                var billId = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT LAST_INSERT_ID()"));

                foreach (var row in activeRows)
                {
                    int pid         = Convert.ToInt32(row["ProdId"]);
                    decimal qty     = Convert.ToDecimal(row["Qty"]);
                    decimal price   = Convert.ToDecimal(row["Price"]);
                    decimal cost    = Convert.ToDecimal(row["CostPrice"]);
                    decimal total   = Convert.ToDecimal(row["Total"]);
                    string pname    = row["Product"].ToString()!;

                    DatabaseHelper.ExecuteNonQuery(
                        "INSERT INTO bill_items (bill_id,product_id,product_name,qty,unit_price,purchase_price,total) VALUES(@bi,@pi,@pn,@q,@up,@pp,@t)",
                        new MySqlParameter("@bi", billId),
                        new MySqlParameter("@pi", pid),
                        new MySqlParameter("@pn", pname),
                        new MySqlParameter("@q", qty),
                        new MySqlParameter("@up", price),
                        new MySqlParameter("@pp", cost),
                        new MySqlParameter("@t", total));

                    // Deduct stock
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE products SET stock_qty = stock_qty - @q WHERE id=@id",
                        new MySqlParameter("@q", qty),
                        new MySqlParameter("@id", pid));
                }

                // Show receipt
                ShowReceipt(billNo, txtCustomerName.Text, sub, disc, net, paid, activeRows);

                // Reset
                cartTable.Clear();
                gridCart.DataSource = null;
                gridCart.DataSource = cartTable;
                UpdateTotals();
                txtCustomerName.Clear(); txtCustomerPhone.Clear(); txtDiscount.Text = "0"; txtPaidAmount.Text = "0";
                GenerateBillNo();
                LoadProducts(); // refresh stock display
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating bill: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowReceipt(string billNo, string customer, decimal sub, decimal disc, decimal net, decimal paid, List<DataRow> items)
        {
            var receipt = new Form
            {
                Text = "Receipt - " + billNo, Size = new Size(420, 650),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White
            };

            var rtf = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Courier New", 9),
                ReadOnly = true, BackColor = Color.White, BorderStyle = BorderStyle.None
            };

            var lines = new System.Text.StringBuilder();
            lines.AppendLine("=========================================");
            lines.AppendLine("            New Ragul Store              ");
            lines.AppendLine("            Your Trusted Shop            ");
            lines.AppendLine("=========================================");
            lines.AppendLine($"Bill No : {billNo}");
            lines.AppendLine($"Date    : {DateTime.Now:dd-MMM-yyyy  HH:mm}");
            if (!string.IsNullOrEmpty(customer))
                lines.AppendLine($"Customer: {customer}");
            lines.AppendLine("-----------------------------------------");
            lines.AppendLine($"{"Item",-22} {"Qty",5} {"Price",7} {"Total",8}");
            lines.AppendLine("-----------------------------------------");
            foreach (var r in items)
            {
                string name = r["Product"].ToString()!;
                if (name.Length > 22) name = name[..22];
                lines.AppendLine($"{name,-22} {Convert.ToDecimal(r["Qty"]),5:N1} {Convert.ToDecimal(r["Price"]),7:N2} {Convert.ToDecimal(r["Total"]),8:N2}");
            }
            lines.AppendLine("-----------------------------------------");
            lines.AppendLine($"{"Subtotal",-30} {sub,9:N2}");
            lines.AppendLine($"{"Discount",-30} -{disc,8:N2}");
            lines.AppendLine($"{"NET TOTAL",-30} {net,9:N2}");
            lines.AppendLine($"{"Paid",-30} {paid,9:N2}");
            if (paid <= 0)
                lines.AppendLine($"{"Change",-30} {"---",9}");
            else if (paid < net)
                lines.AppendLine($"{"Balance Due",-30} {(net - paid),9:N2}");
            else
                lines.AppendLine($"{"Change",-30} {(paid - net),9:N2}");
            lines.AppendLine("=========================================");
            lines.AppendLine("       Thank you for shopping with us!   ");
            lines.AppendLine("=========================================");

            rtf.Text = lines.ToString();

            var btnPrint = new Button
            {
                Text = "🖨 Print", Dock = DockStyle.Bottom, Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(34, 139, 87), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += (s, e) =>
            {
                var pd = new System.Drawing.Printing.PrintDocument();
                string text = rtf.Text;
                pd.PrintPage += (ps, pe) =>
                {
                    pe.Graphics!.DrawString(text,
                        new Font("Courier New", 9),
                        Brushes.Black,
                        pe.MarginBounds.Left,
                        pe.MarginBounds.Top);
                };
                var dlg = new PrintDialog { Document = pd };
                if (dlg.ShowDialog() == DialogResult.OK)
                    pd.Print();
            };

            receipt.Controls.Add(rtf);
            receipt.Controls.Add(btnPrint);
            receipt.ShowDialog();
        }
    }
}
