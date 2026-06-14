using System.Drawing;
using System.Windows.Forms;

namespace BoholBusTicketingApp
{
    /// <summary>
    /// Centralized theme management for consistent UI styling across the application.
    /// </summary>
    public static class ThemeManager
    {
        // ==================== SPACING & DIMENSIONS ====================
        public static class Spacing
        {
            public const int XSmall = 4;
            public const int Small = 8;
            public const int Medium = 16;
            public const int Large = 24;
            public const int XLarge = 32;
        }

        public static class Dimensions
        {
            public const int ButtonHeight = 40;
            public const int InputHeight = 35;
            public const int BorderRadius = 4;
            public const int BorderSize = 1;
        }

        // ==================== COLOR PALETTE ====================
        public static class Colors
        {
            // Primary - Professional Blue
            public static readonly Color Primary = Color.FromArgb(25, 103, 210);
            public static readonly Color PrimaryLight = Color.FromArgb(79, 195, 247);
            public static readonly Color PrimaryDark = Color.FromArgb(13, 71, 161);

            // Status Colors
            public static readonly Color Success = Color.FromArgb(56, 142, 60);
            public static readonly Color Warning = Color.FromArgb(251, 140, 0);
            public static readonly Color Danger = Color.FromArgb(211, 47, 47);
            public static readonly Color Info = Color.FromArgb(2, 136, 209);

            // Neutral Palette
            public static readonly Color Background = Color.FromArgb(250, 250, 250);
            public static readonly Color Surface = Color.White;
            public static readonly Color TextPrimary = Color.FromArgb(33, 33, 33);
            public static readonly Color TextSecondary = Color.FromArgb(117, 117, 117);
            public static readonly Color TextTertiary = Color.FromArgb(158, 158, 158);
            public static readonly Color Border = Color.FromArgb(224, 224, 224);
            public static readonly Color Disabled = Color.FromArgb(189, 189, 189);
            public static readonly Color Error = Color.FromArgb(229, 57, 53);
        }

        // ==================== TYPOGRAPHY ====================
        public static class Typography
        {
            public static readonly Font Heading1 = new Font("Segoe UI", 18, FontStyle.Bold);
            public static readonly Font Heading2 = new Font("Segoe UI", 14, FontStyle.Bold);
            public static readonly Font Heading3 = new Font("Segoe UI", 12, FontStyle.Bold);
            public static readonly Font ButtonText = new Font("Segoe UI", 11, FontStyle.Bold);
            public static readonly Font LabelText = new Font("Segoe UI", 10, FontStyle.Regular);
            public static readonly Font BodyText = new Font("Segoe UI", 9, FontStyle.Regular);
            public static readonly Font SmallText = new Font("Segoe UI", 8, FontStyle.Regular);
        }

        // ==================== LEGACY PROPERTIES (Deprecated) ====================
        // Kept for backward compatibility - use Colors class instead
        public static readonly Color PrimaryColor = Colors.Primary;
        public static readonly Color PrimaryLight = Colors.PrimaryLight;
        public static readonly Color PrimaryDark = Colors.PrimaryDark;
        public static readonly Color SuccessColor = Colors.Success;
        public static readonly Color WarningColor = Colors.Warning;
        public static readonly Color DangerColor = Colors.Danger;
        public static readonly Color BackgroundColor = Colors.Background;
        public static readonly Color SurfaceColor = Colors.Surface;
        public static readonly Color TextPrimary = Colors.TextPrimary;
        public static readonly Color TextSecondary = Colors.TextSecondary;
        public static readonly Color BorderColor = Colors.Border;
        public static readonly Color DisabledColor = Colors.Disabled;

        public static readonly Font HeadingFont = Typography.Heading1;
        public static readonly Font SubHeadingFont = Typography.Heading2;
        public static readonly Font ButtonFont = Typography.ButtonText;
        public static readonly Font LabelFont = Typography.LabelText;
        public static readonly Font BodyFont = Typography.BodyText;

        // ==================== STYLING METHODS ====================

        /// <summary>
        /// Styles a button with primary or secondary theme.
        /// </summary>
        public static void StyleButton(Button button, bool isPrimary = true)
        {
            if (button == null) return;

            button.Font = Typography.ButtonText;
            button.FlatStyle = FlatStyle.Flat;
            button.Cursor = Cursors.Hand;
            button.Height = Dimensions.ButtonHeight;
            button.FlatAppearance.BorderSize = 0;
            button.Padding = new Padding(Spacing.Medium);

            if (isPrimary)
            {
                button.BackColor = Colors.Primary;
                button.ForeColor = Color.White;
                button.FlatAppearance.MouseOverBackColor = Colors.PrimaryDark;
                button.FlatAppearance.MouseDownBackColor = Colors.PrimaryDark;
            }
            else
            {
                button.BackColor = Colors.Border;
                button.ForeColor = Colors.TextPrimary;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 200, 200);
                button.FlatAppearance.MouseDownBackColor = Colors.Disabled;
            }
        }

        /// <summary>
        /// Styles a TextBox with consistent appearance.
        /// </summary>
        public static void StyleTextBox(TextBox textBox)
        {
            if (textBox == null) return;

            textBox.Font = Typography.BodyText;
            textBox.ForeColor = Colors.TextPrimary;
            textBox.BackColor = Colors.Surface;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Height = Dimensions.InputHeight;
            textBox.Padding = new Padding(Spacing.Small);
        }

        /// <summary>
        /// Styles a ComboBox with consistent appearance.
        /// </summary>
        public static void StyleComboBox(ComboBox comboBox)
        {
            if (comboBox == null) return;

            comboBox.Font = Typography.BodyText;
            comboBox.ForeColor = Colors.TextPrimary;
            comboBox.BackColor = Colors.Surface;
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.Height = Dimensions.InputHeight;
        }

        /// <summary>
        /// Styles a Label with optional heading style.
        /// </summary>
        public static void StyleLabel(Label label, bool isHeading = false)
        {
            if (label == null) return;

            label.ForeColor = isHeading ? Colors.TextPrimary : Colors.TextSecondary;
            label.Font = isHeading ? Typography.Heading2 : Typography.LabelText;
            label.AutoSize = true;
        }

        /// <summary>
        /// Styles a Form with consistent background and settings.
        /// </summary>
        public static void StyleForm(Form form)
        {
            if (form == null) return;

            form.BackColor = Colors.Background;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Text = "Bohol Bus Ticketing System";
            form.Font = Typography.BodyText;
            form.Padding = new Padding(Spacing.Medium);
        }

        /// <summary>
        /// Styles a panel with optional accent border.
        /// </summary>
        public static void StylePanel(Panel panel, bool showBorder = false)
        {
            if (panel == null) return;

            panel.BackColor = Colors.Surface;
            if (showBorder)
            {
                panel.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        /// <summary>
        /// Creates a styled separator line.
        /// </summary>
        public static Panel CreateSeparator()
        {
            var separator = new Panel
            {
                Height = 1,
                BackColor = Colors.Border,
                Dock = DockStyle.Top,
                Margin = new Padding(0, Spacing.Medium, 0, Spacing.Medium)
            };
            return separator;
        }
    }
}