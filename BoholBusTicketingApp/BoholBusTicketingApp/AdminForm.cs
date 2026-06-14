#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BusTicketingSystem.Models;
using BusTicketingSystem.Services;

namespace BoholBusTicketingApp
{
    public partial class AdminForm : Form
    {
        private readonly ITicketingService? _ticketingService;
        private List<Ticket> _allTickets = new List<Ticket>();

        public AdminForm(ITicketingService? ticketingService = null)
        {
            InitializeComponent();
            _ticketingService = ticketingService;
            ThemeManager.StyleForm(this);
            StyleAdminControls();
            LoadTickets();
        }

        private void LoadTickets()
        {
            try
            {
                if (_ticketingService != null)
                    _allTickets = _ticketingService.GetAllTickets()?.ToList() ?? new List<Ticket>();
                DisplayTickets(_allTickets);
                UpdateTotalCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tickets: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StyleAdminControls()
        {
            StyleAdminNavigation();
            StyleAdminTitle();
            StyleAdminFilterSection();
            StyleAdminDataGrid();
            StyleAdminButtons();
        }

        private void StyleAdminNavigation()
        {
            welcomeLabel.Text = "Admin Dashboard";
            welcomeLabel.ForeColor = System.Drawing.Color.White;
            logoutButton.Click += LogoutButton_Click;
        }

        private void StyleAdminTitle()
        {
            titleLabel.Font = ThemeManager.Typography.Heading1;
            titleLabel.ForeColor = ThemeManager.Colors.TextPrimary;
        }

        private void StyleAdminFilterSection()
        {
            ThemeManager.StyleLabel(searchLabel);
            ThemeManager.StyleTextBox(searchTextBox);
            searchTextBox.TextChanged += SearchTextBox_TextChanged;
        }

        private void StyleAdminDataGrid()
        {
            ticketDataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            ticketDataGridView.BackgroundColor = System.Drawing.Color.White;
            ticketDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            ticketDataGridView.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            ticketDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            ticketDataGridView.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
        }

        private void StyleAdminButtons()
        {
            ThemeManager.StyleButton(refreshButton, isPrimary: true);
            refreshButton.Click += RefreshButton_Click;
            ThemeManager.StyleButton(exportButton, isPrimary: true);
            exportButton.Click += ExportButton_Click;
        }

        private void LoadTickets()
        {
            try
            {
                if (_ticketingService != null)
                    _allTickets = _ticketingService.GetAllTickets()?.ToList() ?? new List<Ticket>();
                DisplayTickets(_allTickets);
                UpdateTotalCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tickets: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayTickets(List<Ticket> tickets)
        {
            ticketDataGridView.Rows.Clear();
            foreach (var ticket in tickets)
            {
                ticketDataGridView.Rows.Add(
                    ticket.ID,
                    ticket.FromLocation,
                    ticket.ToLocation,
                    $"₱{ticket.Fare:F2}",
                    ticket.DateIssued.ToString("yyyy-MM-dd HH:mm:ss"));
            }
        }

        private void UpdateTotalCount() => totalLabel.Text = $"Total Tickets: {ticketDataGridView.Rows.Count}";

        private void SearchTextBox_TextChanged(object? sender, EventArgs e)
        {
            string searchTerm = searchTextBox.Text.ToLower();
            var filteredTickets = _allTickets.Where(t =>
                t.FromLocation.ToLower().Contains(searchTerm) ||
                t.ToLocation.ToLower().Contains(searchTerm)).ToList();
            DisplayTickets(filteredTickets);
            UpdateTotalCount();
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            searchTextBox.Clear();
            LoadTickets();
            MessageBox.Show("Tickets refreshed successfully!", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExportButton_Click(object? sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                saveDialog.FileName = $"Tickets_{DateTime.Now:yyyy-MM-dd_HHmmss}.csv";
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCsv(saveDialog.FileName);
                    MessageBox.Show("Tickets exported successfully!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting tickets: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsv(string filePath)
        {
            using (var writer = new System.IO.StreamWriter(filePath))
            {
                writer.WriteLine("ID,From Location,To Location,Fare,Date Issued");
                foreach (var ticket in _allTickets)
                {
                    writer.WriteLine($"{ticket.ID},{ticket.FromLocation},{ticket.ToLocation},₱{ticket.Fare:F2},{ticket.DateIssued:yyyy-MM-dd HH:mm:ss}");
                }
            }
        }

        private void LogoutButton_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }
    }
}
