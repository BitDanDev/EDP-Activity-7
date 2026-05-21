using System.Drawing;
using System.Windows.Forms;

public class ForgotPasswordForm : Form
{
    public ForgotPasswordForm()
    {
        Text = "Password Recovery";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(700, 340);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblTitle = new Label
        {
            Text = "Recover Password",
            Left = 20,
            Top = 20,
            AutoSize = true,
            Font = new Font("Segoe UI", 16, FontStyle.Bold)
        };

        var lblEmail = new Label
        {
            Text = "Email:",
            Left = 20,
            Top = 80,
            AutoSize = true
        };

        var txtEmail = new TextBox
        {
            Left = 180,
            Top = 75,
            Width = 420
        };

        var lblMobileNumber = new Label
        {
            Text = "Mobile number:",
            Left = 20,
            Top = 130,
            AutoSize = true
        };

        var txtMobileNumber = new TextBox
        {
            Left = 180,
            Top = 125,
            Width = 420
        };

        var lblNewPassword = new Label
        {
            Text = "New password:",
            Left = 20,
            Top = 180,
            AutoSize = true
        };

        var txtNewPassword = new TextBox
        {
            Left = 180,
            Top = 175,
            Width = 420,
            UseSystemPasswordChar = true
        };

        var btnResetPassword = new Button
        {
            Text = "Reset Password",
            Left = 180,
            Top = 240,
            Width = 180,
            Height = 40
        };

        btnResetPassword.Click += (sender, args) =>
        {
            string email = txtEmail.Text.Trim();
            string mobileNumber = txtMobileNumber.Text.Trim();
            string newPassword = txtNewPassword.Text;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(mobileNumber) ||
                string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Please enter your email, mobile number, and new password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool success = DatabaseHelper.ResetPassword(email, mobileNumber, newPassword, out string message);

            if (success)
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        Controls.AddRange(new Control[]
        {
            lblTitle,
            lblEmail, txtEmail,
            lblMobileNumber, txtMobileNumber,
            lblNewPassword, txtNewPassword,
            btnResetPassword
        });
    }
}