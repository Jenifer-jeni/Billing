using MySql.Data.MySqlClient;
using System.Configuration;
using System.Data;

namespace GroceryBilling
{
    public static class DatabaseHelper
    {
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["GroceryDB"].ConnectionString;

        public static MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static void InitializeDatabase()
        {
            // Create DB if needed (connect without database first)
            var builder = new MySqlConnectionStringBuilder(ConnectionString);
            string dbName = builder.Database;
            builder.Database = "";

            using var conn = new MySqlConnection(builder.ToString());
            conn.Open();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = $"CREATE DATABASE IF NOT EXISTS `{dbName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;";
            cmd.ExecuteNonQuery();

            cmd.CommandText = $"USE `{dbName}`;";
            cmd.ExecuteNonQuery();

            // Admin table
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS admin (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    username VARCHAR(50) NOT NULL UNIQUE,
                    password VARCHAR(100) NOT NULL
                );";
            cmd.ExecuteNonQuery();

            // Products table
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS products (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    name VARCHAR(100) NOT NULL,
                    category VARCHAR(50),
                    unit VARCHAR(20),
                    purchase_price DECIMAL(10,2) NOT NULL DEFAULT 0,
                    selling_price DECIMAL(10,2) NOT NULL DEFAULT 0,
                    stock_qty DECIMAL(10,2) NOT NULL DEFAULT 0,
                    barcode VARCHAR(50),
                    created_at DATETIME DEFAULT CURRENT_TIMESTAMP
                );";
            cmd.ExecuteNonQuery();

            // Bills table
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS bills (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    bill_no VARCHAR(20) NOT NULL UNIQUE,
                    customer_name VARCHAR(100),
                    customer_phone VARCHAR(20),
                    total_amount DECIMAL(10,2) NOT NULL DEFAULT 0,
                    discount DECIMAL(10,2) NOT NULL DEFAULT 0,
                    net_amount DECIMAL(10,2) NOT NULL DEFAULT 0,
                    paid_amount DECIMAL(10,2) NOT NULL DEFAULT 0,
                    bill_date DATETIME DEFAULT CURRENT_TIMESTAMP
                );";
            cmd.ExecuteNonQuery();

            // Bill items table
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS bill_items (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    bill_id INT NOT NULL,
                    product_id INT NOT NULL,
                    product_name VARCHAR(100),
                    qty DECIMAL(10,2) NOT NULL,
                    unit_price DECIMAL(10,2) NOT NULL,
                    purchase_price DECIMAL(10,2) NOT NULL DEFAULT 0,
                    total DECIMAL(10,2) NOT NULL,
                    FOREIGN KEY (bill_id) REFERENCES bills(id) ON DELETE CASCADE,
                    FOREIGN KEY (product_id) REFERENCES products(id)
                );";
            cmd.ExecuteNonQuery();

            // Seed admin
            cmd.CommandText = "SELECT COUNT(*) FROM admin;";
            long adminCount = (long)(cmd.ExecuteScalar() ?? 0L);
            if (adminCount == 0)
            {
                cmd.CommandText = "INSERT INTO admin (username, password) VALUES ('admin', 'admin123');";
                cmd.ExecuteNonQuery();
            }

            // Seed products — full supermarket catalog
            cmd.CommandText = "SELECT COUNT(*) FROM products;";
            long prodCount = (long)(cmd.ExecuteScalar() ?? 0L);
            if (prodCount == 0)
            {
                cmd.CommandText = @"
                INSERT INTO products (name, category, unit, purchase_price, selling_price, stock_qty, barcode) VALUES
                -- Grains & Rice
                ('Basmati Rice (1 Kg)', 'Grains', 'Kg', 55, 75, 100, 'PRD001'),
                ('Sona Masoori Rice (1 Kg)', 'Grains', 'Kg', 45, 60, 120, 'PRD002'),
                ('Ponni Rice (1 Kg)', 'Grains', 'Kg', 40, 55, 100, 'PRD003'),
                ('Brown Rice (1 Kg)', 'Grains', 'Kg', 65, 85, 60, 'PRD004'),
                ('Idli Rice (1 Kg)', 'Grains', 'Kg', 42, 58, 80, 'PRD005'),
                ('Poha / Flattened Rice (500 g)', 'Grains', 'Pkt', 25, 38, 90, 'PRD006'),
                ('Semolina / Rava (500 g)', 'Grains', 'Pkt', 22, 35, 80, 'PRD007'),
                ('Corn Flour (500 g)', 'Grains', 'Pkt', 28, 42, 60, 'PRD008'),
                -- Flour & Atta
                ('Wheat Flour / Atta (1 Kg)', 'Flour', 'Kg', 30, 45, 150, 'PRD009'),
                ('Maida / All Purpose Flour (1 Kg)', 'Flour', 'Kg', 25, 38, 100, 'PRD010'),
                ('Besan / Gram Flour (500 g)', 'Flour', 'Pkt', 40, 58, 80, 'PRD011'),
                ('Ragi Flour (500 g)', 'Flour', 'Pkt', 38, 55, 60, 'PRD012'),
                ('Rice Flour (500 g)', 'Flour', 'Pkt', 22, 35, 80, 'PRD013'),
                -- Pulses & Lentils
                ('Toor Dal (1 Kg)', 'Pulses', 'Kg', 85, 110, 80, 'PRD014'),
                ('Chana Dal (1 Kg)', 'Pulses', 'Kg', 75, 95, 70, 'PRD015'),
                ('Moong Dal (1 Kg)', 'Pulses', 'Kg', 90, 120, 70, 'PRD016'),
                ('Urad Dal (1 Kg)', 'Pulses', 'Kg', 95, 125, 60, 'PRD017'),
                ('Rajma / Kidney Beans (500 g)', 'Pulses', 'Pkt', 55, 75, 60, 'PRD018'),
                ('Chole / Chickpeas (500 g)', 'Pulses', 'Pkt', 50, 70, 60, 'PRD019'),
                ('Masoor Dal (1 Kg)', 'Pulses', 'Kg', 80, 105, 60, 'PRD020'),
                ('Green Moong (500 g)', 'Pulses', 'Pkt', 55, 78, 50, 'PRD021'),
                -- Cooking Oil & Ghee
                ('Sunflower Oil (1 L)', 'Oil & Ghee', 'Litre', 100, 130, 80, 'PRD022'),
                ('Groundnut Oil (1 L)', 'Oil & Ghee', 'Litre', 120, 155, 60, 'PRD023'),
                ('Coconut Oil (500 ml)', 'Oil & Ghee', 'Bottle', 85, 110, 50, 'PRD024'),
                ('Mustard Oil (1 L)', 'Oil & Ghee', 'Litre', 110, 145, 50, 'PRD025'),
                ('Cow Ghee (500 ml)', 'Oil & Ghee', 'Bottle', 260, 320, 30, 'PRD026'),
                ('Vanaspati / Dalda (1 Kg)', 'Oil & Ghee', 'Pkt', 80, 105, 40, 'PRD027'),
                ('Olive Oil (500 ml)', 'Oil & Ghee', 'Bottle', 280, 360, 20, 'PRD028'),
                -- Salt, Sugar & Sweeteners
                ('Salt (1 Kg)', 'Essentials', 'Kg', 10, 18, 300, 'PRD029'),
                ('Sugar (1 Kg)', 'Essentials', 'Kg', 38, 50, 200, 'PRD030'),
                ('Jaggery / Gur (500 g)', 'Essentials', 'Pkt', 35, 50, 80, 'PRD031'),
                ('Honey (250 g)', 'Essentials', 'Bottle', 80, 110, 40, 'PRD032'),
                ('Brown Sugar (500 g)', 'Essentials', 'Pkt', 45, 65, 50, 'PRD033'),
                -- Spices & Masalas
                ('Turmeric Powder (100 g)', 'Spices', 'Pkt', 15, 25, 200, 'PRD034'),
                ('Red Chilli Powder (100 g)', 'Spices', 'Pkt', 18, 30, 180, 'PRD035'),
                ('Coriander Powder (100 g)', 'Spices', 'Pkt', 12, 22, 180, 'PRD036'),
                ('Cumin / Jeera (100 g)', 'Spices', 'Pkt', 22, 35, 150, 'PRD037'),
                ('Black Pepper (50 g)', 'Spices', 'Pkt', 30, 48, 100, 'PRD038'),
                ('Cardamom / Elaichi (50 g)', 'Spices', 'Pkt', 60, 85, 80, 'PRD039'),
                ('Cloves / Lavang (50 g)', 'Spices', 'Pkt', 45, 68, 70, 'PRD040'),
                ('Cinnamon / Dalchini (50 g)', 'Spices', 'Pkt', 30, 48, 80, 'PRD041'),
                ('Garam Masala (100 g)', 'Spices', 'Pkt', 30, 48, 120, 'PRD042'),
                ('Sambar Powder (100 g)', 'Spices', 'Pkt', 22, 35, 100, 'PRD043'),
                ('Rasam Powder (100 g)', 'Spices', 'Pkt', 20, 32, 90, 'PRD044'),
                ('Biryani Masala (50 g)', 'Spices', 'Pkt', 18, 30, 100, 'PRD045'),
                ('Mustard Seeds (100 g)', 'Spices', 'Pkt', 10, 18, 150, 'PRD046'),
                ('Fenugreek / Methi Seeds (100 g)', 'Spices', 'Pkt', 12, 20, 120, 'PRD047'),
                -- Tea, Coffee & Health Drinks
                ('Tea Powder (250 g)', 'Beverages', 'Pkt', 55, 75, 120, 'PRD048'),
                ('Tea Powder (500 g)', 'Beverages', 'Pkt', 100, 135, 80, 'PRD049'),
                ('Coffee Powder (100 g)', 'Beverages', 'Pkt', 60, 80, 80, 'PRD050'),
                ('Green Tea (25 bags)', 'Beverages', 'Box', 80, 110, 50, 'PRD051'),
                ('Bournvita (500 g)', 'Beverages', 'Tin', 185, 238, 40, 'PRD052'),
                ('Horlicks (500 g)', 'Beverages', 'Jar', 175, 228, 40, 'PRD053'),
                ('Boost (500 g)', 'Beverages', 'Tin', 178, 230, 35, 'PRD054'),
                ('Complan (200 g)', 'Beverages', 'Pkt', 115, 148, 30, 'PRD055'),
                -- Dairy & Eggs
                ('Milk (1 L)', 'Dairy', 'Litre', 45, 58, 60, 'PRD056'),
                ('Butter (100 g)', 'Dairy', 'Pkt', 40, 55, 50, 'PRD057'),
                ('Paneer (200 g)', 'Dairy', 'Pkt', 70, 95, 30, 'PRD058'),
                ('Curd / Yoghurt (400 g)', 'Dairy', 'Cup', 35, 48, 40, 'PRD059'),
                ('Cheese Slices (10 pcs)', 'Dairy', 'Pkt', 85, 110, 30, 'PRD060'),
                ('Eggs (12 pcs)', 'Dairy', 'Dozen', 65, 85, 50, 'PRD061'),
                ('Skimmed Milk Powder (500 g)', 'Dairy', 'Pkt', 135, 175, 30, 'PRD062'),
                ('Condensed Milk (400 g)', 'Dairy', 'Tin', 55, 75, 30, 'PRD063'),
                ('Whipped Cream (250 ml)', 'Dairy', 'Bottle', 65, 90, 20, 'PRD064'),
                -- Bakery & Bread
                ('Bread White (400 g)', 'Bakery', 'Pkt', 25, 35, 60, 'PRD065'),
                ('Bread Brown / Whole Wheat (400 g)', 'Bakery', 'Pkt', 30, 42, 50, 'PRD066'),
                ('Pav Buns (6 pcs)', 'Bakery', 'Pkt', 18, 28, 50, 'PRD067'),
                ('Rusk (200 g)', 'Bakery', 'Pkt', 28, 40, 60, 'PRD068'),
                ('Pita Bread (200 g)', 'Bakery', 'Pkt', 35, 50, 25, 'PRD069'),
                -- Biscuits & Snacks
                ('Parle-G Biscuits (100 g)', 'Biscuits', 'Pkt', 5, 8, 400, 'PRD070'),
                ('Marie Gold Biscuits (150 g)', 'Biscuits', 'Pkt', 18, 26, 150, 'PRD071'),
                ('Bourbon Biscuits (120 g)', 'Biscuits', 'Pkt', 20, 28, 120, 'PRD072'),
                ('Hide & Seek Biscuits (100 g)', 'Biscuits', 'Pkt', 22, 32, 100, 'PRD073'),
                ('Good Day Biscuits (150 g)', 'Biscuits', 'Pkt', 20, 30, 120, 'PRD074'),
                ('Digestive Biscuits (200 g)', 'Biscuits', 'Pkt', 45, 62, 80, 'PRD075'),
                ('Lays Chips (26 g)', 'Snacks', 'Pkt', 8, 12, 200, 'PRD076'),
                ('Kurkure (45 g)', 'Snacks', 'Pkt', 8, 12, 200, 'PRD077'),
                ('Bhujia (200 g)', 'Snacks', 'Pkt', 30, 45, 100, 'PRD078'),
                ('Haldirams Mixture (400 g)', 'Snacks', 'Pkt', 65, 90, 80, 'PRD079'),
                ('Popcorn Plain (150 g)', 'Snacks', 'Pkt', 22, 35, 100, 'PRD080'),
                ('Roasted Peanuts (200 g)', 'Snacks', 'Pkt', 25, 38, 100, 'PRD081'),
                -- Chocolates & Sweets
                ('Dairy Milk Chocolate (40 g)', 'Chocolates', 'Pcs', 30, 42, 100, 'PRD082'),
                ('KitKat (37 g)', 'Chocolates', 'Pcs', 18, 25, 120, 'PRD083'),
                ('5 Star Chocolate (22 g)', 'Chocolates', 'Pcs', 8, 12, 150, 'PRD084'),
                ('Munch Bar (12 g)', 'Chocolates', 'Pcs', 5, 8, 200, 'PRD085'),
                -- Instant Foods
                ('Maggi Noodles (70 g)', 'Instant Foods', 'Pkt', 10, 15, 200, 'PRD086'),
                ('Yippee Noodles (70 g)', 'Instant Foods', 'Pkt', 10, 15, 150, 'PRD087'),
                ('Pasta Penne (500 g)', 'Instant Foods', 'Pkt', 55, 75, 60, 'PRD088'),
                ('Oats (500 g)', 'Instant Foods', 'Pkt', 55, 75, 60, 'PRD089'),
                ('Upma Mix (200 g)', 'Instant Foods', 'Pkt', 28, 42, 50, 'PRD090'),
                ('Poha Mix (200 g)', 'Instant Foods', 'Pkt', 25, 38, 50, 'PRD091'),
                -- Cold Drinks & Juices
                ('Coca-Cola (600 ml)', 'Cold Drinks', 'Bottle', 30, 45, 80, 'PRD092'),
                ('Pepsi (600 ml)', 'Cold Drinks', 'Bottle', 28, 42, 80, 'PRD093'),
                ('Sprite (600 ml)', 'Cold Drinks', 'Bottle', 28, 42, 60, 'PRD094'),
                ('Frooti Mango Juice (200 ml)', 'Cold Drinks', 'Pkt', 12, 18, 100, 'PRD095'),
                ('Real Fruit Juice Orange (1 L)', 'Cold Drinks', 'Carton', 70, 95, 40, 'PRD096'),
                ('Maaza (600 ml)', 'Cold Drinks', 'Bottle', 28, 42, 60, 'PRD097'),
                ('Limca (600 ml)', 'Cold Drinks', 'Bottle', 28, 42, 60, 'PRD098'),
                ('Water Bottle (1 L)', 'Cold Drinks', 'Bottle', 12, 20, 100, 'PRD099'),
                -- Sauces & Condiments
                ('Tomato Ketchup (500 g)', 'Condiments', 'Bottle', 55, 75, 60, 'PRD100'),
                ('Chilli Sauce (200 g)', 'Condiments', 'Bottle', 35, 50, 50, 'PRD101'),
                ('Soy Sauce (200 ml)', 'Condiments', 'Bottle', 30, 45, 40, 'PRD102'),
                ('Mayonnaise (250 g)', 'Condiments', 'Bottle', 55, 78, 40, 'PRD103'),
                ('Vinegar (500 ml)', 'Condiments', 'Bottle', 25, 40, 40, 'PRD104'),
                ('Pickle Mango (500 g)', 'Condiments', 'Jar', 50, 70, 50, 'PRD105'),
                ('Jam Mixed Fruit (450 g)', 'Condiments', 'Jar', 60, 85, 40, 'PRD106'),
                ('Peanut Butter (340 g)', 'Condiments', 'Jar', 110, 148, 30, 'PRD107'),
                -- Personal Care
                ('Soap Lux (75 g)', 'Personal Care', 'Pcs', 20, 32, 150, 'PRD108'),
                ('Soap Dettol (75 g)', 'Personal Care', 'Pcs', 32, 48, 120, 'PRD109'),
                ('Shampoo Dove (180 ml)', 'Personal Care', 'Bottle', 120, 158, 60, 'PRD110'),
                ('Toothpaste Colgate (100 g)', 'Personal Care', 'Tube', 48, 68, 100, 'PRD111'),
                ('Toothbrush Medium (1 pc)', 'Personal Care', 'Pcs', 18, 30, 100, 'PRD112'),
                ('Talcum Powder (100 g)', 'Personal Care', 'Pkt', 55, 78, 60, 'PRD113'),
                ('Fairness Cream (50 g)', 'Personal Care', 'Tube', 80, 110, 50, 'PRD114'),
                ('Deodorant (150 ml)', 'Personal Care', 'Can', 130, 175, 40, 'PRD115'),
                ('Shaving Cream (60 g)', 'Personal Care', 'Tube', 55, 78, 40, 'PRD116'),
                ('Sanitary Napkins (8 pcs)', 'Personal Care', 'Pkt', 40, 58, 60, 'PRD117'),
                -- Home & Cleaning
                ('Washing Powder (1 Kg)', 'Cleaning', 'Pkt', 65, 90, 80, 'PRD118'),
                ('Dish Wash Bar (200 g)', 'Cleaning', 'Pcs', 18, 28, 100, 'PRD119'),
                ('Dish Wash Liquid (500 ml)', 'Cleaning', 'Bottle', 55, 78, 60, 'PRD120'),
                ('Floor Cleaner (1 L)', 'Cleaning', 'Bottle', 70, 98, 50, 'PRD121'),
                ('Toilet Cleaner (500 ml)', 'Cleaning', 'Bottle', 50, 72, 50, 'PRD122'),
                ('Mosquito Coil (10 pcs)', 'Cleaning', 'Box', 28, 42, 80, 'PRD123'),
                ('Room Freshener (200 ml)', 'Cleaning', 'Can', 90, 125, 40, 'PRD124'),
                -- Fresh Vegetables
                ('Onion (1 Kg)', 'Vegetables', 'Kg', 20, 35, 150, 'PRD125'),
                ('Tomato (1 Kg)', 'Vegetables', 'Kg', 15, 28, 120, 'PRD126'),
                ('Potato (1 Kg)', 'Vegetables', 'Kg', 18, 30, 150, 'PRD127'),
                ('Carrot (1 Kg)', 'Vegetables', 'Kg', 25, 40, 80, 'PRD128'),
                ('Beans (500 g)', 'Vegetables', 'Pkt', 20, 35, 60, 'PRD129'),
                ('Cabbage (1 pc)', 'Vegetables', 'Pcs', 22, 38, 50, 'PRD130'),
                ('Cauliflower (1 pc)', 'Vegetables', 'Pcs', 28, 45, 40, 'PRD131'),
                ('Brinjal (500 g)', 'Vegetables', 'Pkt', 15, 28, 60, 'PRD132'),
                ('Ladyfinger / Okra (500 g)', 'Vegetables', 'Pkt', 20, 35, 50, 'PRD133'),
                ('Spinach (250 g)', 'Vegetables', 'Pkt', 12, 22, 60, 'PRD134'),
                ('Capsicum (500 g)', 'Vegetables', 'Pkt', 30, 50, 40, 'PRD135'),
                ('Cucumber (500 g)', 'Vegetables', 'Pkt', 12, 22, 70, 'PRD136'),
                ('Garlic (100 g)', 'Vegetables', 'Pkt', 15, 25, 100, 'PRD137'),
                ('Ginger (100 g)', 'Vegetables', 'Pkt', 12, 22, 100, 'PRD138'),
                -- Fresh Fruits
                ('Banana (1 Dozen)', 'Fruits', 'Dozen', 25, 40, 60, 'PRD139'),
                ('Apple (1 Kg)', 'Fruits', 'Kg', 90, 125, 40, 'PRD140'),
                ('Orange (1 Kg)', 'Fruits', 'Kg', 55, 80, 50, 'PRD141'),
                ('Mango (1 Kg)', 'Fruits', 'Kg', 65, 95, 40, 'PRD142'),
                ('Grapes (500 g)', 'Fruits', 'Pkt', 45, 68, 40, 'PRD143'),
                ('Watermelon (1 pc)', 'Fruits', 'Pcs', 60, 95, 20, 'PRD144'),
                ('Papaya (1 pc)', 'Fruits', 'Pcs', 30, 50, 25, 'PRD145'),
                ('Pomegranate (1 pc)', 'Fruits', 'Pcs', 55, 80, 30, 'PRD146');";
                cmd.ExecuteNonQuery();
            }
            else
            {
                // Migration: add new categories for existing databases that have the old 20-product seed
                var newCategories = new Dictionary<string, string>
                {
                    ["Flour"] =
                        "INSERT INTO products (name,category,unit,purchase_price,selling_price,stock_qty,barcode) VALUES" +
                        "('Maida / All Purpose Flour (1 Kg)','Flour','Kg',25,38,100,'PRD010n')," +
                        "('Besan / Gram Flour (500 g)','Flour','Pkt',40,58,80,'PRD011n')," +
                        "('Ragi Flour (500 g)','Flour','Pkt',38,55,60,'PRD012n')",
                    ["Oil & Ghee"] =
                        "INSERT INTO products (name,category,unit,purchase_price,selling_price,stock_qty,barcode) VALUES" +
                        "('Groundnut Oil (1 L)','Oil & Ghee','Litre',120,155,60,'PRD023n')," +
                        "('Coconut Oil (500 ml)','Oil & Ghee','Bottle',85,110,50,'PRD024n')," +
                        "('Cow Ghee (500 ml)','Oil & Ghee','Bottle',260,320,30,'PRD026n')",
                    ["Chocolates"] =
                        "INSERT INTO products (name,category,unit,purchase_price,selling_price,stock_qty,barcode) VALUES" +
                        "('Dairy Milk Chocolate (40 g)','Chocolates','Pcs',30,42,100,'PRD082n')," +
                        "('KitKat (37 g)','Chocolates','Pcs',18,25,120,'PRD083n')," +
                        "('5 Star Chocolate (22 g)','Chocolates','Pcs',8,12,150,'PRD084n')",
                    ["Instant Foods"] =
                        "INSERT INTO products (name,category,unit,purchase_price,selling_price,stock_qty,barcode) VALUES" +
                        "('Maggi Noodles (70 g)','Instant Foods','Pkt',10,15,200,'PRD086n')," +
                        "('Yippee Noodles (70 g)','Instant Foods','Pkt',10,15,150,'PRD087n')," +
                        "('Oats (500 g)','Instant Foods','Pkt',55,75,60,'PRD089n')",
                    ["Cold Drinks"] =
                        "INSERT INTO products (name,category,unit,purchase_price,selling_price,stock_qty,barcode) VALUES" +
                        "('Coca-Cola (600 ml)','Cold Drinks','Bottle',30,45,80,'PRD092n')," +
                        "('Pepsi (600 ml)','Cold Drinks','Bottle',28,42,80,'PRD093n')," +
                        "('Real Fruit Juice Orange (1 L)','Cold Drinks','Carton',70,95,40,'PRD096n')",
                    ["Condiments"] =
                        "INSERT INTO products (name,category,unit,purchase_price,selling_price,stock_qty,barcode) VALUES" +
                        "('Tomato Ketchup (500 g)','Condiments','Bottle',55,75,60,'PRD100n')," +
                        "('Mayonnaise (250 g)','Condiments','Bottle',55,78,40,'PRD103n')," +
                        "('Jam Mixed Fruit (450 g)','Condiments','Jar',60,85,40,'PRD106n')",
                    ["Personal Care"] =
                        "INSERT INTO products (name,category,unit,purchase_price,selling_price,stock_qty,barcode) VALUES" +
                        "('Soap Lux (75 g)','Personal Care','Pcs',20,32,150,'PRD108n')," +
                        "('Shampoo Dove (180 ml)','Personal Care','Bottle',120,158,60,'PRD110n')," +
                        "('Toothpaste Colgate (100 g)','Personal Care','Tube',48,68,100,'PRD111n')",
                    ["Cleaning"] =
                        "INSERT INTO products (name,category,unit,purchase_price,selling_price,stock_qty,barcode) VALUES" +
                        "('Washing Powder (1 Kg)','Cleaning','Pkt',65,90,80,'PRD118n')," +
                        "('Dish Wash Liquid (500 ml)','Cleaning','Bottle',55,78,60,'PRD120n')," +
                        "('Floor Cleaner (1 L)','Cleaning','Bottle',70,98,50,'PRD121n')",
                    ["Fruits"] =
                        "INSERT INTO products (name,category,unit,purchase_price,selling_price,stock_qty,barcode) VALUES" +
                        "('Banana (1 Dozen)','Fruits','Dozen',25,40,60,'PRD139n')," +
                        "('Apple (1 Kg)','Fruits','Kg',90,125,40,'PRD140n')," +
                        "('Orange (1 Kg)','Fruits','Kg',55,80,50,'PRD141n')",
                    ["Biscuits"] =
                        "INSERT INTO products (name,category,unit,purchase_price,selling_price,stock_qty,barcode) VALUES" +
                        "('Marie Gold Biscuits (150 g)','Biscuits','Pkt',18,26,150,'PRD071n')," +
                        "('Bourbon Biscuits (120 g)','Biscuits','Pkt',20,28,120,'PRD072n')," +
                        "('Good Day Biscuits (150 g)','Biscuits','Pkt',20,30,120,'PRD074n')"
                };

                foreach (var kv in newCategories)
                {
                    cmd.CommandText = $"SELECT COUNT(*) FROM products WHERE category='{kv.Key}'";
                    long cat = (long)(cmd.ExecuteScalar() ?? 0L);
                    if (cat == 0)
                    {
                        cmd.CommandText = kv.Value;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public static DataTable ExecuteQuery(string sql, params MySqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            using var adapter = new MySqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public static int ExecuteNonQuery(string sql, params MySqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string sql, params MySqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteScalar();
        }
    }
}
