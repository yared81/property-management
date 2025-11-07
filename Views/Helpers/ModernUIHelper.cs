using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PropertyManagement.Views.Helpers
{
    public static class ModernUIHelper
    {
        // Modern Color Palette
        public static class Colors
        {
            public static readonly Color Primary = Color.FromArgb(103, 126, 217);        // Modern Blue
            public static readonly Color PrimaryDark = Color.FromArgb(80, 100, 190);     // Darker Blue
            public static readonly Color PrimaryLight = Color.FromArgb(124, 144, 233);   // Lighter Blue
            public static readonly Color Secondary = Color.FromArgb(76, 175, 80);        // Green
            public static readonly Color Danger = Color.FromArgb(244, 67, 54);           // Red
            public static readonly Color Warning = Color.FromArgb(255, 152, 0);          // Orange
            public static readonly Color Background = Color.FromArgb(250, 250, 252);      // Light Gray Background
            public static readonly Color CardBackground = Color.White;
            public static readonly Color TextPrimary = Color.FromArgb(33, 33, 33);       // Dark Gray
            public static readonly Color TextSecondary = Color.FromArgb(117, 117, 117);  // Medium Gray
            public static readonly Color Border = Color.FromArgb(230, 230, 230);          // Light Border
            public static readonly Color Sidebar = Color.FromArgb(38, 50, 56);           // Dark Blue-Gray
            public static readonly Color SidebarHover = Color.FromArgb(55, 71, 79);     // Lighter Blue-Gray
            public static readonly Color SidebarActive = Color.FromArgb(103, 126, 217);  // Active Blue
        }

        // Apply modern button style
        public static void ApplyModernButtonStyle(Button button, Color backColor, int borderRadius = 8)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            button.Cursor = Cursors.Hand;
            button.Padding = new Padding(15, 8, 15, 8);
            
            // Add hover effect
            button.MouseEnter += (s, e) =>
            {
                button.BackColor = LightenColor(backColor, 10);
            };
            button.MouseLeave += (s, e) =>
            {
                button.BackColor = backColor;
            };
        }

        // Lighten color
        public static Color LightenColor(Color color, int percent)
        {
            return Color.FromArgb(
                Math.Min(255, color.R + percent),
                Math.Min(255, color.G + percent),
                Math.Min(255, color.B + percent)
            );
        }

        // Draw rounded rectangle
        public static GraphicsPath GetRoundedRectanglePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Apply modern textbox style
        public static void ApplyModernTextBoxStyle(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.White;
            textBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            textBox.ForeColor = Colors.TextPrimary;
            textBox.Padding = new Padding(10, 8, 10, 8);
        }

        // Apply modern label style
        public static void ApplyModernLabelStyle(Label label, bool isTitle = false)
        {
            if (isTitle)
            {
                label.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
                label.ForeColor = Colors.TextPrimary;
            }
            else
            {
                label.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
                label.ForeColor = Colors.TextSecondary;
            }
        }
    }
}

