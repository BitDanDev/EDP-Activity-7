using System.Drawing;
using System.Windows.Forms;

public class LoginForm : Form
{
    public LoginForm()
    {
        Text = "Login";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(700, 230);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblEmail = new Label
        {
            Text = "Email:",
            Left = 20,
            Top = 45,
            AutoSize = true
        };

        var txtEmail = new TextBox
        {
            Left = 180,
            Top = 40,
            Width = 420
        };

        var lblPassword = new Label
        {
            Text = "Password:",
            Left = 20,
            Top = 95,
            AutoSize = true
        };

        var txtPassword = new TextBox
        {
            Left = 180,
            Top = 90,
            Width = 420,
            UseSystemPasswordChar = true
        };

        var btnLogin = new Button
        {
            Text = "Login",
            Left = 180,
            Top = 145,
            Width = 180,
            Height = 45
        };

        var btnForgotPassword = new Button
        {
            Text = "Forgot Password?",
            Left = 380,
            Top = 145,
            Width = 180,
            Height = 45
        };

        btnLogin.Click += (sender, args) =>
        {
            var email = txtEmail.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please fill in email and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool success = DatabaseHelper.ValidateLoginWithRole(
                email,
                password,
                out string role,
                out string message
            );

            if (success)
            {
                Hide();

                if (role == "Admin")
                {
                    var adminDashboard = new AdminDashboardForm(email);
                    adminDashboard.ShowDialog();
                }
                else
                {
                    var dashboardForm = new DashboardForm(email);
                    dashboardForm.ShowDialog();
                }

                Close();
            }
            else
            {
                MessageBox.Show(
                    message,
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        };

        btnForgotPassword.Click += (sender, args) =>
        {
            var forgotPasswordForm = new ForgotPasswordForm();
            forgotPasswordForm.ShowDialog();
        };

        Controls.AddRange(new Control[]
        {
            lblEmail, txtEmail,
            lblPassword, txtPassword,
            btnLogin,
            btnForgotPassword
        });
    }
}