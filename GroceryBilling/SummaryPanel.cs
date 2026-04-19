using System.Data;

namespace GroceryBilling
{
    public class SummaryPanel : Panel
    {
        private DataGridView gridSummary = null!;
        private DateTimePicker dtpFrom = null!, dtpTo = null!;
        private Label lblTotalSales = null!, lblTotalCost = null!, lblGrossProfit = null!;
        private Label lblNetProfit = null!, lblTotalBills = null!, lblTotalDiscount = null!;
        private ComboBox cboGroupBy = null!;

        public SummaryPanel()
        {
            this.BackColor = Color.Transparent;
            BuildUI();
            LoadSummary();
        }

        private void BuildUI()
        {
            // Filter bar
            var pnlFilter = new Panel { Top = 0, Left = 0, Width = 1100, Height = 50, BackColor = Color.Transparent };

            var lblFrom = new Label { Text = "From:", Top = 14, Left = 0, AutoSize = true, Font = new Font("Segoe UI", 9), ForeColor = Color.Gray };
            dtpFrom = new DateTimePicker { Top = 10, Left = 45, Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddMonths(-1) };
            var lblTo = new Label { Text = "To:", Top = 14, Left = 198, AutoSize = true, Font = new Font("Segoe UI", 9), ForeColor = Color.Gray };
            dtpTo = new DateTimePicker { Top = 10, Left = 220, Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Now };

            var lblGroup = new Label { Text = "Group by:", Top = 14, Left = 375, AutoSize = true, Font = new Font("Segoe UI", 9), ForeColor = Color.Gray };
            cboGroupBy = new ComboBox { Top = 10, Left = 440, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            cboGroupBy.Items.AddRange(new object[] { "By Day", "By Week", "By Month", "By Product" });
            cboGroupBy.SelectedIndex = 0;

            var btnApply = new Button
            {
                Text = "Apply", Top = 8, Left = 575, Width = 90, Height = 32,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(34, 139, 87), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnApply.FlatAppearance.BorderSize = 0;

            var btnToday = new Button { Text = "Today", Top = 8, Left = 675, Width = 75, Height = 32, Font = new Font("Segoe UI", 9), BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnToday.FlatAppearance.BorderSize = 0;
            var btnThisMonth = new Button { Text = "This Month", Top = 8, Left = 758, Width = 95, Height = 32, Font = new Font("Segoe UI", 9), BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnThisMonth.FlatAppearance.BorderSize = 0;

            pnlFilter.Controls.AddRange(new Control[] { lblFrom, dtpFrom, lblTo, dtpTo, lblGroup, cboGroupBy, btnApply, btnToday, btnThisMonth });

            // Summary Cards
            var pnlCards = new Panel { Top = 58, Left = 0, Width = 1100, Height = 100, BackColor = Color.Transparent };

            lblTotalBills    = AddCard(pnlCards, 0,   "Total Bills",     "0",    Color.FromArgb(52, 152, 219));
            lblTotalSales    = AddCard(pnlCards, 185, "Total Sales",     "₹0",   Color.FromArgb(34, 139, 87));
            lblTotalCost     = AddCard(pnlCards, 370, "Total Cost",      "₹0",   Color.FromArgb(155, 89, 182));
            lblGrossProfit   = AddCard(pnlCards, 555, "Gross Profit",    "₹0",   Color.FromArgb(230, 126, 34));
            lblTotalDiscount = AddCard(pnlCards, 740, "Total Discount",  "₹0",   Color.FromArgb(149, 165, 166));
            lblNetProfit     = AddCard(pnlCards, 925, "Net Profit",      "₹0",   Color.FromArgb(39, 174, 96));

            // Grid
            var pnlGrid = new Panel
            {
                Top = 166, Left = 0, Width = 1100, Height = 420,
                BackColor = Color.White
            };

            var lblGridTitle = new Label
            {
                Text = "Detailed Report",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 87),
                Top = 10, Left = 15, AutoSize = true
            };

            gridSummary = new DataGridView
            {
                Top = 42, Left = 10, Width = 1078, Height = 370,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, AllowUserToAddRows = false,
                ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            MainDashboard.StyleGrid(gridSummary);

            pnlGrid.Controls.AddRange(new Control[] { lblGridTitle, gridSummary });

            this.Controls.AddRange(new Control[] { pnlFilter, pnlCards, pnlGrid });

            btnApply.Click += (s, e) => LoadSummary();
            btnToday.Click += (s, e) => { dtpFrom.Value = DateTime.Today; dtpTo.Value = DateTime.Today; LoadSummary(); };
            btnThisMonth.Click += (s, e) => { dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); dtpTo.Value = DateTime.Today; LoadSummary(); };
            cboGroupBy.SelectedIndexChanged += (s, e) => LoadSummary();
        }

        private Label AddCard(Panel parent, int left, string title, string value, Color color)
        {
            var card = new Panel { Top = 5, Left = left, Width = 175, Height = 85, BackColor = Color.White };
            card.Paint += (s, e) => e.Graphics.FillRectangle(new SolidBrush(color), 0, 0, 6, card.Height);

            var lblVal = new Label
            {
                Text = value, Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 40, 60), Left = 14, Top = 12, AutoSize = true
            };
            var lblTitle = new Label
            {
                Text = title, Font = new Font("Segoe UI", 8), ForeColor = Color.Gray,
                Left = 14, Top = 50, AutoSize = true
            };
            card.Controls.AddRange(new Control[] { lblVal, lblTitle });
            parent.Controls.Add(card);
            return lblVal;
        }

        private void LoadSummary()
        {
            try
            {
                string from = dtpFrom.Value.ToString("yyyy-MM-dd");
                string to   = dtpTo.Value.ToString("yyyy-MM-dd 23:59:59");

                // Totals
                var totalBills   = DatabaseHelper.ExecuteScalar($"SELECT COUNT(*) FROM bills WHERE bill_date BETWEEN '{from}' AND '{to}'") ?? 0;
                var totalSales   = DatabaseHelper.ExecuteScalar($"SELECT IFNULL(SUM(net_amount),0) FROM bills WHERE bill_date BETWEEN '{from}' AND '{to}'") ?? 0m;
                var totalDisc    = DatabaseHelper.ExecuteScalar($"SELECT IFNULL(SUM(discount),0) FROM bills WHERE bill_date BETWEEN '{from}' AND '{to}'") ?? 0m;
                var totalCost    = DatabaseHelper.ExecuteScalar(
                    $"SELECT IFNULL(SUM(bi.purchase_price * bi.qty),0) FROM bill_items bi " +
                    $"INNER JOIN bills b ON b.id=bi.bill_id WHERE b.bill_date BETWEEN '{from}' AND '{to}'") ?? 0m;

                decimal sales  = Convert.ToDecimal(totalSales);
                decimal cost   = Convert.ToDecimal(totalCost);
                decimal disc   = Convert.ToDecimal(totalDisc);
                decimal profit = sales - cost;

                lblTotalBills.Text    = totalBills.ToString()!;
                lblTotalSales.Text    = $"₹{sales:N2}";
                lblTotalCost.Text     = $"₹{cost:N2}";
                lblTotalDiscount.Text = $"₹{disc:N2}";
                lblGrossProfit.Text   = $"₹{profit:N2}";
                lblNetProfit.Text     = $"₹{profit:N2}";
                lblGrossProfit.ForeColor = profit >= 0 ? Color.FromArgb(30, 40, 60) : Color.Red;
                lblNetProfit.ForeColor   = profit >= 0 ? Color.FromArgb(30, 40, 60) : Color.Red;

                // Detail grid
                DataTable dt;
                if (cboGroupBy.SelectedIndex == 3)
                {
                    // By product
                    dt = DatabaseHelper.ExecuteQuery(
                        $"SELECT bi.product_name AS 'Product', " +
                        $"SUM(bi.qty) AS 'Qty Sold', " +
                        $"SUM(bi.total) AS 'Revenue ₹', " +
                        $"SUM(bi.purchase_price * bi.qty) AS 'Cost ₹', " +
                        $"SUM(bi.total) - SUM(bi.purchase_price * bi.qty) AS 'Profit ₹' " +
                        $"FROM bill_items bi INNER JOIN bills b ON b.id=bi.bill_id " +
                        $"WHERE b.bill_date BETWEEN '{from}' AND '{to}' " +
                        $"GROUP BY bi.product_name ORDER BY `Profit ₹` DESC");
                }
                else if (cboGroupBy.SelectedIndex == 2)
                {
                    // By month
                    dt = DatabaseHelper.ExecuteQuery(
                        $"SELECT DATE_FORMAT(bill_date,'%Y-%m') AS 'Month', COUNT(*) AS 'Bills', " +
                        $"SUM(net_amount) AS 'Sales ₹', SUM(discount) AS 'Discount ₹' " +
                        $"FROM bills WHERE bill_date BETWEEN '{from}' AND '{to}' " +
                        $"GROUP BY `Month` ORDER BY `Month` DESC");
                }
                else if (cboGroupBy.SelectedIndex == 1)
                {
                    // By week
                    dt = DatabaseHelper.ExecuteQuery(
                        $"SELECT YEARWEEK(bill_date,1) AS 'YearWeek', COUNT(*) AS 'Bills', " +
                        $"SUM(net_amount) AS 'Sales ₹', SUM(discount) AS 'Discount ₹' " +
                        $"FROM bills WHERE bill_date BETWEEN '{from}' AND '{to}' " +
                        $"GROUP BY `YearWeek` ORDER BY `YearWeek` DESC");
                }
                else
                {
                    // By day
                    dt = DatabaseHelper.ExecuteQuery(
                        $"SELECT DATE(bill_date) AS 'Date', COUNT(*) AS 'Bills', " +
                        $"SUM(total_amount) AS 'Subtotal ₹', SUM(discount) AS 'Discount ₹', " +
                        $"SUM(net_amount) AS 'Net Sales ₹' " +
                        $"FROM bills WHERE bill_date BETWEEN '{from}' AND '{to}' " +
                        $"GROUP BY DATE(bill_date) ORDER BY `Date` DESC");
                }

                gridSummary.DataSource = dt;

                // Color profit column
                foreach (DataGridViewColumn col in gridSummary.Columns)
                {
                    if (col.HeaderText.Contains("Profit"))
                    {
                        foreach (DataGridViewRow row in gridSummary.Rows)
                        {
                            if (row.Cells[col.Index].Value == null) continue;
                            decimal v = Convert.ToDecimal(row.Cells[col.Index].Value);
                            row.Cells[col.Index].Style.ForeColor = v >= 0 ? Color.DarkGreen : Color.Red;
                            row.Cells[col.Index].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading summary: " + ex.Message);
            }
        }
    }
}
