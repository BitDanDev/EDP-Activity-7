using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

public class DashboardForm : Form
{
    private readonly string _userEmail;
    private readonly Label lblTotalProducts;
    private readonly Label lblTotalStocks;
    private readonly Label lblTotalSold;
    private readonly DataGridView dgvProducts;
    private readonly TextBox txtProductName;
    private readonly NumericUpDown numStocks;
    private readonly NumericUpDown numSold;
    private readonly ComboBox cmbTransactionType;
    private readonly ComboBox cmbTransactionProduct;
    private readonly NumericUpDown numTransactionQuantity;
    private readonly TextBox txtTransactionRemarks;
    private readonly ComboBox cmbReportType;
    private readonly DataGridView dgvTransactions;

    public DashboardForm(string userEmail)
    {
        _userEmail = userEmail;

        Text = "Inventory Dashboard";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1650, 1100);
        MinimumSize = new Size(1300, 800);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        AutoScroll = true;
        AutoScrollMinSize = new Size(1600, 1300);
        AutoScaleMode = AutoScaleMode.None;
        Font = new Font("Segoe UI", 10.5f);

        var user = DatabaseHelper.GetUserByEmail(userEmail);

        var pnlDashboard = new Panel
        {
            Left = 25,
            Top = 25,
            Width = 1120,
            Height = 1250,
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblWelcome = new Label
        {
            Text = $"Welcome, {user?.FirstName ?? "User"}!",
            Left = 25,
            Top = 20,
            AutoSize = true,
            Font = new Font("Segoe UI", 18, FontStyle.Bold)
        };

        var lblDashboardTitle = new Label
        {
            Text = "Inventory System Dashboard",
            Left = 25,
            Top = 100,
            AutoSize = true,
            Font = new Font("Segoe UI", 11, FontStyle.Regular)
        };

        var cardProducts = new Panel
        {
            Left = 25,
            Top = 150,
            Width = 320,
            Height = 110,
            BorderStyle = BorderStyle.FixedSingle
        };

        var cardStocks = new Panel
        {
            Left = 400,
            Top = 150,
            Width = 320,
            Height = 110,
            BorderStyle = BorderStyle.FixedSingle
        };

        var cardSold = new Panel
        {
            Left = 775,
            Top = 150,
            Width = 320,
            Height = 110,
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblCardProductsTitle = new Label
        {
            Text = "Total Products",
            Left = 18,
            Top = 14,
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        lblTotalProducts = new Label
        {
            Text = "0",
            Left = 18,
            Top = 42,
            AutoSize = true,
            Font = new Font("Segoe UI", 20, FontStyle.Bold)
        };

        cardProducts.Controls.Add(lblCardProductsTitle);
        cardProducts.Controls.Add(lblTotalProducts);

        var lblCardStocksTitle = new Label
        {
            Text = "Total Stocks",
            Left = 18,
            Top = 14,
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        lblTotalStocks = new Label
        {
            Text = "0",
            Left = 18,
            Top = 42,
            AutoSize = true,
            Font = new Font("Segoe UI", 20, FontStyle.Bold)
        };

        cardStocks.Controls.Add(lblCardStocksTitle);
        cardStocks.Controls.Add(lblTotalStocks);

        var lblCardSoldTitle = new Label
        {
            Text = "Total Sold",
            Left = 18,
            Top = 14,
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        lblTotalSold = new Label
        {
            Text = "0",
            Left = 18,
            Top = 42,
            AutoSize = true,
            Font = new Font("Segoe UI", 20, FontStyle.Bold)
        };

        cardSold.Controls.Add(lblCardSoldTitle);
        cardSold.Controls.Add(lblTotalSold);

        var lblProductsTable = new Label
        {
            Text = "Product List",
            Left = 25,
            Top = 260,
            AutoSize = true,
            Font = new Font("Segoe UI", 12, FontStyle.Bold)
        };

        dgvProducts = new DataGridView
        {
            Left = 25,
            Top = 320,
            Width = 1070,
            Height = 190,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };

        var lblAddProduct = new Label
        {
            Text = "Add Product",
            Left = 25,
            Top = 535,
            AutoSize = true,
            Font = new Font("Segoe UI", 12, FontStyle.Bold)
        };

        var lblProductName = new Label
        {
            Text = "Product name:",
            Left = 25,
            Top = 585,
            Width = 130
        };

        txtProductName = new TextBox
        {
            Left = 160,
            Top = 580,
            Width = 360,
            Height = 30
        };

        var lblStocks = new Label
        {
            Text = "Stocks:",
            Left = 560,
            Top = 585,
            Width = 70
        };

        numStocks = new NumericUpDown
        {
            Left = 635,
            Top = 580,
            Width = 120,
            Height = 30,
            Minimum = 0,
            Maximum = 100000
        };

        var lblSold = new Label
        {
            Text = "Sold:",
            Left = 795,
            Top = 585,
            Width = 50
        };

        numSold = new NumericUpDown
        {
            Left = 850,
            Top = 580,
            Width = 120,
            Height = 30,
            Minimum = 0,
            Maximum = 100000
        };

        var btnAddProduct = new Button
        {
            Text = "Add",
            Left = 1000,
            Top = 578,
            Width = 95,
            Height = 36
        };

        btnAddProduct.Click += (sender, args) =>
        {
            AddProductToInventory();
        };

        var lblTransactions = new Label
        {
            Text = "Transactions and Report",
            Left = 25,
            Top = 665,
            AutoSize = true,
            Font = new Font("Segoe UI", 12, FontStyle.Bold)
        };

        var lblTransactionType = new Label
        {
            Text = "Type:",
            Left = 25,
            Top = 720,
            Width = 90,
            Height = 50,
        };

        cmbTransactionType = new ComboBox
        {
            Left = 25,
            Top = 770,
            Width = 220,
            Height = 32,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbTransactionType.Items.AddRange(new string[] { "Stock In", "Sales Transaction", "Inventory Count" });
        cmbTransactionType.SelectedIndex = 0;

        var lblTransactionProduct = new Label
        {
            Text = "Product:",
            Left = 275,
            Top = 720,
            Width = 90,
            Height = 50,
        };

        cmbTransactionProduct = new ComboBox
        {
            Left = 275,
            Top = 770,
            Width = 255,
            Height = 32,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        var lblTransactionQuantity = new Label
        {
            Text = "Qty:",
            Left = 565,
            Top = 720,
            Width = 80,
            Height = 50,
        };

        numTransactionQuantity = new NumericUpDown
        {
            Left = 565,
            Top = 770,
            Width = 120,
            Height = 32,
            Minimum = 0,
            Maximum = 100000
        };

        var lblRemarks = new Label
        {
            Text = "Remarks:",
            Left = 720,
            Top = 720,
            Width = 100,
            Height = 50
        };

        txtTransactionRemarks = new TextBox
        {
            Left = 720,
            Top = 770,
            Width = 375,
            Height = 32
        };

        var btnRecordTransaction = new Button
        {
            Text = "Record",
            Left = 25,
            Top = 820,
            Width = 120,
            Height = 36
        };

        btnRecordTransaction.Click += (sender, args) =>
        {
            RecordInventoryTransaction();
        };

        var btnGenerateReport = new Button
        {
            Text = "Export Report",
            Left = 975,
            Top = 855,
            Width = 120,
            Height = 36
        };

        btnGenerateReport.Click += async (sender, args) =>
        {
            await ExportCurrentReportAsync(btnGenerateReport);
        };

        var lblReportType = new Label
        {
            Text = "Report:",
            Left = 25,
            Top = 863,
            Width = 70
        };

        cmbReportType = new ComboBox
        {
            Left = 100,
            Top = 858,
            Width = 320,
            Height = 32,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbReportType.Items.AddRange(new string[]
        {
            "Transaction Report",
            "Inventory Stock Report",
            "Sales Report"
        });
        cmbReportType.SelectedIndex = 0;
        cmbReportType.SelectedIndexChanged += (sender, args) =>
        {
            LoadSelectedReport();
        };

        var btnRefresh = new Button
        {
            Text = "Refresh",
            Left = 1005,
            Top = 665,
            Width = 90,
            Height = 34
        };

        btnRefresh.Click += (sender, args) =>
        {
            LoadDashboardData();
        };

        dgvTransactions = new DataGridView
        {
            Left = 25,
            Top = 910,
            Width = 1070,
            Height = 300,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            ScrollBars = ScrollBars.Both
        };

        pnlDashboard.Controls.AddRange(new Control[]
        {
            lblWelcome,
            lblDashboardTitle,
            cardProducts,
            cardStocks,
            cardSold,
            lblProductsTable,
            dgvProducts,
            lblAddProduct,
            lblProductName, txtProductName,
            lblStocks, numStocks,
            lblSold, numSold,
            btnAddProduct,
            lblTransactions,
            lblTransactionType, cmbTransactionType,
            lblTransactionProduct, cmbTransactionProduct,
            lblTransactionQuantity, numTransactionQuantity,
            lblRemarks, txtTransactionRemarks,
            btnRecordTransaction,
            lblReportType, cmbReportType,
            btnGenerateReport,
            btnRefresh,
            dgvTransactions
        });

        var pnlAccount = new Panel
        {
            Left = 1170,
            Top = 25,
            Width = 430,
            Height = 1250,
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblAccountTitle = new Label
        {
            Text = "See Account",
            Left = 25,
            Top = 30,
            AutoSize = true,
            Font = new Font("Segoe UI", 18, FontStyle.Bold)
        };

        var lblFirstName = new Label
        {
            Text = "First name:",
            Left = 25,
            Top = 110,
            Width = 135
        };

        var txtFirstName = new TextBox
        {
            Left = 170,
            Top = 105,
            Width = 220,
            ReadOnly = true,
            Text = user?.FirstName ?? ""
        };

        var lblLastName = new Label
        {
            Text = "Last name:",
            Left = 25,
            Top = 160,
            Width = 135
        };

        var txtLastName = new TextBox
        {
            Left = 170,
            Top = 155,
            Width = 220,
            ReadOnly = true,
            Text = user?.LastName ?? ""
        };

        var lblEmail = new Label
        {
            Text = "Email:",
            Left = 25,
            Top = 210,
            Width = 135
        };

        var txtEmail = new TextBox
        {
            Left = 170,
            Top = 205,
            Width = 220,
            ReadOnly = true,
            Text = user?.Email ?? userEmail
        };

        var lblChangePassword = new Label
        {
            Text = "Change Password",
            Left = 25,
            Top = 325,
            AutoSize = true,
            Font = new Font("Segoe UI", 18, FontStyle.Bold)
        };

        var lblCurrentPassword = new Label
        {
            Text = "Current password:",
            Left = 25,
            Top = 405,
            Width = 135
        };

        var txtCurrentPassword = new TextBox
        {
            Left = 170,
            Top = 400,
            Width = 220,
            UseSystemPasswordChar = true
        };

        var lblNewPassword = new Label
        {
            Text = "New password:",
            Left = 25,
            Top = 455,
            Width = 135
        };

        var txtNewPassword = new TextBox
        {
            Left = 170,
            Top = 450,
            Width = 220,
            UseSystemPasswordChar = true
        };

        var btnChangePassword = new Button
        {
            Text = "Change",
            Left = 170,
            Top = 505,
            Width = 130,
            Height = 36
        };

        btnChangePassword.Click += (sender, args) =>
        {
            var currentPassword = txtCurrentPassword.Text.Trim();
            var newPassword = txtNewPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show(
                    "Please enter both current and new password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (newPassword.Length < 6)
            {
                MessageBox.Show(
                    "New password must be at least 6 characters long.",
                    "Weak Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (currentPassword == newPassword)
            {
                MessageBox.Show(
                    "New password must be different from the current password.",
                    "Invalid Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool success = DatabaseHelper.UpdatePassword(_userEmail, currentPassword, newPassword, out string message);

            if (success)
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCurrentPassword.Clear();
                txtNewPassword.Clear();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        var btnLogout = new Button
        {
            Text = "Logout",
            Left = 170,
            Top = 625,
            Width = 130,
            Height = 40
        };

        btnLogout.Click += (sender, args) =>
        {
            Close();
        };

        pnlAccount.Controls.AddRange(new Control[]
        {
            lblAccountTitle,
            lblFirstName, txtFirstName,
            lblLastName, txtLastName,
            lblEmail, txtEmail,
            lblChangePassword,
            lblCurrentPassword, txtCurrentPassword,
            lblNewPassword, txtNewPassword,
            btnChangePassword,
            btnLogout
        });

        Controls.AddRange(new Control[]
        {
            pnlDashboard,
            pnlAccount
        });

        LoadDashboardData();
    }

    private void LoadDashboardData()
    {
        lblTotalProducts.Text = DatabaseHelper.GetTotalProducts().ToString();
        lblTotalStocks.Text = DatabaseHelper.GetTotalStocks().ToString();
        lblTotalSold.Text = DatabaseHelper.GetTotalSold().ToString();
        dgvProducts.DataSource = DatabaseHelper.GetProductsTable();
        LoadSelectedReport();

        int selectedProductId = 0;
        if (cmbTransactionProduct.SelectedValue is int currentId)
        {
            selectedProductId = currentId;
        }

        cmbTransactionProduct.DataSource = DatabaseHelper.GetProductLookupTable();
        cmbTransactionProduct.DisplayMember = "Product Name";
        cmbTransactionProduct.ValueMember = "ID";

        if (selectedProductId > 0)
        {
            cmbTransactionProduct.SelectedValue = selectedProductId;
        }
    }

    private void LoadSelectedReport()
    {
        if (cmbReportType.Text == "Inventory Stock Report")
        {
            dgvTransactions.DataSource = DatabaseHelper.GetInventoryStockReportTable();
        }
        else if (cmbReportType.Text == "Sales Report")
        {
            dgvTransactions.DataSource = DatabaseHelper.GetSalesReportTable();
        }
        else
        {
            dgvTransactions.DataSource = DatabaseHelper.GetInventoryTransactionsTable("");
        }

        ApplyReportGridWidths();
    }

    private void ApplyReportGridWidths()
    {
        foreach (DataGridViewColumn column in dgvTransactions.Columns)
        {
            column.Width = column.Name switch
            {
                "ID" => 70,
                "Date" => 160,
                "Transaction Type" => 180,
                "Product Name" => 170,
                "Quantity" => 100,
                "Previous Stocks" => 140,
                "New Stocks" => 120,
                "Remarks" => 220,
                "Created By" => 170,
                "Product ID" => 100,
                "Current Stocks" => 140,
                "Total Sold" => 120,
                "Stock Status" => 150,
                "Quantity Sold" => 130,
                "Stocks Before Sale" => 170,
                "Stocks After Sale" => 160,
                "Sold By" => 170,
                _ => 150
            };
        }
    }

    private void AddProductToInventory()
    {
        string productName = txtProductName.Text.Trim();
        int stocks = (int)numStocks.Value;
        int sold = (int)numSold.Value;

        if (string.IsNullOrWhiteSpace(productName))
        {
            MessageBox.Show("Please enter the product name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (sold > stocks)
        {
            MessageBox.Show("Sold cannot be greater than stocks.", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool success = DatabaseHelper.AddProduct(productName, stocks, sold, out string message);

        if (success)
        {
            MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtProductName.Clear();
            numStocks.Value = 0;
            numSold.Value = 0;
            LoadDashboardData();
        }
        else
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RecordInventoryTransaction()
    {
        if (cmbTransactionProduct.SelectedValue == null)
        {
            MessageBox.Show("Please select a product.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int productId = Convert.ToInt32(cmbTransactionProduct.SelectedValue);
        int quantity = (int)numTransactionQuantity.Value;
        string transactionType = cmbTransactionType.Text;
        string remarks = txtTransactionRemarks.Text.Trim();

        if (transactionType != "Inventory Count" && quantity <= 0)
        {
            MessageBox.Show("Quantity must be greater than zero.", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool success;
        if (transactionType == "Stock In")
        {
            success = DatabaseHelper.AddStockIn(productId, quantity, remarks, _userEmail, out string message);
            ShowTransactionResult(success, message);
        }
        else if (transactionType == "Sales Transaction")
        {
            success = DatabaseHelper.RecordSale(productId, quantity, remarks, _userEmail, out string message);
            ShowTransactionResult(success, message);
        }
        else
        {
            success = DatabaseHelper.RecordInventoryCount(productId, quantity, remarks, _userEmail, out string message);
            ShowTransactionResult(success, message);
        }
    }

    private void ShowTransactionResult(bool success, string message)
    {
        MessageBox.Show(
            message,
            success ? "Success" : "Error",
            MessageBoxButtons.OK,
            success ? MessageBoxIcon.Information : MessageBoxIcon.Error
        );

        if (!success)
        {
            return;
        }

        numTransactionQuantity.Value = 0;
        txtTransactionRemarks.Clear();
        LoadDashboardData();
    }

    private async Task ExportCurrentReportAsync(Button exportButton)
    {
        string originalText = exportButton.Text;

        try
        {
            if (dgvTransactions.DataSource is not DataTable table || table.Rows.Count == 0)
            {
                MessageBox.Show("No records to export for this report.", "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string reportTitle = cmbReportType.Text;
            string filePrefix = reportTitle.Replace(" ", "_");
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string folderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                "InventoryReports");
            string excelFilePath = Path.Combine(folderPath, filePrefix + "_" + timestamp + ".xlsx");
            string jsonFilePath  = Path.Combine(folderPath, filePrefix + "_" + timestamp + ".json");
            string txtFilePath   = Path.Combine(folderPath, filePrefix + "_" + timestamp + ".txt");

            var headers = table.Columns
                .Cast<DataColumn>()
                .Select(column => column.ColumnName)
                .ToList();

            var rows = table.Rows
                .Cast<DataRow>()
                .Take(500)
                .Select(row => headers.Select(header => row[header]?.ToString() ?? "").ToArray())
                .ToList();

            exportButton.Enabled = false;
            exportButton.Text = "Exporting...";
            Cursor = Cursors.WaitCursor;

            string message = await Task.Run(() =>
            {
                Directory.CreateDirectory(folderPath);
                ExcelReportExporter.ExportReport(excelFilePath, reportTitle, headers, rows, _userEmail);
                ExcelReportExporter.ExportJson(jsonFilePath, reportTitle, headers, rows, _userEmail);
                ExcelReportExporter.ExportTxt(txtFilePath, reportTitle, headers, rows, _userEmail);
                return "Report exported successfully:\n" + excelFilePath + "\n" + jsonFilePath + "\n" + txtFilePath;
            });

            MessageBox.Show(
                message,
                "Export Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Export failed: " + ex.Message,
                "Export Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        finally
        {
            Cursor = Cursors.Default;
            exportButton.Text = originalText;
            exportButton.Enabled = true;
        }
    }

    private static string BuildReportCsv(
        System.Collections.Generic.List<string> headers,
        System.Collections.Generic.List<string[]> rows)
    {
        int estimatedCapacity = Math.Max(256, (rows.Count + 1) * Math.Max(headers.Count * 18, 60));
        var csv = new StringBuilder(estimatedCapacity);

        AppendCsvRow(csv, headers);
        foreach (string[] row in rows)
        {
            AppendCsvRow(csv, row);
        }

        return csv.ToString();
    }

    private static void AppendCsvRow(StringBuilder csv, System.Collections.Generic.IEnumerable<string> values)
    {
        bool first = true;

        foreach (string value in values)
        {
            if (!first)
            {
                csv.Append(',');
            }

            csv.Append(EscapeCsvValue(value));
            first = false;
        }

        csv.AppendLine();
    }

    private static string EscapeCsvValue(string value)
    {
        string text = value.Replace("\r", " ").Replace("\n", " ").Trim();
        bool needsQuotes = text.Contains(',') || text.Contains('"');

        if (needsQuotes)
        {
            text = "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        return text;
    }
}