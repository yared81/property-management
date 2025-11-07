using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PropertyManagement.Views.Helpers
{
	public static class AdvancedUIHelper
	{
		public static class Colors
		{
			// Primary Colors
			public static readonly Color Primary = Color.FromArgb(103, 126, 217);
			public static readonly Color PrimaryDark = Color.FromArgb(80, 100, 190);
			public static readonly Color PrimaryLight = Color.FromArgb(124, 144, 233);
			public static readonly Color PrimaryGradientStart = Color.FromArgb(103, 126, 217);
			public static readonly Color PrimaryGradientEnd = Color.FromArgb(124, 144, 233);

			// Secondary Colors
			public static readonly Color Secondary = Color.FromArgb(76, 175, 80);
			public static readonly Color SecondaryDark = Color.FromArgb(56, 142, 60);
			public static readonly Color SecondaryLight = Color.FromArgb(129, 199, 132);

			// Accent Colors
			public static readonly Color Accent = Color.FromArgb(255, 152, 0);
			public static readonly Color Danger = Color.FromArgb(244, 67, 54);
			public static readonly Color Warning = Color.FromArgb(255, 193, 7);
			public static readonly Color Info = Color.FromArgb(33, 150, 243);

			// Background Colors
			public static readonly Color Background = Color.FromArgb(245, 247, 250);
			public static readonly Color CardBackground = Color.White;
			public static readonly Color Sidebar = Color.FromArgb(30, 41, 59);
			public static readonly Color SidebarDark = Color.FromArgb(15, 23, 42);
			public static readonly Color SidebarActive = Color.FromArgb(103, 126, 217);
			public static readonly Color SidebarHover = Color.FromArgb(51, 65, 85);

			// Text Colors
			public static readonly Color TextPrimary = Color.FromArgb(30, 41, 59);
			public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139);
			public static readonly Color TextLight = Color.FromArgb(148, 163, 184);
			public static readonly Color TextWhite = Color.White;

			// Border Colors
			public static readonly Color Border = Color.FromArgb(226, 232, 240);
			public static readonly Color BorderLight = Color.FromArgb(241, 245, 249);
		}

		// Draw advanced shadow
		public static void DrawShadow(Graphics g, Rectangle rect, int shadowSize = 8, float opacity = 0.15f)
		{
			using (var shadowPath = new GraphicsPath())
			{
				shadowPath.AddRectangle(rect);
				using (var brush = new PathGradientBrush(shadowPath))
				{
					brush.WrapMode = WrapMode.TileFlipXY;
					brush.CenterColor = Color.FromArgb((int)(255 * opacity), Color.Black);
					brush.SurroundColors = new[] { Color.Transparent };

					var shadowRect = new Rectangle(
						rect.X + shadowSize,
						rect.Y + shadowSize,
						rect.Width,
						rect.Height
					);

					g.FillRectangle(brush, shadowRect);
				}
			}
		}

		// Draw rounded rectangle with shadow
		public static void DrawRoundedRectangleWithShadow(Graphics g, Rectangle rect, int radius, Color fillColor, int shadowSize = 8)
		{
			// Draw shadow
			var shadowRect = new Rectangle(rect.X + shadowSize / 2, rect.Y + shadowSize / 2, rect.Width, rect.Height);
			DrawShadow(g, shadowRect, shadowSize, 0.12f);

			// Draw rounded rectangle
			using (var path = GetRoundedRectanglePath(rect, radius))
			using (var brush = new SolidBrush(fillColor))
			{
				g.FillPath(brush, path);
				using (var pen = new Pen(Colors.BorderLight, 1))
				{
					g.DrawPath(pen, path);
				}
			}
		}

		// Get rounded rectangle path
		public static GraphicsPath GetRoundedRectanglePath(Rectangle rect, int radius)
		{
			var path = new GraphicsPath();
			int diameter = radius * 2;

			path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
			path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
			path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
			path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
			path.CloseFigure();

			return path;
		}

		// Draw gradient button
		public static void DrawGradientButton(Graphics g, Rectangle rect, Color startColor, Color endColor, int radius = 8, bool pressed = false)
		{
			using (var path = GetRoundedRectanglePath(rect, radius))
			{
				LinearGradientBrush brush;
				if (pressed)
				{
					brush = new LinearGradientBrush(rect, endColor, startColor, 90f);
				}
				else
				{
					brush = new LinearGradientBrush(rect, startColor, endColor, 90f);
				}
				using (brush)
				{
					g.FillPath(brush, path);
				}
			}
		}

		// Apply advanced button style
		public static void ApplyAdvancedButtonStyle(Button button, Color startColor, Color endColor, int borderRadius = 10)
		{
			button.FlatStyle = FlatStyle.Flat;
			button.FlatAppearance.BorderSize = 0;
			button.BackColor = startColor;
			button.ForeColor = Color.White;
			button.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point);
			button.Cursor = Cursors.Hand;
			button.Padding = new Padding(20, 12, 20, 12);
			button.UseVisualStyleBackColor = false;

			// Custom paint for gradient background and text
			button.Paint += (s, e) =>
			{
				var btn = s as Button;
				if (btn != null)
				{
					e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
					
					// Draw gradient background
					using (var path = GetRoundedRectanglePath(btn.ClientRectangle, borderRadius))
					{
						Color bgColor = btn.BackColor == startColor ? startColor : btn.BackColor;
						using (var brush = new LinearGradientBrush(btn.ClientRectangle, bgColor, 
							bgColor == startColor ? endColor : LightenColor(bgColor, 5), 90f))
						{
							e.Graphics.FillPath(brush, path);
						}
					}
					
					// Draw text
					TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle, 
						btn.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
				}
			};

			button.MouseEnter += (s, e) =>
			{
				var btn = s as Button;
				if (btn != null)
				{
					btn.BackColor = LightenColor(startColor, 10);
					btn.Invalidate();
				}
			};

			button.MouseLeave += (s, e) =>
			{
				var btn = s as Button;
				if (btn != null)
				{
					btn.BackColor = startColor;
					btn.Invalidate();
				}
			};
		}

		// Apply modern card style with shadow
		public static void ApplyCardStyle(Panel panel, int shadowSize = 10)
		{
			panel.BackColor = Colors.CardBackground;
			panel.BorderStyle = BorderStyle.None;
			panel.Paint += (s, e) =>
			{
				var pnl = s as Panel;
				if (pnl != null)
				{
					e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
					DrawRoundedRectangleWithShadow(e.Graphics, pnl.ClientRectangle, 12, Colors.CardBackground, shadowSize);
				}
			};
		}

		// Lighten color
		public static Color LightenColor(Color color, int percent)
		{
			return Color.FromArgb(
				color.A,
				Math.Min(255, color.R + percent),
				Math.Min(255, color.G + percent),
				Math.Min(255, color.B + percent)
			);
		}

		// Darken color
		public static Color DarkenColor(Color color, int percent)
		{
			return Color.FromArgb(
				color.A,
				Math.Max(0, color.R - percent),
				Math.Max(0, color.G - percent),
				Math.Max(0, color.B - percent)
			);
		}

		// Apply glow effect
		public static void ApplyGlowEffect(Control control, Color glowColor, int blurRadius = 10)
		{
			control.Paint += (s, e) =>
			{
				var rect = control.ClientRectangle;
				using (var pen = new Pen(glowColor, blurRadius))
				{
					pen.LineJoin = LineJoin.Round;
					e.Graphics.DrawRectangle(pen, rect.X + blurRadius / 2, rect.Y + blurRadius / 2,
						rect.Width - blurRadius, rect.Height - blurRadius);
				}
			};
		}

		// Create gradient background
		public static void ApplyGradientBackground(Control control, Color startColor, Color endColor, float angle = 90f)
		{
			control.Paint += (s, e) =>
			{
				using (var brush = new LinearGradientBrush(control.ClientRectangle, startColor, endColor, angle))
				{
					e.Graphics.FillRectangle(brush, control.ClientRectangle);
				}
			};
		}

		// Animate button click
		public static void AnimateButtonClick(Button button)
		{
			var originalSize = button.Size;
			var originalLocation = button.Location;

			button.MouseDown += (s, e) =>
			{
				button.Size = new Size(originalSize.Width - 4, originalSize.Height - 2);
				button.Location = new Point(originalLocation.X + 2, originalLocation.Y + 1);
			};

			button.MouseUp += (s, e) =>
			{
				button.Size = originalSize;
				button.Location = originalLocation;
			};
		}

		// Create icon button
		public static void CreateIconButton(Button button, string icon, Color color, int size = 40)
		{
			button.Text = icon;
			button.Font = new Font("Segoe UI Symbol", size / 2);
			button.BackColor = color;
			button.ForeColor = Color.White;
			button.Size = new Size(size, size);
			button.FlatStyle = FlatStyle.Flat;
			button.FlatAppearance.BorderSize = 0;
			button.Cursor = Cursors.Hand;

			button.MouseEnter += (s, e) => button.BackColor = LightenColor(color, 15);
			button.MouseLeave += (s, e) => button.BackColor = color;
		}

	}
}

