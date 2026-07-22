using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using System.Web;

namespace ProjeWBT.Helpers
{
    public static class DbHelper
    {
        public static string GetConnectionString()
        {
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString;
            if (string.IsNullOrEmpty(connStr))
            {
                // Fallback connection string
                connStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\ProjeWBT.accdb;Persist Security Info=False;";
            }
            return connStr;
        }

        public static void InitializeDatabase()
        {
            try
            {
                // Get absolute path to App_Data/ProjeWBT.accdb
                string relativePath = "~/App_Data/ProjeWBT.accdb";
                string dbPath = HttpContext.Current != null 
                    ? HttpContext.Current.Server.MapPath(relativePath) 
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "ProjeWBT.accdb");

                // Step 1: Ensure database file exists
                if (!File.Exists(dbPath))
                {
                    string appDataDir = Path.GetDirectoryName(dbPath);
                    if (!Directory.Exists(appDataDir))
                    {
                        Directory.CreateDirectory(appDataDir);
                    }

                    // Create database using ADOX via reflection
                    string createConnStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + dbPath;
                    Type catType = Type.GetTypeFromProgID("ADOX.Catalog");
                    if (catType != null)
                    {
                        object cat = Activator.CreateInstance(catType);
                        catType.InvokeMember("Create", System.Reflection.BindingFlags.InvokeMethod, null, cat, new object[] { createConnStr });
                        
                        // Close catalog connection so it is not locked
                        var activeConnProp = catType.GetProperty("ActiveConnection");
                        if (activeConnProp != null)
                        {
                            activeConnProp.SetValue(cat, null);
                        }
                        cat = null;
                        
                        // Force garbage collection to release lock
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("ADOX.Catalog class not registered. Cannot automatically create Access database.");
                        return;
                    }
                }

                // Step 2: Create Tables
                using (OleDbConnection conn = new OleDbConnection(GetConnectionString()))
                {
                    conn.Open();

                    // Users Table
                    if (!TableExists(conn, "Users"))
                    {
                        string createUsers = @"
                            CREATE TABLE Users (
                                UserId COUNTER PRIMARY KEY,
                                Username VARCHAR(50) NOT NULL,
                                PasswordHash VARCHAR(255) NOT NULL,
                                Email VARCHAR(100) NOT NULL,
                                FullName VARCHAR(100) NOT NULL,
                                Phone VARCHAR(20),
                                CreatedDate DATETIME
                            )";
                        using (OleDbCommand cmd = new OleDbCommand(createUsers, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Unique Indexes
                        using (OleDbCommand cmd = new OleDbCommand("CREATE UNIQUE INDEX IX_Username ON Users (Username)", conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        using (OleDbCommand cmd = new OleDbCommand("CREATE UNIQUE INDEX IX_Email ON Users (Email)", conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Categories Table
                    if (!TableExists(conn, "Categories"))
                    {
                        string createCategories = @"
                            CREATE TABLE Categories (
                                CategoryId COUNTER PRIMARY KEY,
                                CategoryName VARCHAR(100) NOT NULL,
                                ParentCategoryId INTEGER,
                                IconCss VARCHAR(50)
                            )";
                        using (OleDbCommand cmd = new OleDbCommand(createCategories, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Ads Table
                    if (!TableExists(conn, "Ads"))
                    {
                        string createAds = @"
                            CREATE TABLE Ads (
                                AdId COUNTER PRIMARY KEY,
                                Title VARCHAR(150) NOT NULL,
                                Description MEMO NOT NULL,
                                Price DOUBLE NOT NULL,
                                ImageUrl VARCHAR(255),
                                CategoryId INTEGER NOT NULL,
                                UserId INTEGER NOT NULL,
                                City VARCHAR(50) NOT NULL,
                                CreatedDate DATETIME,
                                IsFeatured YESNO,
                                IsSold YESNO DEFAULT False
                            )";
                        using (OleDbCommand cmd = new OleDbCommand(createAds, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Ensure IsSold column exists in existing Ads table
                        if (!ColumnExists(conn, "Ads", "IsSold"))
                        {
                            using (OleDbCommand cmd = new OleDbCommand("ALTER TABLE Ads ADD COLUMN IsSold YESNO", conn))
                            {
                                cmd.ExecuteNonQuery();
                            }
                            using (OleDbCommand cmd = new OleDbCommand("UPDATE Ads SET IsSold = False WHERE IsSold IS NULL", conn))
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Orders Table
                    if (!TableExists(conn, "Orders"))
                    {
                        string createOrders = @"
                            CREATE TABLE Orders (
                                OrderId COUNTER PRIMARY KEY,
                                AdId INTEGER NOT NULL,
                                BuyerUserId INTEGER NOT NULL,
                                SellerUserId INTEGER NOT NULL,
                                OrderDate DATETIME,
                                PaymentStatus VARCHAR(50) NOT NULL,
                                PaymentId VARCHAR(100),
                                TotalPrice DOUBLE NOT NULL,
                                ShippingAddress MEMO
                            )";
                        using (OleDbCommand cmd = new OleDbCommand(createOrders, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Ensure ShippingAddress column exists in existing Orders table
                        if (!ColumnExists(conn, "Orders", "ShippingAddress"))
                        {
                            using (OleDbCommand cmd = new OleDbCommand("ALTER TABLE Orders ADD COLUMN ShippingAddress MEMO", conn))
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Step 3: Seed initial data if Categories table is empty
                    using (OleDbCommand checkCmd = new OleDbCommand("SELECT COUNT(*) FROM Categories", conn))
                    {
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count == 0)
                        {
                            SeedInitialData(conn);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database Initialization Error: " + ex.Message);
            }
        }

        private static bool ColumnExists(OleDbConnection conn, string tableName, string columnName)
        {
            DataTable schemaTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, new object[] { null, null, tableName, columnName });
            return schemaTable.Rows.Count > 0;
        }

        private static bool TableExists(OleDbConnection conn, string tableName)
        {
            DataTable schemaTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, tableName, "TABLE" });
            return schemaTable.Rows.Count > 0;
        }

        private static void SeedInitialData(OleDbConnection conn)
        {
            // 1. Seed Categories in English
            string[] insertCategories = new string[]
            {
                "INSERT INTO Categories (CategoryName, ParentCategoryId, IconCss) VALUES ('Real Estate', NULL, 'fa-solid fa-house-chimney')",
                "INSERT INTO Categories (CategoryName, ParentCategoryId, IconCss) VALUES ('Vehicles', NULL, 'fa-solid fa-car')",
                "INSERT INTO Categories (CategoryName, ParentCategoryId, IconCss) VALUES ('Electronics & Shopping', NULL, 'fa-solid fa-basket-shopping')",
                "INSERT INTO Categories (CategoryName, ParentCategoryId, IconCss) VALUES ('Parts & Accessories', NULL, 'fa-solid fa-gears')",
                "INSERT INTO Categories (CategoryName, ParentCategoryId, IconCss) VALUES ('Heavy Equipment & Industry', NULL, 'fa-solid fa-truck-pickup')",
                "INSERT INTO Categories (CategoryName, ParentCategoryId, IconCss) VALUES ('Services', NULL, 'fa-solid fa-handshake')",
                "INSERT INTO Categories (CategoryName, ParentCategoryId, IconCss) VALUES ('Private Tutoring', NULL, 'fa-solid fa-graduation-cap')",
                "INSERT INTO Categories (CategoryName, ParentCategoryId, IconCss) VALUES ('Jobs & Careers', NULL, 'fa-solid fa-briefcase')"
            };

            foreach (var query in insertCategories)
            {
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            // Seed 20 Users in English (User 1 is admin, Users 2-20 generated)
            string adminPasswordHash = HashPassword("admin123");
            string insertAdmin = "INSERT INTO Users (Username, PasswordHash, Email, FullName, Phone, CreatedDate) " +
                                 "VALUES ('admin', '" + adminPasswordHash + "', 'admin@wbtproje.com', 'System Administrator', '0555 555 5555', Now())";
            using (OleDbCommand cmd = new OleDbCommand(insertAdmin, conn))
            {
                cmd.ExecuteNonQuery();
            }

            // Names arrays for users generation
            string[] firstNames = { "John", "Emma", "Michael", "Sophia", "William", "Olivia", "David", "Ava", "James", "Isabella", 
                                    "Robert", "Mia", "Joseph", "Charlotte", "Thomas", "Amelia", "Daniel", "Harper", "Matthew", "Evelyn" };
            string[] lastNames = { "Smith", "Johnson", "Williams", "Brown", "Jones", "Miller", "Davis", "Garcia", "Rodriguez", "Wilson", 
                                   "Martinez", "Anderson", "Taylor", "Thomas", "Hernandez", "Moore", "Martin", "Jackson", "Martin", "Lee" };

            for (int u = 2; u <= 20; u++)
            {
                string uName = "user" + u;
                string uPass = HashPassword("pass" + u);
                string uEmail = uName + "@example.com";
                string uFullName = firstNames[(u - 1) % firstNames.Length] + " " + lastNames[(u - 1) % lastNames.Length];
                string uPhone = "05" + (30 + u) + " " + (100 + u * 5) + " " + (2000 + u * 11);
                string insertUser = string.Format(
                    "INSERT INTO Users (Username, PasswordHash, Email, FullName, Phone, CreatedDate) " +
                    "VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', Now())", 
                    uName, uPass, uEmail, uFullName, uPhone);
                using (OleDbCommand cmd = new OleDbCommand(insertUser, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            // Get List of UserIds (typically 1 to 20)
            System.Collections.Generic.List<int> userIds = new System.Collections.Generic.List<int>();
            using (OleDbCommand cmd = new OleDbCommand("SELECT UserId FROM Users ORDER BY UserId ASC", conn))
            {
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        userIds.Add(Convert.ToInt32(reader["UserId"]));
                    }
                }
            }

            // Seed 100 Ads in English
            string[] cities = { "London", "New York", "Los Angeles", "Chicago", "Houston", "Miami", "Boston", "San Francisco", "Seattle", "Austin" };
            string[] carBrands = { "Toyota Corolla", "Ford Focus", "Honda Civic", "BMW 3-Series", "Volkswagen Golf", "Audi A4" };
            string[] electronicItems = { "iPhone 15 Pro", "Samsung Galaxy S24", "iPad Pro 11-inch", "PlayStation 5 Console", "MacBook Air M3", "Dell XPS 13 Laptop" };
            
            for (int i = 1; i <= 100; i++)
            {
                int categoryId = (i % 8) + 1;
                // Cycle through userIds
                int userId = userIds.Count > 0 ? userIds[i % userIds.Count] : 1;
                string city = cities[i % cities.Length];
                string isFeaturedStr = (i % 10 == 0) ? "True" : "False"; // 10% featured showcase ads
                
                string title = "";
                string description = "";
                double price = 0;
                string imageUrl = "";
                
                switch (categoryId)
                {
                    case 1: // Real Estate
                        string[] reTypes = { "Spacious 2-Bedroom Apartment", "Modern Family House with Garden", "Cozy Studio Flat Near Metro", "Luxury Penthouse with Skyline View" };
                        string[] reImages = {
                            "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1513694203232-719a280e022f?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1582268611958-ebfd161ef9cf?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1580587771525-78b9dba3b914?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1568605114967-8130f3a36994?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1600566753376-12c8ab7fb75b?w=600&auto=format&fit=crop&q=80"
                        };
                        title = reTypes[i % reTypes.Length] + " in " + city;
                        description = "A wonderful property located in the heart of " + city + ". Features a spacious living area, fully fitted kitchen, modern bathroom, and close proximity to public transport.";
                        price = 1200 + (i * 150);
                        imageUrl = reImages[i % reImages.Length];
                        break;
                    case 2: // Vehicles
                        string car = carBrands[i % carBrands.Length];
                        string[] carImages = {
                            "https://images.unsplash.com/photo-1623869675781-80aa31012a5a?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1605559424843-9e4c228bf1c2?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1555215695-3004980ad54e?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1541899481282-d53bffe3c35d?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1606016159991-dfe4f2746ad5?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1494976388531-d1058494cdd8?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1503376780353-7e6692767b70?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1525609004556-c46c7d6cf0a3?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1542282088-fe8426682b8f?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1502877338535-766e1452684a?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1580273916550-e323be2ae537?w=600&auto=format&fit=crop&q=80"
                        };
                        title = "Clean " + car + " - Well Maintained";
                        description = "Selling my " + car + ". Excellent fuel economy, clean interior, low mileage. Recently serviced, no accidents, ready to drive.";
                        price = 8500 + (i * 2450);
                        imageUrl = carImages[i % carImages.Length];
                        break;
                    case 3: // Electronics & Shopping
                        string item = electronicItems[i % electronicItems.Length];
                        string[] electImages = {
                            "https://images.unsplash.com/photo-1510557880182-3d4d3cba35a5?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1606813907291-d86efa9b94db?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1593642632823-8f785ba67e45?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1546868871-7041f2a55e12?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1583394838336-acd977736f90?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1592899677977-9c10ca588bbd?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1588508065123-287b28e013da?w=600&auto=format&fit=crop&q=80"
                        };
                        title = item + " - Great Condition";
                        description = "Original " + item + " in fully working condition. Minor signs of usage, comes with original accessories and box. Battery health / performance is excellent.";
                        price = 150 + (i * 95);
                        imageUrl = electImages[i % electImages.Length];
                        break;
                    case 4: // Parts & Accessories
                        title = "Premium Car Seat Covers Set (i=" + i + ")";
                        string[] partsImages = {
                            "https://images.unsplash.com/photo-1617814076367-b759c7d7e738?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1486006920555-c77dce18193b?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1549399542-7e3f8b79c341?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1507136566006-cfc505b114fc?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1616422285623-13ff0162193c?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1589156280159-27698a70f29e?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1563206767-5b18f218e8de?w=600&auto=format&fit=crop&q=80"
                        };
                        description = "High quality leather seat covers compatible with most sedan models. Easy to clean, brand new in package.";
                        price = 45 + (i * 5.5);
                        imageUrl = partsImages[i % partsImages.Length];
                        break;
                    case 5: // Heavy Equipment
                        title = "Heavy Duty Hydraulic Excavator (Model i-" + i + ")";
                        string[] heavyImages = {
                            "https://images.unsplash.com/photo-1579684385127-1ef15d508118?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1586528116311-ad8dd3c8310d?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1532601224476-15c79f2f7a51?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1601584115197-04ecc0da31d7?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1541625602330-2277a4c46182?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1581092160607-ee22621dd758?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1504917595217-d4dc5ebe6122?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1581091226825-a6a2a5aee158?w=600&auto=format&fit=crop&q=80"
                        };
                        description = "Available for rent or purchase. Tested under heavy conditions, well serviced, fully operational.";
                        price = 45000 + (i * 1250);
                        imageUrl = heavyImages[i % heavyImages.Length];
                        break;
                    case 6: // Services
                        string[] services = { "Professional House Cleaning", "Website Development & SEO", "Expert Home Repairs & Plumbing", "Local Moving & Logistics Help" };
                        string srvType = services[i % services.Length];
                        string[] srvImages = {
                            "https://images.unsplash.com/photo-1581578731548-c64695cc6952?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1460925895917-afdab827c52f?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1621905251189-08b45d6a269e?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1527018601619-a508a2be00cd?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1531297484001-80022131f5a1?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1556742044-3c52d6e88c62?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1604147706283-d7119b5b822c?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1454165804606-c3d57bc86b40?w=600&auto=format&fit=crop&q=80"
                        };
                        title = srvType + " Service";
                        description = "Offering high quality " + srvType + " services at reasonable prices. Experienced team, satisfied customers. Call for a quote.";
                        price = 80 + (i * 12);
                        imageUrl = srvImages[i % srvImages.Length];
                        break;
                    case 7: // Private Tutoring
                        string[] subjects = { "English Language", "Advanced Mathematics", "High School Physics", "Introduction to Programming" };
                        string subType = subjects[i % subjects.Length];
                        string[] tutImages = {
                            "https://images.unsplash.com/photo-1524178232363-1fb2b075b655?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1635070041078-e363dbe005cb?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1532094349884-543bc11b234d?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1515879218367-8466d910aaa4?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1434030216411-0b793f4b4173?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1503676260728-1c00da094a0b?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1588072401702-7a577d2489b7?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1516321318423-f06f85e504b3?w=600&auto=format&fit=crop&q=80"
                        };
                        title = subType + " Private Lessons";
                        description = "Experienced tutor offering online and in-person private lessons for " + subType + ". Suitable for all ages and skill levels.";
                        price = 40 + (i * 3.5);
                        imageUrl = tutImages[i % tutImages.Length];
                        break;
                    case 8: // Jobs
                        string[] jobs = { "Front Desk Receptionist", "Sales Associate", "Customer Support Agent", "Marketing Coordinator" };
                        string jobType = jobs[i % jobs.Length];
                        string[] jobImages = {
                            "https://images.unsplash.com/photo-1556742049-0cfed4f6a45d?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1556740758-90de374c12ad?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1549923746-c502d488f3aa?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1551836022-d5d88e9218df?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1606857521015-7f9fcf423740?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1573497019940-1c28c88b4f3e?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1521737604893-d14cc237f11d?w=600&auto=format&fit=crop&q=80",
                            "https://images.unsplash.com/photo-1519085360753-af0119f7cbe7?w=600&auto=format&fit=crop&q=80"
                        };
                        title = jobType + " Position";
                        description = "We are seeking a motivated individual to join our team as a " + jobType + ". Full-time role with competitive salary and benefits. Apply today!";
                        price = 2500 + (i * 100);
                        imageUrl = jobImages[i % jobImages.Length];
                        break;
                }

                // Escape single quotes for SQL safety
                title = title.Replace("'", "''");
                description = description.Replace("'", "''");

                string insertAd = string.Format(
                    "INSERT INTO Ads (Title, [Description], Price, ImageUrl, CategoryId, UserId, City, CreatedDate, IsFeatured) " +
                    "VALUES ('{0}', '{1}', {2}, '{3}', {4}, {5}, '{6}', Now(), {7})",
                    title, description, price.ToString(System.Globalization.CultureInfo.InvariantCulture), imageUrl, categoryId, userId, city, isFeaturedStr);

                using (OleDbCommand cmd = new OleDbCommand(insertAd, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Data Helpers
        public static DataTable ExecuteDataTable(string query, params OleDbParameter[] parameters)
        {
            using (OleDbConnection conn = new OleDbConnection(GetConnectionString()))
            {
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public static int ExecuteNonQuery(string query, params OleDbParameter[] parameters)
        {
            using (OleDbConnection conn = new OleDbConnection(GetConnectionString()))
            {
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string query, params OleDbParameter[] parameters)
        {
            using (OleDbConnection conn = new OleDbConnection(GetConnectionString()))
            {
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }

        // Hashing
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
