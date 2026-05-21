using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

public class AdminDashboardForm : Form
{
    // ── Colors ───────────────────────────────────────────────────────────────
    private static readonly Color ColAccent    = Color.FromArgb(83, 74, 183);
    private static readonly Color ColSurface   = Color.FromArgb(248, 248, 252);
    private static readonly Color ColBorder    = Color.FromArgb(220, 220, 230);
    private static readonly Color ColText      = Color.FromArgb(30, 30, 40);
    private static readonly Color ColMuted     = Color.FromArgb(110, 110, 130);
    private static readonly Color ColGreen     = Color.FromArgb(15, 110, 86);
    private static readonly Color ColGreenBg   = Color.FromArgb(225, 245, 238);
    private static readonly Color ColRed       = Color.FromArgb(163, 45, 45);
    private static readonly Color ColRedBg     = Color.FromArgb(252, 235, 235);

    // ── Controls ─────────────────────────────────────────────────────────────
    private readonly TextBox      txtSearch;
    private readonly DataGridView dgvUsers;
    private readonly TextBox      txtFirstName;
    private readonly TextBox      txtLastName;
    private readonly TextBox      txtEmail;
    private readonly TextBox      txtMobileNumber;
    private readonly TextBox      txtPassword;
    private readonly ComboBox     cmbStatus;
    private readonly Label        lblPanelTitle;
    private readonly Label        lblSelectedInfo;

    private int selectedUserId = 0;

    public AdminDashboardForm(string adminEmail)
    {
        Text            = "Admin Dashboard — User Management";
        StartPosition   = FormStartPosition.CenterScreen;
        ClientSize      = new Size(1320, 800);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize     = new Size(1100, 700);
        BackColor       = ColSurface;
        Font            = new Font("Segoe UI", 10);

        // ── Top bar ───────────────────────────────────────────────────────
        var topBar = new Panel
        {
            Left      = 0, Top = 0,
            Width     = ClientSize.Width, Height = 64,
            BackColor = Color.White
        };
        topBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        var lblPageTitle = new Label
        {
            Text      = "User Management",
            Left      = 24, Top = 0,
            Width     = 240, Height = 64,
            TextAlign = ContentAlignment.MiddleLeft,
            Font      = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = ColText
        };

        var lblAdmin = new Label
        {
            Text      = "Logged in as: " + adminEmail,
            Left      = 270, Top = 0,
            Width     = 340, Height = 64,
            TextAlign = ContentAlignment.MiddleLeft,
            Font      = new Font("Segoe UI", 9),
            ForeColor = ColMuted
        };

        txtSearch = new TextBox
        {
            Left        = 660, Top = 18,
            Width       = 260, Height = 28,
            Font        = new Font("Segoe UI", 10),
            BorderStyle = BorderStyle.FixedSingle,
            ForeColor   = ColText,
            BackColor   = ColSurface
        };
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        var btnSearch  = MakeButton("Search",    ColAccent,   Color.White, 930, 18, 96, 28);
        var btnRefresh = MakeButton("↺ Refresh", Color.White, ColText,    1034, 18, 96, 28, bordered: true);
        btnSearch.Anchor  = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        var topSep = new Label
        {
            Left = 0, Top = 63, Width = 4000, Height = 1, BackColor = ColBorder
        };

        topBar.Controls.AddRange(new Control[]
        {
            lblPageTitle, lblAdmin, txtSearch, btnSearch, btnRefresh, topSep
        });

        // ── Stat cards ────────────────────────────────────────────────────
        var cardPanel = new Panel
        {
            Left  = 16, Top = 74,
            Width = 860, Height = 80
        };
        cardPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        var statDefs = new[]
        {
            ("Total Users", "—", Color.FromArgb(127, 119, 221)),
            ("Active",      "—", ColGreen),
            ("Inactive",    "—", ColRed),
        };

        for (int i = 0; i < statDefs.Length; i++)
        {
            var (title, val, accent) = statDefs[i];
            var card = new Panel
            {
                Left      = i * 220, Top = 0,
                Width     = 210, Height = 72,
                BackColor = Color.White
            };
            DrawBorder(card);

            var bar = new Label
            {
                Left = 0, Top = 0, Width = 4, Height = 72, BackColor = accent
            };
            var lbl = new Label
            {
                Text      = title,
                Left      = 18, Top = 14,
                AutoSize  = true,
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = ColMuted
            };
            var valLbl = new Label
            {
                Name      = "stat_" + title.Replace(" ", ""),
                Text      = val,
                Left      = 18, Top = 34,
                AutoSize  = true,
                Font      = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = ColText
            };
            card.Controls.AddRange(new Control[] { bar, lbl, valLbl });
            cardPanel.Controls.Add(card);
        }

        // ── DataGridView ──────────────────────────────────────────────────
        dgvUsers = new DataGridView
        {
            ReadOnly                  = true,
            AllowUserToAddRows        = false,
            AllowUserToDeleteRows     = false,
            SelectionMode             = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect               = false,
            AutoSizeColumnsMode       = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor           = Color.White,
            BorderStyle               = BorderStyle.None,
            RowHeadersVisible         = false,
            GridColor                 = ColBorder,
            Font                      = new Font("Segoe UI", 10),
            RowTemplate               = { Height = 40 },
            CellBorderStyle           = DataGridViewCellBorderStyle.SingleHorizontal,
            EnableHeadersVisualStyles = false
        };

        dgvUsers.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            Font               = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            BackColor          = ColSurface,
            ForeColor          = ColMuted,
            SelectionBackColor = ColSurface,
            SelectionForeColor = ColMuted,
            Padding            = new Padding(8, 0, 0, 0)
        };
        dgvUsers.ColumnHeadersHeight      = 38;
        dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

        dgvUsers.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor          = Color.White,
            ForeColor          = ColText,
            SelectionBackColor = Color.FromArgb(235, 233, 255),
            SelectionForeColor = ColText,
            Padding            = new Padding(8, 0, 0, 0)
        };
        dgvUsers.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor          = Color.FromArgb(250, 250, 253),
            SelectionBackColor = Color.FromArgb(235, 233, 255),
            SelectionForeColor = ColText
        };

        var gridWrapper = new Panel
        {
            Left        = 16, Top = 166,
            Width       = 860, Height = 594,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor   = Color.White
        };
        gridWrapper.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        dgvUsers.Dock = DockStyle.Fill;
        gridWrapper.Controls.Add(dgvUsers);

        // ── Right-side form panel ─────────────────────────────────────────
        // Wider (430px) with generous internal padding so nothing feels tight
        var panelForm = new Panel
        {
            Left      = 894, Top = 64,
            Width     = 410, Height = 700,
            BackColor = Color.White
        };
        panelForm.Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;

        var leftBorder = new Label
        {
            Left = 0, Top = 0, Width = 1, Height = 900, BackColor = ColBorder
        };
        leftBorder.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;

        lblPanelTitle = new Label
        {
            Text      = "Account Form",
            Left      = 24, Top = 22,
            Width     = 360,
            Font      = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = ColText
        };

        lblSelectedInfo = new Label
        {
            Text      = "Select a user or add a new one",
            Left      = 24, Top = 52,
            Width     = 360, Height = 18,
            Font      = new Font("Segoe UI", 9),
            ForeColor = ColMuted
        };

        var formTopSep = new Label
        {
            Left = 0, Top = 78, Width = 410, Height = 1, BackColor = ColBorder
        };

        // Fields — 24px left padding, wider inputs, 62px row gap so labels + boxes breathe
        int fy = 94, fGap = 62, fx = 24, fw = 362;

        txtFirstName    = MakeField(panelForm, "FIRST NAME", fx, fy, fw); fy += fGap;
        txtLastName     = MakeField(panelForm, "LAST NAME",  fx, fy, fw); fy += fGap;
        txtEmail        = MakeField(panelForm, "EMAIL",      fx, fy, fw); fy += fGap;
        txtMobileNumber = MakeField(panelForm, "MOBILE",     fx, fy, fw); fy += fGap;
        txtPassword     = MakeField(panelForm, "PASSWORD",   fx, fy, fw, isPassword: true); fy += fGap;

        var lblStatus = new Label
        {
            Text      = "STATUS",
            Left      = fx, Top = fy,
            AutoSize  = true,
            Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            ForeColor = ColMuted
        };
        cmbStatus = new ComboBox
        {
            Left          = fx, Top = fy + 20,
            Width         = fw, Height = 32,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font          = new Font("Segoe UI", 10),
            FlatStyle     = FlatStyle.Flat,
            BackColor     = ColSurface
        };
        cmbStatus.Items.AddRange(new string[] { "Active", "Inactive" });
        cmbStatus.SelectedIndex = 0;
        fy += fGap + 8;

        var actionSep = new Label
        {
            Left = 0, Top = fy, Width = 410, Height = 1, BackColor = ColBorder
        };
        fy += 18;

        // Buttons — taller (40px) with more vertical spacing between rows
        var btnAdd      = MakeButton("+ Add Account",    ColAccent,  Color.White, fx, fy, fw,        40); fy += 52;
        var btnUpdate   = MakeButton("✎ Update Account", Color.White, ColText,    fx, fy, fw,        40, bordered: true); fy += 52;
        int halfW       = fw / 2 - 6;
        var btnActive   = MakeButton("✔ Set Active",   ColGreenBg, ColGreen, fx,            fy, halfW, 38);
        var btnInactive = MakeButton("✖ Set Inactive", ColRedBg,   ColRed,   fx + halfW + 12, fy, halfW, 38);
        fy += 50;
        var btnClear    = MakeButton("Clear Form", ColSurface, ColMuted, fx, fy, fw, 36, bordered: true);

        panelForm.Controls.AddRange(new Control[]
        {
            leftBorder, lblPanelTitle, lblSelectedInfo, formTopSep,
            lblStatus, cmbStatus,
            actionSep,
            btnAdd, btnUpdate, btnActive, btnInactive, btnClear
        });

        // ── Wire events ───────────────────────────────────────────────────
        btnSearch.Click   += (s, e) => LoadUsers();
        btnRefresh.Click  += (s, e) => { txtSearch.Clear(); LoadUsers(); };
        txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadUsers(); };

        dgvUsers.CellClick += (s, e) =>
        {
            if (e.RowIndex < 0) return;
            var row = dgvUsers.Rows[e.RowIndex];
            selectedUserId       = Convert.ToInt32(row.Cells["ID"].Value);
            txtFirstName.Text    = row.Cells["First Name"].Value?.ToString() ?? "";
            txtLastName.Text     = row.Cells["Last Name"].Value?.ToString()  ?? "";
            txtEmail.Text        = row.Cells["Email"].Value?.ToString()      ?? "";
            txtMobileNumber.Text = row.Cells["Mobile"].Value?.ToString()     ?? "";
            cmbStatus.Text       = row.Cells["Status"].Value?.ToString()     ?? "Active";
            txtPassword.Clear();

            lblPanelTitle.Text   = txtFirstName.Text + " " + txtLastName.Text;
            lblSelectedInfo.Text = "Editing user ID #" + selectedUserId;
        };

        btnAdd.Click      += (s, e) => AddAccount();
        btnUpdate.Click   += (s, e) => UpdateAccount();
        btnActive.Click   += (s, e) => ChangeStatus("Active");
        btnInactive.Click += (s, e) => ChangeStatus("Inactive");
        btnClear.Click    += (s, e) => ClearForm();

        // ── Add to form ───────────────────────────────────────────────────
        Controls.AddRange(new Control[]
        {
            topBar,
            cardPanel,
            gridWrapper,
            panelForm
        });

        LoadUsers();
        UpdateStatCards();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static Button MakeButton(string text, Color bg, Color fg,
                                     int x, int y, int w, int h,
                                     bool bordered = false)
    {
        var btn = new Button
        {
            Text      = text,
            Left      = x, Top = y, Width = w, Height = h,
            FlatStyle = FlatStyle.Flat,
            BackColor = bg,
            ForeColor = fg,
            Font      = new Font("Segoe UI", 10),
            Cursor    = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize         = bordered ? 1 : 0;
        btn.FlatAppearance.BorderColor        = Color.FromArgb(210, 210, 220);
        btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(bg, 0.1f);
        return btn;
    }

    private static TextBox MakeField(Panel parent, string labelText,
                                     int x, int y, int w, bool isPassword = false)
    {
        parent.Controls.Add(new Label
        {
            Text      = labelText,
            Left      = x, Top = y,
            AutoSize  = true,
            Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(110, 110, 130)
        });
        var tb = new TextBox
        {
            Left                  = x, Top = y + 20,
            Width                 = w, Height = 30,
            Font                  = new Font("Segoe UI", 10),
            BorderStyle           = BorderStyle.FixedSingle,
            BackColor             = Color.FromArgb(248, 248, 252),
            UseSystemPasswordChar = isPassword
        };
        parent.Controls.Add(tb);
        return tb;
    }

    private static void DrawBorder(Control c)
    {
        c.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(220, 220, 230));
            e.Graphics.DrawRectangle(pen, 0, 0, c.Width - 1, c.Height - 1);
        };
    }

    // ── Data / business logic ─────────────────────────────────────────────────

    private void LoadUsers()
    {
        dgvUsers.DataSource = DatabaseHelper.GetUsersTable(txtSearch.Text.Trim());
        UpdateStatCards();
    }

    private void UpdateStatCards()
    {
        if (dgvUsers.DataSource is not DataTable dt) return;

        int total = dt.Rows.Count, active = 0, inactive = 0;
        foreach (DataRow row in dt.Rows)
        {
            string s = row["Status"]?.ToString() ?? "";
            if (s == "Active")        active++;
            else if (s == "Inactive") inactive++;
        }

        SetStat("stat_TotalUsers", total.ToString());
        SetStat("stat_Active",     active.ToString());
        SetStat("stat_Inactive",   inactive.ToString());
    }

    private void SetStat(string name, string value)
    {
        foreach (Control c in Controls)
            if (c is Panel outer)
                foreach (Control card in outer.Controls)
                    if (card is Panel inner)
                        foreach (Control cc in inner.Controls)
                            if (cc is Label l && l.Name == name)
                                l.Text = value;
    }

    private bool ValidateFields(bool requirePassword)
    {
        if (string.IsNullOrWhiteSpace(txtFirstName.Text)    ||
            string.IsNullOrWhiteSpace(txtLastName.Text)     ||
            string.IsNullOrWhiteSpace(txtEmail.Text)        ||
            string.IsNullOrWhiteSpace(txtMobileNumber.Text))
        {
            MessageBox.Show("Please fill in all required fields.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (!txtEmail.Text.Contains("@"))
        {
            MessageBox.Show("Invalid email address.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (requirePassword && txtPassword.Text.Length < 6)
        {
            MessageBox.Show("Password must be at least 6 characters.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    private void AddAccount()
    {
        if (!ValidateFields(true)) return;

        bool success = DatabaseHelper.AdminAddAccount(
            txtFirstName.Text.Trim(), txtLastName.Text.Trim(),
            txtEmail.Text.Trim(),     txtMobileNumber.Text.Trim(),
            txtPassword.Text, "User", cmbStatus.Text,
            out string message);

        MessageBox.Show(message, success ? "Success" : "Error",
            MessageBoxButtons.OK,
            success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

        if (success) { LoadUsers(); ClearForm(); }
    }

    private void UpdateAccount()
    {
        if (selectedUserId == 0)
        {
            MessageBox.Show("Please select a user.", "No selection",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!ValidateFields(false)) return;

        bool success = DatabaseHelper.AdminUpdateAccount(
            selectedUserId,
            txtFirstName.Text.Trim(), txtLastName.Text.Trim(),
            txtEmail.Text.Trim(),     txtMobileNumber.Text.Trim(),
            "User", cmbStatus.Text,
            out string message);

        MessageBox.Show(message, success ? "Success" : "Error",
            MessageBoxButtons.OK,
            success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

        if (success) { LoadUsers(); ClearForm(); }
    }

    private void ChangeStatus(string status)
    {
        if (selectedUserId == 0)
        {
            MessageBox.Show("Please select a user.", "No selection",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        bool success = DatabaseHelper.AdminChangeAccountStatus(
            selectedUserId, status, out string message);

        MessageBox.Show(message, success ? "Success" : "Error",
            MessageBoxButtons.OK,
            success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

        if (success) { LoadUsers(); ClearForm(); }
    }

    private void ClearForm()
    {
        selectedUserId = 0;
        txtFirstName.Clear();
        txtLastName.Clear();
        txtEmail.Clear();
        txtMobileNumber.Clear();
        txtPassword.Clear();
        cmbStatus.SelectedIndex = 0;
        dgvUsers.ClearSelection();

        lblPanelTitle.Text   = "Account Form";
        lblSelectedInfo.Text = "Select a user or add a new one";
    }
}