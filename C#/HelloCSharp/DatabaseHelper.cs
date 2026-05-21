using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class DatabaseHelper
{
    public static bool InsertUser(string firstName, string lastName, string email, string mobileNumber, string password, out string message)
    {
        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string checkQuery = "SELECT COUNT(*) FROM users WHERE email = @email";
            using (var checkCmd = new MySqlCommand(checkQuery, conn))
            {
                checkCmd.Parameters.AddWithValue("@email", email);
                int existing = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (existing > 0)
                {
                    message = "Email already exists.";
                    return false;
                }
            }

            string hashedPassword = HashPassword(password);

            string insertQuery = @"INSERT INTO users 
                                   (first_name, last_name, email, mobile_number, password, role, status)
                                   VALUES 
                                   (@first_name, @last_name, @email, @mobile_number, @password, 'User', 'Active')";

            using var cmd = new MySqlCommand(insertQuery, conn);
            cmd.Parameters.AddWithValue("@first_name", firstName);
            cmd.Parameters.AddWithValue("@last_name", lastName);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@mobile_number", mobileNumber);
            cmd.Parameters.AddWithValue("@password", hashedPassword);
            cmd.ExecuteNonQuery();

            message = "Sign up successful!";
            return true;
        }
        catch (Exception ex)
        {
            message = "Database error: " + ex.Message;
            return false;
        }
    }

    public static bool ValidateLoginWithRole(string email, string password, out string role, out string message)
    {
        role = "";

        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string query = @"SELECT password, status, role 
                             FROM users 
                             WHERE email = @email 
                             LIMIT 1";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@email", email);

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                message = "Invalid email or password.";
                return false;
            }

            string storedPassword = reader["password"].ToString() ?? "";
            string status = reader["status"].ToString() ?? "";
            role = reader["role"].ToString() ?? "";

            if (status != "Active")
            {
                message = "Your account is inactive. Please contact the admin.";
                return false;
            }

            if (!VerifyPassword(password, storedPassword))
            {
                message = "Invalid email or password.";
                return false;
            }

            message = "Login successful!";
            return true;
        }
        catch (Exception ex)
        {
            message = "Database error: " + ex.Message;
            return false;
        }
    }

    public static UserAccount? GetUserByEmail(string email)
    {
        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string query = @"SELECT first_name, last_name, email, mobile_number
                             FROM users
                             WHERE email = @email
                             LIMIT 1";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@email", email);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new UserAccount
                {
                    FirstName = reader["first_name"].ToString() ?? "",
                    LastName = reader["last_name"].ToString() ?? "",
                    Email = reader["email"].ToString() ?? "",
                    MobileNumber = reader["mobile_number"].ToString() ?? ""
                };
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    public static bool UpdatePassword(string email, string currentPassword, string newPassword, out string message)
    {
        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string checkQuery = "SELECT password FROM users WHERE email = @email LIMIT 1";

            using var checkCmd = new MySqlCommand(checkQuery, conn);
            checkCmd.Parameters.AddWithValue("@email", email);

            object? result = checkCmd.ExecuteScalar();

            if (result == null)
            {
                message = "User not found.";
                return false;
            }

            string storedPassword = result.ToString() ?? "";

            if (!VerifyPassword(currentPassword, storedPassword))
            {
                message = "Current password is incorrect.";
                return false;
            }

            string hashedNewPassword = HashPassword(newPassword);

            string updateQuery = "UPDATE users SET password = @newPassword WHERE email = @email";

            using var updateCmd = new MySqlCommand(updateQuery, conn);
            updateCmd.Parameters.AddWithValue("@newPassword", hashedNewPassword);
            updateCmd.Parameters.AddWithValue("@email", email);

            int rows = updateCmd.ExecuteNonQuery();

            if (rows > 0)
            {
                message = "Password changed successfully.";
                return true;
            }

            message = "Password was not updated.";
            return false;
        }
        catch (Exception ex)
        {
            message = "Database error: " + ex.Message;
            return false;
        }
    }

    public static bool ResetPassword(string email, string mobileNumber, string newPassword, out string message)
    {
        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string checkQuery = @"SELECT COUNT(*) 
                                  FROM users 
                                  WHERE email = @email 
                                  AND mobile_number = @mobile_number";

            using (var checkCmd = new MySqlCommand(checkQuery, conn))
            {
                checkCmd.Parameters.AddWithValue("@email", email);
                checkCmd.Parameters.AddWithValue("@mobile_number", mobileNumber);

                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count == 0)
                {
                    message = "Email and mobile number do not match any account.";
                    return false;
                }
            }

            string hashedNewPassword = HashPassword(newPassword);

            string updateQuery = @"UPDATE users 
                                   SET password = @password 
                                   WHERE email = @email 
                                   AND mobile_number = @mobile_number";

            using var updateCmd = new MySqlCommand(updateQuery, conn);
            updateCmd.Parameters.AddWithValue("@password", hashedNewPassword);
            updateCmd.Parameters.AddWithValue("@email", email);
            updateCmd.Parameters.AddWithValue("@mobile_number", mobileNumber);

            int rows = updateCmd.ExecuteNonQuery();

            if (rows > 0)
            {
                message = "Password reset successful. You can now log in with your new password.";
                return true;
            }

            message = "Password was not reset.";
            return false;
        }
        catch (Exception ex)
        {
            message = "Database error: " + ex.Message;
            return false;
        }
    }

    public static DataTable GetUsersTable(string search)
    {
        var table = new DataTable();

        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string query = @"SELECT id AS 'ID',
                                    first_name AS 'First Name',
                                    last_name AS 'Last Name',
                                    email AS 'Email',
                                    mobile_number AS 'Mobile',
                                    role AS 'Role',
                                    status AS 'Status'
                             FROM users
                             WHERE first_name LIKE @search
                                OR last_name LIKE @search
                                OR email LIKE @search
                                OR mobile_number LIKE @search
                                OR role LIKE @search
                                OR status LIKE @search
                             ORDER BY id DESC";

            using var adapter = new MySqlDataAdapter(query, conn);
            adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
            adapter.Fill(table);
        }
        catch
        {
        }

        return table;
    }

    public static bool AdminAddAccount(
        string firstName,
        string lastName,
        string email,
        string mobileNumber,
        string password,
        string role,
        string status,
        out string message)
    {
        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string checkQuery = "SELECT COUNT(*) FROM users WHERE email = @email";

            using (var checkCmd = new MySqlCommand(checkQuery, conn))
            {
                checkCmd.Parameters.AddWithValue("@email", email);

                int existing = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (existing > 0)
                {
                    message = "Email already exists.";
                    return false;
                }
            }

            string hashedPassword = HashPassword(password);

            string insertQuery = @"INSERT INTO users
                                   (first_name, last_name, email, mobile_number, password, role, status)
                                   VALUES
                                   (@first_name, @last_name, @email, @mobile_number, @password, @role, @status)";

            using var cmd = new MySqlCommand(insertQuery, conn);
            cmd.Parameters.AddWithValue("@first_name", firstName);
            cmd.Parameters.AddWithValue("@last_name", lastName);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@mobile_number", mobileNumber);
            cmd.Parameters.AddWithValue("@password", hashedPassword);
            cmd.Parameters.AddWithValue("@role", role);
            cmd.Parameters.AddWithValue("@status", status);

            cmd.ExecuteNonQuery();

            message = "Account added successfully.";
            return true;
        }
        catch (Exception ex)
        {
            message = "Database error: " + ex.Message;
            return false;
        }
    }

    public static bool AdminUpdateAccount(
        int userId,
        string firstName,
        string lastName,
        string email,
        string mobileNumber,
        string role,
        string status,
        out string message)
    {
        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string checkQuery = "SELECT COUNT(*) FROM users WHERE email = @email AND id <> @id";

            using (var checkCmd = new MySqlCommand(checkQuery, conn))
            {
                checkCmd.Parameters.AddWithValue("@email", email);
                checkCmd.Parameters.AddWithValue("@id", userId);

                int existing = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (existing > 0)
                {
                    message = "Email already belongs to another account.";
                    return false;
                }
            }

            string updateQuery = @"UPDATE users
                                   SET first_name = @first_name,
                                       last_name = @last_name,
                                       email = @email,
                                       mobile_number = @mobile_number,
                                       role = @role,
                                       status = @status
                                   WHERE id = @id";

            using var cmd = new MySqlCommand(updateQuery, conn);
            cmd.Parameters.AddWithValue("@first_name", firstName);
            cmd.Parameters.AddWithValue("@last_name", lastName);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@mobile_number", mobileNumber);
            cmd.Parameters.AddWithValue("@role", role);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", userId);

            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                message = "Account updated successfully.";
                return true;
            }

            message = "Account was not updated.";
            return false;
        }
        catch (Exception ex)
        {
            message = "Database error: " + ex.Message;
            return false;
        }
    }

    public static bool AdminChangeAccountStatus(int userId, string status, out string message)
    {
        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string query = "UPDATE users SET status = @status WHERE id = @id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", userId);

            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                message = "Account status changed to " + status + ".";
                return true;
            }

            message = "Account status was not changed.";
            return false;
        }
        catch (Exception ex)
        {
            message = "Database error: " + ex.Message;
            return false;
        }
    }

    public static int GetTotalProducts()
    {
        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            using var cmd = new MySqlCommand("SELECT COUNT(*) FROM products", conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch
        {
            return 0;
        }
    }

    public static int GetTotalStocks()
    {
        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            using var cmd = new MySqlCommand("SELECT IFNULL(SUM(stocks), 0) FROM products", conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch
        {
            return 0;
        }
    }

    public static int GetTotalSold()
    {
        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            using var cmd = new MySqlCommand("SELECT IFNULL(SUM(sold), 0) FROM products", conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch
        {
            return 0;
        }
    }

    public static DataTable GetProductsTable()
    {
        var table = new DataTable();

        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string query = @"SELECT id AS 'ID',
                                    product_name AS 'Product Name',
                                    stocks AS 'Stocks',
                                    sold AS 'Sold'
                             FROM products
                             ORDER BY id DESC";

            using var adapter = new MySqlDataAdapter(query, conn);
            adapter.Fill(table);
        }
        catch
        {
        }

        return table;
    }

    public static DataTable GetProductLookupTable()
    {
        var table = new DataTable();

        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string query = @"SELECT id AS 'ID',
                                    product_name AS 'Product Name',
                                    stocks AS 'Stocks'
                             FROM products
                             ORDER BY product_name";

            using var adapter = new MySqlDataAdapter(query, conn);
            adapter.Fill(table);
        }
        catch
        {
        }

        return table;
    }

    public static bool AddProduct(string productName, int stocks, int sold, out string message)
    {
        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();
            EnsureInventoryTransactionTable(conn);

            string query = @"INSERT INTO products (product_name, stocks, sold)
                             VALUES (@product_name, @stocks, @sold)";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@product_name", productName);
            cmd.Parameters.AddWithValue("@stocks", stocks);
            cmd.Parameters.AddWithValue("@sold", sold);
            cmd.ExecuteNonQuery();

            int productId = Convert.ToInt32(cmd.LastInsertedId);
            LogInventoryTransaction(
                conn,
                "Product Registration",
                productId,
                productName,
                stocks,
                0,
                stocks,
                "New product added to inventory.",
                "System"
            );

            message = "Product added successfully.";
            return true;
        }
        catch (Exception ex)
        {
            message = "Database error: " + ex.Message;
            return false;
        }
    }

    public static bool AddStockIn(int productId, int quantity, string remarks, string createdBy, out string message)
    {
        return SaveInventoryMovement(
            productId,
            quantity,
            "Stock In",
            remarks,
            createdBy,
            (currentStocks, currentSold) => (currentStocks + quantity, currentSold),
            out message
        );
    }

    public static bool RecordSale(int productId, int quantity, string remarks, string createdBy, out string message)
    {
        return SaveInventoryMovement(
            productId,
            quantity,
            "Sales Transaction",
            remarks,
            createdBy,
            (currentStocks, currentSold) =>
            {
                if (quantity > currentStocks)
                {
                    throw new InvalidOperationException("Quantity sold cannot be greater than available stocks.");
                }

                return (currentStocks - quantity, currentSold + quantity);
            },
            out message
        );
    }

    public static bool RecordInventoryCount(int productId, int countedStocks, string remarks, string createdBy, out string message)
    {
        return SaveInventoryMovement(
            productId,
            countedStocks,
            "Inventory Count",
            remarks,
            createdBy,
            (currentStocks, currentSold) => (countedStocks, currentSold),
            out message
        );
    }

    public static DataTable GetInventoryTransactionsTable(string search)
    {
        var table = new DataTable();

        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();
            EnsureInventoryTransactionTable(conn);

            string query = @"SELECT id AS 'ID',
                                    transaction_date AS 'Date',
                                    transaction_type AS 'Transaction Type',
                                    product_name AS 'Product Name',
                                    quantity AS 'Quantity',
                                    previous_stocks AS 'Previous Stocks',
                                    new_stocks AS 'New Stocks',
                                    remarks AS 'Remarks',
                                    created_by AS 'Created By'
                             FROM inventory_transactions
                             WHERE transaction_type LIKE @search
                                OR product_name LIKE @search
                                OR remarks LIKE @search
                                OR created_by LIKE @search
                             ORDER BY transaction_date DESC, id DESC";

            using var adapter = new MySqlDataAdapter(query, conn);
            adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
            adapter.Fill(table);
        }
        catch
        {
        }

        return table;
    }

    public static DataTable GetInventoryStockReportTable()
    {
        var table = new DataTable();

        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string query = @"SELECT id AS 'Product ID',
                                    product_name AS 'Product Name',
                                    stocks AS 'Current Stocks',
                                    sold AS 'Total Sold',
                                    CASE
                                        WHEN stocks = 0 THEN 'Out of Stock'
                                        WHEN stocks <= 10 THEN 'Low Stock'
                                        ELSE 'Available'
                                    END AS 'Stock Status'
                             FROM products
                             ORDER BY product_name";

            using var adapter = new MySqlDataAdapter(query, conn);
            adapter.Fill(table);
        }
        catch
        {
        }

        return table;
    }

    public static DataTable GetSalesReportTable()
    {
        var table = new DataTable();

        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();

            string query = @"SELECT id AS 'Product ID',
                                    product_name AS 'Product Name',
                                    sold AS 'Quantity Sold',
                                    stocks AS 'Current Stocks'
                             FROM products
                             WHERE sold > 0
                             ORDER BY sold DESC, product_name";

            using var adapter = new MySqlDataAdapter(query, conn);
            adapter.Fill(table);
        }
        catch
        {
        }

        return table;
    }

    public static bool ExportTableToExcel(DataTable table, string filePath, string reportTitle, out string message)
    {
        try
        {
            var html = new StringBuilder();
            html.AppendLine("<html><head><meta charset=\"utf-8\">");
            html.AppendLine("<style>");
            html.AppendLine("body{font-family:Calibri,Arial,sans-serif;} h1{font-size:20px;} table{border-collapse:collapse;} th{background:#d9eaf7;font-weight:bold;} th,td{border:1px solid #777;padding:6px;}");
            html.AppendLine("</style></head><body>");
            html.AppendLine("<h1>" + EscapeHtml(reportTitle) + "</h1>");
            html.AppendLine("<p>Generated On: " + EscapeHtml(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")) + "</p>");
            html.AppendLine("<table>");
            html.AppendLine("<tr>");

            foreach (DataColumn column in table.Columns)
            {
                html.AppendLine("<th>" + EscapeHtml(column.ColumnName) + "</th>");
            }

            html.AppendLine("</tr>");

            foreach (DataRow row in table.Rows)
            {
                html.AppendLine("<tr>");

                foreach (DataColumn column in table.Columns)
                {
                    html.AppendLine("<td>" + EscapeHtml(row[column]?.ToString() ?? "") + "</td>");
                }

                html.AppendLine("</tr>");
            }

            html.AppendLine("</table>");
            html.AppendLine("</body></html>");

            File.WriteAllText(filePath, html.ToString(), Encoding.UTF8);

            message = "Excel report exported successfully.";
            return true;
        }
        catch (Exception ex)
        {
            message = "Failed to export Excel report: " + ex.Message;
            return false;
        }
    }

    public static bool ExportTableToCsv(DataTable table, string filePath, out string message)
    {
        try
        {
            var csv = new StringBuilder();

            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i > 0)
                {
                    csv.Append(',');
                }

                csv.Append(EscapeCsv(table.Columns[i].ColumnName));
            }

            csv.AppendLine();

            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    if (i > 0)
                    {
                        csv.Append(',');
                    }

                    csv.Append(EscapeCsv(row[i]?.ToString() ?? ""));
                }

                csv.AppendLine();
            }

            File.WriteAllText(filePath, csv.ToString(), Encoding.UTF8);

            message = "CSV report exported successfully. You can import this file into Google Sheets.";
            return true;
        }
        catch (Exception ex)
        {
            message = "Failed to export CSV report: " + ex.Message;
            return false;
        }
    }

    public static bool ExportTableToPdf(DataTable table, string filePath, string reportTitle, out string message)
    {
        try
        {
            var lines = new List<string>
            {
                reportTitle,
                "Generated On: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ""
            };

            string header = string.Join(" | ", table.Columns.Cast<DataColumn>().Select(c => ShortenText(c.ColumnName, 18)));
            lines.Add(header);
            lines.Add(new string('-', Math.Min(header.Length, 115)));

            foreach (DataRow row in table.Rows)
            {
                string line = string.Join(" | ", table.Columns.Cast<DataColumn>().Select(c => ShortenText(row[c]?.ToString() ?? "", 24)));

                while (line.Length > 115)
                {
                    lines.Add(line.Substring(0, 115));
                    line = "  " + line.Substring(115);
                }

                lines.Add(line);
            }

            WriteSimplePdf(filePath, lines);

            message = "PDF report exported successfully.";
            return true;
        }
        catch (Exception ex)
        {
            message = "Failed to export PDF report: " + ex.Message;
            return false;
        }
    }

    public static bool ExportTableToText(DataTable table, string filePath, string reportTitle, out string message)
    {
        try
        {
            var report = new StringBuilder();
            report.AppendLine(reportTitle.ToUpperInvariant());
            report.AppendLine("Generated On: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            report.AppendLine(new string('=', 80));
            report.AppendLine();

            foreach (DataColumn column in table.Columns)
            {
                report.Append(PadReportText(column.ColumnName, 22));
            }

            report.AppendLine();
            report.AppendLine(new string('-', Math.Min(table.Columns.Count * 22, 120)));

            foreach (DataRow row in table.Rows)
            {
                foreach (DataColumn column in table.Columns)
                {
                    report.Append(PadReportText(row[column]?.ToString() ?? "", 22));
                }

                report.AppendLine();
            }

            File.WriteAllText(filePath, report.ToString(), Encoding.UTF8);

            message = "Report exported successfully.";
            return true;
        }
        catch (Exception ex)
        {
            message = "Failed to export report: " + ex.Message;
            return false;
        }
    }

    public static bool GenerateSimpleReport(string filePath, out string message)
    {
        try
        {
            string report =
                "INVENTORY REPORT\n" +
                "========================\n" +
                "Generated On: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n\n" +
                "Total Products: " + GetTotalProducts() + "\n" +
                "Total Stocks: " + GetTotalStocks() + "\n" +
                "Total Sold: " + GetTotalSold() + "\n";

            File.WriteAllText(filePath, report);

            message = "Simple report generated successfully.";
            return true;
        }
        catch (Exception ex)
        {
            message = "Failed to generate report: " + ex.Message;
            return false;
        }
    }

    private static bool SaveInventoryMovement(
        int productId,
        int quantity,
        string transactionType,
        string remarks,
        string createdBy,
        Func<int, int, (int NewStocks, int NewSold)> movement,
        out string message)
    {
        if (quantity < 0)
        {
            message = "Quantity cannot be negative.";
            return false;
        }

        try
        {
            using var conn = MySqlConnectionClass.GetConnection();
            conn.Open();
            EnsureInventoryTransactionTable(conn);

            using var dbTransaction = conn.BeginTransaction();

            string selectQuery = @"SELECT product_name, stocks, sold
                                   FROM products
                                   WHERE id = @id
                                   LIMIT 1
                                   FOR UPDATE";

            string productName;
            int previousStocks;
            int currentSold;

            using (var selectCmd = new MySqlCommand(selectQuery, conn, dbTransaction))
            {
                selectCmd.Parameters.AddWithValue("@id", productId);

                using var reader = selectCmd.ExecuteReader();

                if (!reader.Read())
                {
                    message = "Product not found.";
                    return false;
                }

                productName = reader["product_name"].ToString() ?? "";
                previousStocks = Convert.ToInt32(reader["stocks"]);
                currentSold = Convert.ToInt32(reader["sold"]);
            }

            var result = movement(previousStocks, currentSold);

            string updateQuery = @"UPDATE products
                                   SET stocks = @stocks,
                                       sold = @sold
                                   WHERE id = @id";

            using (var updateCmd = new MySqlCommand(updateQuery, conn, dbTransaction))
            {
                updateCmd.Parameters.AddWithValue("@stocks", result.NewStocks);
                updateCmd.Parameters.AddWithValue("@sold", result.NewSold);
                updateCmd.Parameters.AddWithValue("@id", productId);
                updateCmd.ExecuteNonQuery();
            }

            LogInventoryTransaction(
                conn,
                transactionType,
                productId,
                productName,
                quantity,
                previousStocks,
                result.NewStocks,
                remarks,
                createdBy,
                dbTransaction
            );

            dbTransaction.Commit();

            message = transactionType + " saved successfully.";
            return true;
        }
        catch (Exception ex)
        {
            message = ex.Message.StartsWith("Database error:") ? ex.Message : "Database error: " + ex.Message;
            return false;
        }
    }

    private static void EnsureInventoryTransactionTable(MySqlConnection conn)
    {
        string query = @"CREATE TABLE IF NOT EXISTS inventory_transactions (
                            id INT AUTO_INCREMENT PRIMARY KEY,
                            transaction_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                            transaction_type VARCHAR(50) NOT NULL,
                            product_id INT NULL,
                            product_name VARCHAR(150) NOT NULL,
                            quantity INT NOT NULL,
                            previous_stocks INT NOT NULL,
                            new_stocks INT NOT NULL,
                            remarks VARCHAR(255) NULL,
                            created_by VARCHAR(150) NULL
                         )";

        using var cmd = new MySqlCommand(query, conn);
        cmd.ExecuteNonQuery();
    }

    private static void LogInventoryTransaction(
        MySqlConnection conn,
        string transactionType,
        int productId,
        string productName,
        int quantity,
        int previousStocks,
        int newStocks,
        string remarks,
        string createdBy,
        MySqlTransaction? dbTransaction = null)
    {
        string query = @"INSERT INTO inventory_transactions
                         (transaction_type, product_id, product_name, quantity, previous_stocks, new_stocks, remarks, created_by)
                         VALUES
                         (@transaction_type, @product_id, @product_name, @quantity, @previous_stocks, @new_stocks, @remarks, @created_by)";

        using var cmd = dbTransaction == null
            ? new MySqlCommand(query, conn)
            : new MySqlCommand(query, conn, dbTransaction);

        cmd.Parameters.AddWithValue("@transaction_type", transactionType);
        cmd.Parameters.AddWithValue("@product_id", productId);
        cmd.Parameters.AddWithValue("@product_name", productName);
        cmd.Parameters.AddWithValue("@quantity", quantity);
        cmd.Parameters.AddWithValue("@previous_stocks", previousStocks);
        cmd.Parameters.AddWithValue("@new_stocks", newStocks);
        cmd.Parameters.AddWithValue("@remarks", remarks);
        cmd.Parameters.AddWithValue("@created_by", createdBy);
        cmd.ExecuteNonQuery();
    }

    private static string EscapeHtml(string value)
    {
        return value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;");
    }

    private static string EscapeCsv(string value)
    {
        bool mustQuote = value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r');
        string escaped = value.Replace("\"", "\"\"");
        return mustQuote ? "\"" + escaped + "\"" : escaped;
    }

    private static void WriteSimplePdf(string filePath, List<string> lines)
    {
        const int linesPerPage = 42;
        var pageContents = new List<string>();

        for (int start = 0; start < lines.Count; start += linesPerPage)
        {
            var content = new StringBuilder();
            content.AppendLine("BT");
            content.AppendLine("/F1 9 Tf");
            content.AppendLine("40 790 Td");

            foreach (string rawLine in lines.Skip(start).Take(linesPerPage))
            {
                content.AppendLine("(" + EscapePdfText(rawLine) + ") Tj");
                content.AppendLine("0 -17 Td");
            }

            content.AppendLine("ET");
            pageContents.Add(content.ToString());
        }

        var objects = new List<string>
        {
            "<< /Type /Catalog /Pages 2 0 R >>",
            ""
        };

        int firstPageObject = 3;
        int firstContentObject = firstPageObject + pageContents.Count;
        var pageRefs = new List<string>();

        for (int i = 0; i < pageContents.Count; i++)
        {
            int pageObject = firstPageObject + i;
            int contentObject = firstContentObject + i;
            pageRefs.Add(pageObject + " 0 R");
            objects.Add("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 << /Type /Font /Subtype /Type1 /BaseFont /Courier >> >> >> /Contents " + contentObject + " 0 R >>");
        }

        objects[1] = "<< /Type /Pages /Kids [" + string.Join(" ", pageRefs) + "] /Count " + pageContents.Count + " >>";

        foreach (string pageContent in pageContents)
        {
            int byteLength = Encoding.ASCII.GetByteCount(pageContent);
            objects.Add("<< /Length " + byteLength + " >>\nstream\n" + pageContent + "endstream");
        }

        var pdf = new StringBuilder();
        var offsets = new List<int> { 0 };
        pdf.AppendLine("%PDF-1.4");

        for (int i = 0; i < objects.Count; i++)
        {
            offsets.Add(pdf.Length);
            pdf.AppendLine((i + 1) + " 0 obj");
            pdf.AppendLine(objects[i]);
            pdf.AppendLine("endobj");
        }

        int xrefOffset = pdf.Length;
        pdf.AppendLine("xref");
        pdf.AppendLine("0 " + (objects.Count + 1));
        pdf.AppendLine("0000000000 65535 f ");

        for (int i = 1; i < offsets.Count; i++)
        {
            pdf.AppendLine(offsets[i].ToString("D10") + " 00000 n ");
        }

        pdf.AppendLine("trailer");
        pdf.AppendLine("<< /Size " + (objects.Count + 1) + " /Root 1 0 R >>");
        pdf.AppendLine("startxref");
        pdf.AppendLine(xrefOffset.ToString());
        pdf.AppendLine("%%EOF");

        File.WriteAllText(filePath, pdf.ToString(), Encoding.ASCII);
    }

    private static string EscapePdfText(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("(", "\\(")
            .Replace(")", "\\)")
            .Replace("\r", " ")
            .Replace("\n", " ");
    }

    private static string ShortenText(string value, int maxLength)
    {
        string singleLine = value.Replace("\r", " ").Replace("\n", " ").Trim();

        if (singleLine.Length <= maxLength)
        {
            return singleLine;
        }

        return singleLine.Substring(0, maxLength - 3) + "...";
    }

    private static string PadReportText(string value, int width)
    {
        string text = ShortenText(value, width - 2);
        return text.PadRight(width);
    }

    private static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);

        using var pbkdf2 = new Rfc2898DeriveBytes(
            password,
            salt,
            100000,
            HashAlgorithmName.SHA256
        );

        byte[] hash = pbkdf2.GetBytes(32);

        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }

    private static bool VerifyPassword(string password, string storedPassword)
    {
        string[] parts = storedPassword.Split(':');

        if (parts.Length != 2)
        {
            return password == storedPassword;
        }

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] storedHash = Convert.FromBase64String(parts[1]);

        using var pbkdf2 = new Rfc2898DeriveBytes(
            password,
            salt,
            100000,
            HashAlgorithmName.SHA256
        );

        byte[] computedHash = pbkdf2.GetBytes(32);

        return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
    }
}
