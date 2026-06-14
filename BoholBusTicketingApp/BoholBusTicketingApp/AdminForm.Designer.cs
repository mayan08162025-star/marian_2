#nullable enable
namespace BoholBusTicketingApp
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Name = "AdminForm";
            this.Text = "Admin Dashboard - Ticket Inventory";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.mainPanel = new System.Windows.Forms.Panel();
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;

            // Navigation Bar
            this.navPanel = new System.Windows.Forms.Panel();
            this.navPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.navPanel.Height = 60;
            this.navPanel.Padding = new System.Windows.Forms.Padding(20);
            this.navPanel.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);

            this.welcomeLabel = new System.Windows.Forms.Label();
            this.welcomeLabel.Text = "Admin Dashboard";
            this.welcomeLabel.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.welcomeLabel.ForeColor = System.Drawing.Color.White;
            this.welcomeLabel.AutoSize = false;
            this.welcomeLabel.Height = 20;
            this.welcomeLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.welcomeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.logoutButton = new System.Windows.Forms.Button();
            this.logoutButton.Text = "LOGOUT";
            this.logoutButton.Width = 100;
            this.logoutButton.Height = 35;
            this.logoutButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.logoutButton.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.logoutButton.ForeColor = System.Drawing.Color.White;
            this.logoutButton.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);

            this.navPanel.Controls.Add(this.logoutButton);
            this.navPanel.Controls.Add(this.welcomeLabel);

            // Header
            this.headerPanel = new System.Windows.Forms.Panel();
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Height = 80;
            this.headerPanel.Padding = new System.Windows.Forms.Padding(20);

            this.titleLabel = new System.Windows.Forms.Label();
            this.titleLabel.Text = "Ticket Inventory";
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 20, System.Drawing.FontStyle.Bold);
            this.titleLabel.AutoSize = false;
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.headerPanel.Controls.Add(this.titleLabel);

            // Filter Panel
            this.filterPanel = new System.Windows.Forms.Panel();
            this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterPanel.Height = 70;
            this.filterPanel.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);

            this.searchLabel = new System.Windows.Forms.Label();
            this.searchLabel.Text = "Search:";
            this.searchLabel.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.searchLabel.AutoSize = true;
            this.searchLabel.Location = new System.Drawing.Point(10, 10);

            this.searchTextBox = new System.Windows.Forms.TextBox();
            this.searchTextBox.Width = 250;
            this.searchTextBox.Height = 35;
            this.searchTextBox.Location = new System.Drawing.Point(70, 10);
            this.searchTextBox.PlaceholderText = "Search by location";

            this.refreshButton = new System.Windows.Forms.Button();
            this.refreshButton.Text = "REFRESH";
            this.refreshButton.Width = 100;
            this.refreshButton.Height = 35;
            this.refreshButton.Location = new System.Drawing.Point(330, 10);

            this.exportButton = new System.Windows.Forms.Button();
            this.exportButton.Text = "EXPORT";
            this.exportButton.Width = 100;
            this.exportButton.Height = 35;
            this.exportButton.Location = new System.Drawing.Point(440, 10);

            this.filterPanel.Controls.Add(this.exportButton);
            this.filterPanel.Controls.Add(this.refreshButton);
            this.filterPanel.Controls.Add(this.searchTextBox);
            this.filterPanel.Controls.Add(this.searchLabel);

            // Grid Panel
            this.gridPanel = new System.Windows.Forms.Panel();
            this.gridPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPanel.Padding = new System.Windows.Forms.Padding(20);

            this.ticketDataGridView = new System.Windows.Forms.DataGridView();
            this.ticketDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ticketDataGridView.AllowUserToAddRows = false;
            this.ticketDataGridView.AllowUserToDeleteRows = false;
            this.ticketDataGridView.ReadOnly = true;
            this.ticketDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ticketDataGridView.RowHeadersVisible = false;

            this.ticketDataGridView.Columns.Add("ID", "ID");
            this.ticketDataGridView.Columns.Add("FromLocation", "From");
            this.ticketDataGridView.Columns.Add("ToLocation", "To");
            this.ticketDataGridView.Columns.Add("Fare", "Fare");
            this.ticketDataGridView.Columns.Add("DateIssued", "Date Issued");

            this.ticketDataGridView.Columns[0].Width = 60;
            this.ticketDataGridView.Columns[1].Width = 150;
            this.ticketDataGridView.Columns[2].Width = 150;
            this.ticketDataGridView.Columns[3].Width = 100;
            this.ticketDataGridView.Columns[4].Width = 150;

            this.gridPanel.Controls.Add(this.ticketDataGridView);

            // Footer Panel
            this.footerPanel = new System.Windows.Forms.Panel();
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Height = 50;
            this.footerPanel.Padding = new System.Windows.Forms.Padding(20);

            this.totalLabel = new System.Windows.Forms.Label();
            this.totalLabel.Text = "Total Tickets: 0";
            this.totalLabel.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.totalLabel.AutoSize = false;
            this.totalLabel.Height = 20;
            this.totalLabel.Dock = System.Windows.Forms.DockStyle.Left;

            this.footerPanel.Controls.Add(this.totalLabel);

            // Add All to Main Panel
            this.mainPanel.Controls.Add(this.gridPanel);
            this.mainPanel.Controls.Add(this.filterPanel);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Controls.Add(this.navPanel);
            this.mainPanel.Controls.Add(this.footerPanel);

            this.Controls.Add(this.mainPanel);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel mainPanel = null!;
        private System.Windows.Forms.Panel navPanel = null!;
        private System.Windows.Forms.Panel headerPanel = null!;
        private System.Windows.Forms.Panel filterPanel = null!;
        private System.Windows.Forms.Panel gridPanel = null!;
        private System.Windows.Forms.Panel footerPanel = null!;

        private System.Windows.Forms.Label welcomeLabel = null!;
        private System.Windows.Forms.Label titleLabel = null!;
        private System.Windows.Forms.Label searchLabel = null!;
        private System.Windows.Forms.Label totalLabel = null!;

        private System.Windows.Forms.TextBox searchTextBox = null!;
        private System.Windows.Forms.DataGridView ticketDataGridView = null!;

        private System.Windows.Forms.Button logoutButton = null!;
        private System.Windows.Forms.Button refreshButton = null!;
        private System.Windows.Forms.Button exportButton = null!;
    }
}
