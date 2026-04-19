namespace GroceryBilling
{
    public class MainDashboard : Form
    {
        private Panel pnlSidebar = null!;
        private Panel pnlContent = null!;
        private Panel pnlHeader = null!;
        private Label lblPageTitle = null!;
        private Button? activeNavBtn;

        // Nav buttons
        private Button btnNavDashboard = null!;
        private Button btnNavProducts = null!;
        private Button btnNavStock = null!;
        private Button btnNavBilling = null!;
        private Button btnNavSummary = null!;
        private Button btnNavLogout = null!;

        public MainDashboard()
        {
            InitializeComponents();
            ShowPanel(CreateDashboardHome(), btnNavDashboard, "Dashboard");
        }

        private void InitializeComponents()
        {
            this.Text = "New Ragul Store - Grocery Billing System";
            this.Size = new Size(1280, 780);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.MinimumSize = new Size(1100, 650);

            // ── SIDEBAR ─────────────────────────────────────────
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(24, 32, 48)
            };

            var lblBrand = new Label
            {
                Text = "🛒 New Ragul Store",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 65,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblAdminTag = new Label
            {
                Text = "ADMIN PANEL",
                Font = new Font("Segoe UI", 7, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 140, 170),
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var pnlDivider = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Color.FromArgb(45, 55, 75)
            };

            btnNavDashboard = CreateNavButton("  🏠  Dashboard", true);
            btnNavProducts  = CreateNavButton("  📦  Add Products", false);
            btnNavStock     = CreateNavButton("  📊  Stock Management", false);
            btnNavBilling   = CreateNavButton("  🧾  Billing", false);
            btnNavSummary   = CreateNavButton("  💰  Profit & Loss", false);

            // Logout at bottom
            btnNavLogout = new Button
            {
                Text = "  🚪  Logout",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(255, 100, 100),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                Dock = DockStyle.Bottom,
                Height = 45
            };
            btnNavLogout.FlatAppearance.BorderSize = 0;

            btnNavDashboard.Click += (s, e) => ShowPanel(CreateDashboardHome(), btnNavDashboard, "Dashboard");
            btnNavProducts.Click  += (s, e) => ShowPanel(new ProductsPanel(), btnNavProducts, "Add Products");
            btnNavStock.Click     += (s, e) => ShowPanel(new StockPanel(), btnNavStock, "Stock Management");
            btnNavBilling.Click   += (s, e) => ShowPanel(new BillingPanel(), btnNavBilling, "Billing");
            btnNavSummary.Click   += (s, e) => ShowPanel(new SummaryPanel(), btnNavSummary, "Profit & Loss Summary");
            btnNavLogout.Click    += BtnLogout_Click;

            pnlSidebar.Controls.Add(btnNavLogout);
            pnlSidebar.Controls.Add(btnNavSummary);
            pnlSidebar.Controls.Add(btnNavBilling);
            pnlSidebar.Controls.Add(btnNavStock);
            pnlSidebar.Controls.Add(btnNavProducts);
            pnlSidebar.Controls.Add(btnNavDashboard);
            pnlSidebar.Controls.Add(pnlDivider);
            pnlSidebar.Controls.Add(lblAdminTag);
            pnlSidebar.Controls.Add(lblBrand);

            // ── HEADER ──────────────────────────────────────────
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White
            };
            pnlHeader.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(new Pen(Color.FromArgb(230, 230, 230), 1),
                    0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };

            lblPageTitle = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 40, 60),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };

            var lblDateTime = new Label
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleRight,
                AutoSize = false,
                Dock = DockStyle.Right,
                Width = 200,
                Padding = new Padding(0, 0, 15, 0)
            };
            lblDateTime.Text = DateTime.Now.ToString("ddd, dd MMM yyyy");

            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Controls.Add(lblDateTime);

            // ── CONTENT ─────────────────────────────────────────
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(20),
                AutoScroll = true
            };

            var pnlMain = new Panel { Dock = DockStyle.Fill };
            pnlMain.Controls.Add(pnlContent);
            pnlMain.Controls.Add(pnlHeader);

            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlSidebar);
        }

        private Button CreateNavButton(string text, bool active)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10),
                ForeColor = active ? Color.White : Color.FromArgb(180, 190, 210),
                BackColor = active ? Color.FromArgb(30, 100, 210) : Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                Dock = DockStyle.Top,
                Height = 48
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 55, 75);
            return btn;
        }

        private void ShowPanel(Control panel, Button navBtn, string title)
        {
            // Reset previous active
            if (activeNavBtn != null)
            {
                activeNavBtn.BackColor = Color.Transparent;
                activeNavBtn.ForeColor = Color.FromArgb(180, 190, 210);
            }
            navBtn.BackColor = Color.FromArgb(30, 100, 210);
            navBtn.ForeColor = Color.White;
            activeNavBtn = navBtn;

            lblPageTitle.Text = title;
            pnlContent.Controls.Clear();
            panel.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(panel);
        }

        private Panel CreateDashboardHome()
        {
            var pnl = new Panel { BackColor = Color.Transparent };

            try
            {
                var totalProducts = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM products")?.ToString() ?? "0";
                var totalBills    = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM bills")?.ToString() ?? "0";
                // Today's collected amount (net after discount)
                var todaySales    = DatabaseHelper.ExecuteScalar(
                    "SELECT IFNULL(SUM(net_amount),0) FROM bills WHERE DATE(bill_date)=CURDATE()")?.ToString() ?? "0";
                // All-time gross profit = revenue collected - purchase cost of goods sold
                var totalProfit   = DatabaseHelper.ExecuteScalar(
                    "SELECT IFNULL(SUM(bi.unit_price*bi.qty) - SUM(bi.purchase_price*bi.qty),0) " +
                    "FROM bill_items bi")?.ToString() ?? "0";
                var lowStock      = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM products WHERE stock_qty <= 10")?.ToString() ?? "0";

                var cards = new[]
                {
                    ("Total Products",    totalProducts,  "📦", Color.FromArgb(52, 152, 219)),
                    ("Total Bills",       totalBills,     "🧾", Color.FromArgb(155, 89, 182)),
                    ("Today's Net Sales", "₹" + decimal.Parse(todaySales).ToString("N2"),  "💵", Color.FromArgb(34, 139, 87)),
                    ("Total Gross Profit","₹" + decimal.Parse(totalProfit).ToString("N2"), "📈", Color.FromArgb(230, 126, 34)),
                    ("Low Stock Items",   lowStock,       "⚠️",  Color.FromArgb(231, 76, 60))
                };

                int x = 0;
                foreach (var (title, value, icon, color) in cards)
                {
                    var card = CreateDashCard(title, value, icon, color);
                    card.Left = x;
                    card.Top = 10;
                    pnl.Controls.Add(card);
                    x += 225;
                }
            }
            catch { /* DB not connected */ }

            // Recent bills label
            var lblRecent = new Label
            {
                Text = "Recent Bills",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 40, 60),
                AutoSize = true,
                Top = 145,
                Left = 0
            };
            pnl.Controls.Add(lblRecent);

            var grid = new DataGridView
            {
                Top = 175,
                Left = 0,
                Width = 1000,
                Height = 380,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            StyleGrid(grid);

            try
            {
                var dt = DatabaseHelper.ExecuteQuery(
                    "SELECT bill_no AS 'Bill No', customer_name AS 'Customer', " +
                    "total_amount AS 'Total', discount AS 'Discount', net_amount AS 'Net Amount', " +
                    "bill_date AS 'Date' FROM bills ORDER BY id DESC LIMIT 20");
                grid.DataSource = dt;
            }
            catch { }

            pnl.Controls.Add(grid);
            return pnl;
        }

        private Panel CreateDashCard(string title, string value, string icon, Color color)
        {
            var card = new Panel
            {
                Width = 210,
                Height = 120,
                BackColor = Color.White
            };
            card.Paint += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(color), 0, 0, 6, card.Height);
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 20),
                ForeColor = color,
                Left = 15,
                Top = 15,
                AutoSize = true
            };

            var lblVal = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 40, 60),
                Left = 15,
                Top = 55,
                AutoSize = true
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray,
                Left = 15,
                Top = 88,
                AutoSize = true
            };

            card.Controls.AddRange(new Control[] { lblIcon, lblVal, lblTitle });
            return card;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(34, 139, 87);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.ColumnHeadersHeight = 36;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 252, 249);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 240, 215);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.RowTemplate.Height = 30;
            grid.GridColor = Color.FromArgb(230, 235, 230);
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new LoginForm().Show();
                this.Close();
            }
        }
    }
}
