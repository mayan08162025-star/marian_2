using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BusTicketingSystem.Models;
using BusTicketingSystem.Services;

namespace BoholBusTicketingApp
{
    /// <summary>
    /// Form for creating new bus tickets with fare calculation.
    /// </summary>
    public partial class TicketForm : Form
    {
        private readonly ITicketingService? _ticketingService;
        private readonly ILocationService? _locationService;
        private readonly LocationCoordinateProvider _locationProvider;

        // Constants for display formatting
        private const string DistanceFormat = "{0:F2} km";
        private const string FareFormat = "₱{0:F2}";
        private const string CurrencySymbol = "₱";
        private const string SameLociationErrorMessage = "Please select different locations.";
        private const string EmptyFieldsErrorMessage = "Please fill in all fields.";
        private const string SuccessMessage = "Ticket created successfully!";

        public TicketForm(ITicketingService? ticketingService = null, ILocationService? locationService = null)
        {
            InitializeComponent();
            _ticketingService = ticketingService;
            _locationService = locationService;
            _locationProvider = new LocationCoordinateProvider();

            ThemeManager.StyleForm(this);
            StyleControls();
        }

        /// <summary>
        /// Applies consistent styling to all form controls.
        /// </summary>
        private void StyleControls()
        {
            StyleTitle();
            StyleInputFields();
            StyleDisplayFields();
            StyleButtons();
        }

        private void StyleTitle()
        {
            titleLabel.Font = ThemeManager.Typography.Heading1;
            titleLabel.ForeColor = ThemeManager.Colors.TextPrimary;
            titleLabel.Text = "Create New Ticket";
        }

        private void StyleInputFields()
        {
            // Passenger Name
            ThemeManager.StyleLabel(passengerNameLabel);
            ThemeManager.StyleTextBox(passengerNameTextBox);
            passengerNameTextBox.PlaceholderText = "Enter passenger name";

            // From Location
            ThemeManager.StyleLabel(fromLocationLabel);
            ThemeManager.StyleComboBox(fromLocationComboBox);
            LoadLocations(fromLocationComboBox);
            fromLocationComboBox.SelectedIndexChanged += CalculateFare;

            // To Location
            ThemeManager.StyleLabel(toLocationLabel);
            ThemeManager.StyleComboBox(toLocationComboBox);
            LoadLocations(toLocationComboBox);
            toLocationComboBox.SelectedIndexChanged += CalculateFare;
        }

        private void StyleDisplayFields()
        {
            // Distance display
            ThemeManager.StyleLabel(distanceLabel);
            distanceValueLabel.Font = ThemeManager.Typography.BodyText;
            distanceValueLabel.ForeColor = ThemeManager.Colors.TextPrimary;

            // Fare display
            ThemeManager.StyleLabel(fareLabel);
            fareValueLabel.Font = new System.Drawing.Font(
                ThemeManager.Typography.BodyText.FontFamily,
                ThemeManager.Typography.BodyText.Size,
                System.Drawing.FontStyle.Bold
            );
            fareValueLabel.ForeColor = ThemeManager.Colors.Success;
        }

        private void StyleButtons()
        {
            ThemeManager.StyleButton(createButton, isPrimary: true);
            createButton.Text = "CREATE TICKET";
            createButton.Click += CreateButton_Click;

            ThemeManager.StyleButton(cancelButton, isPrimary: false);
            cancelButton.Text = "CANCEL";
            cancelButton.Click += (s, e) => this.Close();
        }

        /// <summary>
        /// Loads locations into a ComboBox from the location provider.
        /// </summary>
        private void LoadLocations(ComboBox comboBox)
        {
            comboBox.Items.Clear();
            var locations = _locationProvider.GetAllLocations().Keys.ToArray();
            comboBox.Items.AddRange(locations);
        }

        /// <summary>
        /// Calculates and displays the fare based on selected locations.
        /// </summary>
        private void CalculateFare(object? sender, EventArgs e)
        {
            ResetFareDisplay();

            if (!GetSelectedLocations(out var fromLocation, out var toLocation))
            {
                return;
            }

            if (!ValidateLocationSelection(fromLocation, toLocation))
            {
                return;
            }

            if (!_locationProvider.TryGetCoordinates(fromLocation, out var fromCoords) ||
                !_locationProvider.TryGetCoordinates(toLocation, out var toCoords))
            {
                return;
            }

            double distance = Services.FareCalculator.CalculateDistanceKm(
                fromCoords.lat, fromCoords.lon, toCoords.lat, toCoords.lon
            );
            double fare = Services.FareCalculator.CalculateFare(distance);

            UpdateFareDisplay(distance, fare);
        }

        /// <summary>
        /// Gets the currently selected locations from dropdowns.
        /// </summary>
        private bool GetSelectedLocations(out string? fromLocation, out string? toLocation)
        {
            fromLocation = fromLocationComboBox.SelectedItem?.ToString();
            toLocation = toLocationComboBox.SelectedItem?.ToString();

            return fromLocation != null && toLocation != null &&
                   fromLocationComboBox.SelectedIndex != -1 &&
                   toLocationComboBox.SelectedIndex != -1;
        }

        /// <summary>
        /// Validates that selected locations are different.
        /// </summary>
        private bool ValidateLocationSelection(string? fromLocation, string? toLocation)
        {
            if (fromLocation == toLocation)
            {
                MessageBox.Show(
                    SameLociationErrorMessage,
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                toLocationComboBox.SelectedIndex = -1;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Updates the display with calculated distance and fare.
        /// </summary>
        private void UpdateFareDisplay(double distance, double fare)
        {
            distanceValueLabel.Text = string.Format(DistanceFormat, distance);
            fareValueLabel.Text = string.Format(FareFormat, fare);
        }

        /// <summary>
        /// Resets fare display to default values.
        /// </summary>
        private void ResetFareDisplay()
        {
            distanceValueLabel.Text = string.Format(DistanceFormat, 0);
            fareValueLabel.Text = string.Format(FareFormat, 0);
        }

        private void CreateButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateTicketForm())
            {
                return;
            }

            CreateAndSaveTicket();
        }

        /// <summary>
        /// Validates all required fields before creating a ticket.
        /// </summary>
        private bool ValidateTicketForm()
        {
            if (string.IsNullOrEmpty(passengerNameTextBox.Text) ||
                fromLocationComboBox.SelectedIndex == -1 ||
                toLocationComboBox.SelectedIndex == -1)
            {
                MessageBox.Show(
                    EmptyFieldsErrorMessage,
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            return true;
        }

        /// <summary>
        /// Creates and saves a new ticket with entered data.
        /// </summary>
        private void CreateAndSaveTicket()
        {
            try
            {
                var newTicket = CreateTicketFromForm();
                if (newTicket == null)
                {
                    return;
                }

                if (_ticketingService != null)
                {
                    _ticketingService.CreateTicket(newTicket);
                }

                MessageBox.Show(
                    SuccessMessage,
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ClearForm();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(
                    $"Invalid fare format: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error creating ticket: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        /// <summary>
        /// Creates a Ticket object from form input values.
        /// </summary>
        /// <returns>A new Ticket object or null if creation fails.</returns>
        private Ticket? CreateTicketFromForm()
        {
            var fromLoc = fromLocationComboBox.SelectedItem?.ToString();
            var toLoc = toLocationComboBox.SelectedItem?.ToString();
            var fareText = ExtractFareValue(fareValueLabel.Text);

            if (fromLoc == null || toLoc == null || fareText == null)
            {
                return null;
            }

            if (!double.TryParse(fareText, out var fare))
            {
                MessageBox.Show(
                    "Invalid fare value.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return null;
            }

            return new Ticket
            {
                PassengerName = passengerNameTextBox.Text.Trim(),
                FromLocation = fromLoc,
                ToLocation = toLoc,
                Fare = fare,
                DateIssued = DateTime.Now
            };
        }

        /// <summary>
        /// Extracts numeric fare value from display text (e.g., "₱150.00" → "150.00").
        /// </summary>
        private string? ExtractFareValue(string displayText)
        {
            return displayText?.Replace(CurrencySymbol, "").Replace(",", "").Trim();
        }

        /// <summary>
        /// Clears all form fields and resets to initial state.
        /// </summary>
        private void ClearForm()
        {
            passengerNameTextBox.Clear();
            fromLocationComboBox.SelectedIndex = -1;
            toLocationComboBox.SelectedIndex = -1;
            ResetFareDisplay();
        }
    }

    /// <summary>
    /// Provides location data and coordinate lookup.
    /// </summary>
    public class LocationCoordinateProvider
    {
        private readonly Dictionary<string, (double lat, double lon)> _coordinates;

        public LocationCoordinateProvider()
        {
            _coordinates = new Dictionary<string, (double, double)>
            {
                { "Tagbilaran", (9.6412, 123.8854) },
                { "Panglao", (9.5500, 123.7833) },
                { "Baclayon", (9.6833, 124.0500) },
                { "Loay", (9.8000, 124.1500) },
                { "Sierra Bullones", (9.7167, 124.2333) },
                { "Jagna", (9.8167, 123.8000) },
                { "Ubay", (9.8500, 123.9000) }
            };
        }

        /// <summary>
        /// Gets all available locations.
        /// </summary>
        public IReadOnlyDictionary<string, (double, double)> GetAllLocations() => _coordinates;

        /// <summary>
        /// Tries to get coordinates for a location.
        /// </summary>
        public bool TryGetCoordinates(string location, out (double lat, double lon) coordinates)
        {
            return _coordinates.TryGetValue(location, out coordinates);
        }
    }
}