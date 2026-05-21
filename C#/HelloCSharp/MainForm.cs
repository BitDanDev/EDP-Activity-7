using System.Drawing;
using System.Windows.Forms;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Login / Sign Up";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(760, 620);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        // BLUE THEME
        BackColor = Color.FromArgb(230, 240, 255);

        int formWidth = ClientSize.Width;
        int centerX = formWidth / 2;

        var lblTitle = new Label
        {
            Text = "Choose an option",
            AutoSize = true,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.DarkBlue,
            BackColor = Color.Transparent,
            Top = 45
        };
        lblTitle.Left = centerX - (lblTitle.PreferredWidth / 2);

        var lblSubtitle = new Label
        {
            Text = "Sign in to continue or create a new account",
            AutoSize = true,
            Font = new Font("Segoe UI", 11, FontStyle.Regular),
            ForeColor = Color.MidnightBlue,
            BackColor = Color.Transparent,
            Top = 100
        };
        lblSubtitle.Left = centerX - (lblSubtitle.PreferredWidth / 2);

        int buttonWidth = 170;
        int buttonHeight = 55;
        int buttonSpacing = 40;
        int totalButtonsWidth = (buttonWidth * 2) + buttonSpacing;
        int buttonsLeft = centerX - (totalButtonsWidth / 2);

        var btnSignUp = new Button
        {
            Text = "Sign Up",
            Left = buttonsLeft,
            Top = 160,
            Width = buttonWidth,
            Height = buttonHeight,
            BackColor = Color.RoyalBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        btnSignUp.FlatAppearance.BorderSize = 0;

        var btnLogin = new Button
        {
            Text = "Login",
            Left = buttonsLeft + buttonWidth + buttonSpacing,
            Top = 160,
            Width = buttonWidth,
            Height = buttonHeight,
            BackColor = Color.DodgerBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        btnLogin.FlatAppearance.BorderSize = 0;

        var lblAboutTitle = new Label
        {
            Text = "About the Program",
            AutoSize = true,
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.DarkBlue,
            BackColor = Color.Transparent,
            Top = 285
        };
        lblAboutTitle.Left = centerX - (lblAboutTitle.PreferredWidth / 2);

        var txtAbout = new TextBox
        {
            Left = 100,
            Top = 330,
            Width = 560,
            Height = 190,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 10),
            BackColor = Color.White,
            ForeColor = Color.Black,
            BorderStyle = BorderStyle.FixedSingle,
            Text =
                "This program is an inventory system that helps manage products, " +
                "monitor available stocks, and track sold items.\r\n\r\n" +
                "You can use this system to:\r\n" +
                "- create a user account\r\n" +
                "- log in securely\r\n" +
                "- recover your password\r\n" +
                "- view inventory records\r\n" +
                "- add products\r\n" +
                "- monitor stock and sales\r\n\r\n" +
                "Admins can also access user management by logging in with an admin account."
        };

        btnSignUp.Click += (sender, args) =>
        {
            var signupForm = new SignupForm();
            signupForm.ShowDialog();
        };

        btnLogin.Click += (sender, args) =>
        {
            var loginForm = new LoginForm();
            loginForm.ShowDialog();
        };

        Controls.AddRange(new Control[]
        {
            lblTitle,
            lblSubtitle,
            btnSignUp,
            btnLogin,
            lblAboutTitle,
            txtAbout
        });
    }
}