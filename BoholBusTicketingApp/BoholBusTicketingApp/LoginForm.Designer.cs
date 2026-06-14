#nullable enable
namespace BoholBusTicketingApp
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ClientSize = new System.Drawing.Size(500, 600);
            this.Name = "LoginForm";
            this.Text = "Login - Bohol Bus Ticketing";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // Main Panel Setup
            this.mainPanel = new System.Windows.Forms.Panel();
            this.mainPanel.AutoScroll = true;
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;

            // Header Section with Title and Subtitle
            this.headerPanel = new System.Windows.Forms.Panel();
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Height = 120;
            this.headerPanel.Padding = new System.Windows.Forms.Padding(20);

            this.titleLabel = new System.Windows.Forms.Label();
            this.titleLabel.Text = "Bohol Bus Ticketing";
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24, System.Drawing.FontStyle.Bold);
            this.titleLabel.AutoSize = false;
            this.titleLabel.Height = 40;
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.subtitleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel.Text = "Please sign in to your account";
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 11);
            this.subtitleLabel.AutoSize = false;
            this.subtitleLabel.Height = 25;
            this.subtitleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.subtitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.subtitleLabel.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);

            this.headerPanel.Controls.Add(this.subtitleLabel);
            this.headerPanel.Controls.Add(this.titleLabel);

            // Username Section
            this.usernamePanel = new System.Windows.Forms.Panel();
            this.usernamePanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.usernamePanel.Height = 90;
            this.usernamePanel.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);

            this.usernameLabel = new System.Windows.Forms.Label();
            this.usernameLabel.Text = "Username";
            this.usernameLabel.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.usernameLabel.AutoSize = false;
            this.usernameLabel.Height = 20;
            this.usernameLabel.Dock = System.Windows.Forms.DockStyle.Top;

            this.usernameTextBox = new System.Windows.Forms.TextBox();
            this.usernameTextBox.Height = 40;
            this.usernameTextBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.usernameTextBox.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.usernameTextBox.PlaceholderText = "Enter your username";

            this.usernamePanel.Controls.Add(this.usernameTextBox);
            this.usernamePanel.Controls.Add(this.usernameLabel);

            // Password Section
            this.passwordPanel = new System.Windows.Forms.Panel();
            this.passwordPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.passwordPanel.Height = 90;
            this.passwordPanel.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);

            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordLabel.Text = "Password";
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.passwordLabel.AutoSize = false;
            this.passwordLabel.Height = 20;
            this.passwordLabel.Dock = System.Windows.Forms.DockStyle.Top;

            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.passwordTextBox.Height = 40;
            this.passwordTextBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.passwordTextBox.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.passwordTextBox.UseSystemPasswordChar = true;
            this.passwordTextBox.PlaceholderText = "Enter your password";

            this.passwordPanel.Controls.Add(this.passwordTextBox);
            this.passwordPanel.Controls.Add(this.passwordLabel);

            // Role Selection Section
            this.rolePanel = new System.Windows.Forms.Panel();
            this.rolePanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.rolePanel.Height = 90;
            this.rolePanel.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);

            this.roleLabel = new System.Windows.Forms.Label();
            this.roleLabel.Text = "Login As";
            this.roleLabel.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.roleLabel.AutoSize = false;
            this.roleLabel.Height = 20;
            this.roleLabel.Dock = System.Windows.Forms.DockStyle.Top;

            this.roleComboBox = new System.Windows.Forms.ComboBox();
            this.roleComboBox.Height = 40;
            this.roleComboBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.roleComboBox.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.roleComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.roleComboBox.Items.AddRange(new object[] { "Conductor", "Admin" });
            this.roleComboBox.SelectedIndex = 0;

            this.rolePanel.Controls.Add(this.roleComboBox);
            this.rolePanel.Controls.Add(this.roleLabel);

            // Button Section
            this.buttonPanel = new System.Windows.Forms.Panel();
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonPanel.Height = 80;
            this.buttonPanel.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);

            this.loginButton = new System.Windows.Forms.Button();
            this.loginButton.Text = "LOGIN";
            this.loginButton.Height = 50;
            this.loginButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loginButton.TabIndex = 0;

            this.buttonPanel.Controls.Add(this.loginButton);

            // Add all sections to main panel
            this.mainPanel.Controls.Add(this.buttonPanel);
            this.mainPanel.Controls.Add(this.rolePanel);
            this.mainPanel.Controls.Add(this.passwordPanel);
            this.mainPanel.Controls.Add(this.usernamePanel);
            this.mainPanel.Controls.Add(this.headerPanel);

            this.Controls.Add(this.mainPanel);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel mainPanel = null!;
        private System.Windows.Forms.Panel headerPanel = null!;
        private System.Windows.Forms.Panel usernamePanel = null!;
        private System.Windows.Forms.Panel passwordPanel = null!;
        private System.Windows.Forms.Panel rolePanel = null!;
        private System.Windows.Forms.Panel buttonPanel = null!;

        private System.Windows.Forms.Label titleLabel = null!;
        private System.Windows.Forms.Label subtitleLabel = null!;
        private System.Windows.Forms.Label usernameLabel = null!;
        private System.Windows.Forms.Label passwordLabel = null!;
        private System.Windows.Forms.Label roleLabel = null!;

        private System.Windows.Forms.TextBox usernameTextBox = null!;
        private System.Windows.Forms.TextBox passwordTextBox = null!;
        private System.Windows.Forms.ComboBox roleComboBox = null!;

        private System.Windows.Forms.Button loginButton = null!;
    }
}
