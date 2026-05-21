using System.Drawing;
using System.Windows.Forms;

public class SignupForm : Form
{
    public SignupForm()
    {
        Text = "Sign Up";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(700, 360);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblFirstName = new Label
        {
            Text = "First name:",
            Left = 20,
            Top = 25,
            AutoSize = true
        };

        var txtFirstName = new TextBox
        {
            Left = 180,
            Top = 20,
            Width = 420
        };

        var lblLastName = new Label
        {
            Text = "Last name:",
            Left = 20,
            Top = 70,
            AutoSize = true
        };

        var txtLastName = new TextBox
        {
            Left = 180,
            Top = 65,
            Width = 420
        };

        var lblEmail = new Label
        {
            Text = "Email:",
            Left = 20,
            Top = 115,
            AutoSize = true
        };

        var txtEmail = new TextBox
        {
            Left = 180,
            Top = 110,
            Width = 420
        };

        var lblMobileNumber = new Label
        {
            Text = "Mobile number:",
            Left = 20,
            Top = 160,
            AutoSize = true
        };

        var txtMobileNumber = new TextBox
        {
            Left = 180,
            Top = 155,
            Width = 420
        };

        var lblPassword = new Label
        {
            Text = "Password:",
            Left = 20,
            Top = 205,
            AutoSize = true
        };

        var txtPassword = new TextBox
        {
            Left = 180,
            Top = 200,
            Width = 420,
            UseSystemPasswordChar = true
        };

        var btnSubmit = new Button
        {
            Text = "Create Account",
            Left = 180,
            Top = 260,
            Width = 180,
            Height = 45
        };

        btnSubmit.Click += (sender, args) =>
        {
            var firstName = txtFirstName.Text.Trim();
            var lastName = txtLastName.Text.Trim();
            var email = txtEmail.Text.Trim();
            var mobileNumber = txtMobileNumber.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(mobileNumber) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please fill in all fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (mobileNumber.Length < 11)
            {
                MessageBox.Show(
                    "Please enter a valid mobile number.",
                    "Invalid Mobile Number",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show(
                    "Password must be at least 6 characters long.",
                    "Weak Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool success = DatabaseHelper.InsertUser(
                firstName,
                lastName,
                email,
                mobileNumber,
                password,
                out string message
            );

            if (success)
            {
                MessageBox.Show(
                    "Account created successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                Close();
            }
            else
            {
                MessageBox.Show(
                    message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        };

        Controls.AddRange(new Control[]
        {
            lblFirstName, txtFirstName,
            lblLastName, txtLastName,
            lblEmail, txtEmail,
            lblMobileNumber, txtMobileNumber,
            lblPassword, txtPassword,
            btnSubmit
        });
    }
}