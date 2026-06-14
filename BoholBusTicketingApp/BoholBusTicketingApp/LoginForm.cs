#nullable enable
using System;
using System.Windows.Forms;

namespace BoholBusTicketingApp
{
    public partial class LoginForm : Form
    {
        public string? SelectedRole { get; private set; }
        public string? EnteredUsername { get; private set; }

        private const string EmptyFieldsErrorMessage = "Please fill in all fields.";
        private const string InvalidCredentialsMessage = "Invalid username or password.";
        private const string SuccessMessage = "Login successful!";

        private readonly string ConductorUsername = "conductor";
        private readonly string ConductorPassword = "conductor123";
        private readonly string AdminUsername = "admin";
        private readonly string AdminPassword = "admin123";

        public LoginForm()
        {
            InitializeComponent();
            ThemeManager.StyleForm(this);
            StyleLoginControls();
        }

        private void StyleLoginControls()
        {
            StyleLoginTitle();
            StyleLoginInputFields();
            StyleLoginButton();
        }

        private void StyleLoginTitle()
        {
            titleLabel.Font = ThemeManager.Typography.Heading1;
            titleLabel.ForeColor = ThemeManager.Colors.TextPrimary;
            subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 11);
            subtitleLabel.ForeColor = ThemeManager.Colors.TextSecondary;
        }

        private void StyleLoginInputFields()
        {
            ThemeManager.StyleLabel(usernameLabel);
            ThemeManager.StyleTextBox(usernameTextBox);
            ThemeManager.StyleLabel(passwordLabel);
            ThemeManager.StyleTextBox(passwordTextBox);
            ThemeManager.StyleLabel(roleLabel);
            ThemeManager.StyleComboBox(roleComboBox);
        }

        private void StyleLoginButton()
        {
            ThemeManager.StyleButton(loginButton, isPrimary: true);
            loginButton.Click += LoginButton_Click;
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateLoginForm()) return;
            if (!AuthenticateUser())
            {
                MessageBox.Show(InvalidCredentialsMessage, "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show(SuccessMessage, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SelectedRole = roleComboBox.SelectedItem?.ToString();
            EnteredUsername = usernameTextBox.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool ValidateLoginForm()
        {
            if (string.IsNullOrEmpty(usernameTextBox.Text) || string.IsNullOrEmpty(passwordTextBox.Text) || roleComboBox.SelectedIndex == -1)
            {
                MessageBox.Show(EmptyFieldsErrorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool AuthenticateUser()
        {
            string username = usernameTextBox.Text.Trim();
            string password = passwordTextBox.Text;
            string role = roleComboBox.SelectedItem?.ToString() ?? "";

            if (role == "Conductor")
                return username == ConductorUsername && password == ConductorPassword;
            else if (role == "Admin")
                return username == AdminUsername && password == AdminPassword;
            return false;
        }
    }
}
