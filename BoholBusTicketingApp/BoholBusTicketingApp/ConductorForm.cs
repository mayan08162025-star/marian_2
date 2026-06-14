#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BusTicketingSystem.Models;
using BusTicketingSystem.Services;

namespace BoholBusTicketingApp
{
    public partial class ConductorForm : Form
    {
        private readonly ITicketingService? _ticketingService;
        private readonly LocationCoordinateProvider _locationProvider;
        private string _currentConductor = "Conductor";
        private const string DistanceFormat = "{0:F2} km";
        private const string FareFormat = "₱{0:F2}";
        private const string SameLocationErrorMessage = "Please select different locations.";
        private const string EmptyFieldsErrorMessage = "Please select both from and to locations.";
        private const string SuccessMessage = "Ticket created successfully!";

        public ConductorForm(ITicketingService? ticketingService = null, string? conductorName = null)
        {
            InitializeComponent();
            _ticketingService = ticketingService;
            _locationProvider = new LocationCoordinateProvider();
            if (!string.IsNullOrEmpty(conductorName)) _currentConductor = conductorName;
            ThemeManager.StyleForm(this);
            StyleConductorControls();
        }

        private void StyleConductorControls()
        {
            StyleConductorNavigation();
            StyleConductorTitle();
            StyleConductorInputFields();
            StyleConductorDisplayFields();
            StyleConductorButtons();
        }

        private void StyleConductorNavigation()
        {
            welcomeLabel.Text = $"Welcome, {_currentConductor}";
            welcomeLabel.ForeColor = System.Drawing.Color.White;
            logoutButton.Click += LogoutButton_Click;
        }

        private void StyleConductorTitle()
        {
            titleLabel.Font = ThemeManager.Typography.Heading1;
            titleLabel.ForeColor = ThemeManager.Colors.TextPrimary;
        }

        private void StyleConductorInputFields()
        {
            ThemeManager.StyleLabel(fromLocationLabel);
            ThemeManager.StyleComboBox(fromLocationComboBox);
            LoadLocations(fromLocationComboBox);
            fromLocationComboBox.SelectedIndexChanged += CalculateFare;

            ThemeManager.StyleLabel(toLocationLabel);
            ThemeManager.StyleComboBox(toLocationComboBox);
            LoadLocations(toLocationComboBox);
            toLocationComboBox.SelectedIndexChanged += CalculateFare;
        }

        private void StyleConductorDisplayFields()
        {
            ThemeManager.StyleLabel(distanceLabel);
            distanceValueLabel.Font = ThemeManager.Typography.BodyText;
            distanceValueLabel.ForeColor = ThemeManager.Colors.TextPrimary;

            ThemeManager.StyleLabel(fareLabel);
            fareValueLabel.ForeColor = ThemeManager.Colors.Success;
        }

        private void StyleConductorButtons()
        {
            ThemeManager.StyleButton(createButton, isPrimary: true);
            createButton.Click += CreateButton_Click;
            ThemeManager.StyleButton(cancelButton, isPrimary: false);
            cancelButton.Click += (s, e) => ClearForm();
        }

        private void LoadLocations(ComboBox comboBox)
        {
            comboBox.Items.Clear();
            var locations = _locationProvider.GetAllLocations().Keys.ToArray();
            comboBox.Items.AddRange(locations);
        }

        private void CalculateFare(object? sender, EventArgs e)
        {
            ResetFareDisplay();
            if (!GetSelectedLocations(out var fromLocation, out var toLocation)) return;
            if (!ValidateLocationSelection(fromLocation, toLocation)) return;
            if (!_locationProvider.TryGetCoordinates(fromLocation, out var fromCoords) ||
                !_locationProvider.TryGetCoordinates(toLocation, out var toCoords)) return;

            double distance = Services.FareCalculator.CalculateDistanceKm(
                fromCoords.lat, fromCoords.lon, toCoords.lat, toCoords.lon);
            double fare = Services.FareCalculator.CalculateFare(distance);
            UpdateFareDisplay(distance, fare);
        }

        private bool GetSelectedLocations(out string? fromLocation, out string? toLocation)
        {
            fromLocation = fromLocationComboBox.SelectedItem?.ToString();
            toLocation = toLocationComboBox.SelectedItem?.ToString();
            return fromLocation != null && toLocation != null &&
                   fromLocationComboBox.SelectedIndex != -1 && toLocationComboBox.SelectedIndex != -1;
        }

        private bool ValidateLocationSelection(string? fromLocation, string? toLocation)
        {
            if (fromLocation == toLocation)
            {
                MessageBox.Show(SameLocationErrorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                toLocationComboBox.SelectedIndex = -1;
                return false;
            }
            return true;
        }

        private void UpdateFareDisplay(double distance, double fare)
        {
            distanceValueLabel.Text = string.Format(DistanceFormat, distance);
            fareValueLabel.Text = string.Format(FareFormat, fare);
        }

        private void ResetFareDisplay()
        {
            distanceValueLabel.Text = string.Format(DistanceFormat, 0);
            fareValueLabel.Text = string.Format(FareFormat, 0);
        }

        private void CreateButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateTicketForm()) return;
            CreateAndSaveTicket();
        }

        private bool ValidateTicketForm()
        {
            if (fromLocationComboBox.SelectedIndex == -1 || toLocationComboBox.SelectedIndex == -1)
            {
                MessageBox.Show(EmptyFieldsErrorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void CreateAndSaveTicket()
        {
            try
            {
                var newTicket = CreateTicketFromForm();
                if (newTicket == null) return;
                if (_ticketingService != null) _ticketingService.CreateTicket(newTicket);
                MessageBox.Show(SuccessMessage, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Ticket? CreateTicketFromForm()
        {
            var fromLoc = fromLocationComboBox.SelectedItem?.ToString();
            var toLoc = toLocationComboBox.SelectedItem?.ToString();
            var fareText = ExtractFareValue(fareValueLabel.Text);
            if (fromLoc == null || toLoc == null || fareText == null) return null;
            if (!double.TryParse(fareText, out var fare)) return null;
            return new Ticket { PassengerName = "", FromLocation = fromLoc, ToLocation = toLoc, Fare = fare, DateIssued = DateTime.Now };
        }

        private string? ExtractFareValue(string displayText) => displayText?.Replace("₱", "").Replace(",", "").Trim();

        private void ClearForm()
        {
            fromLocationComboBox.SelectedIndex = -1;
            toLocationComboBox.SelectedIndex = -1;
            ResetFareDisplay();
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
