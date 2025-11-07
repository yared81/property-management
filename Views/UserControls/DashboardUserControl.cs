using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using PropertyManagement.Data;
using PropertyManagement.Services;
using PropertyManagement.Views.Helpers;

namespace PropertyManagement.Views.UserControls
{
    public partial class DashboardUserControl : UserControl
    {
        private readonly DatabaseContext _dbContext;
        private SqliteRepository? _repository;

        public DashboardUserControl(DatabaseContext dbContext)
        {
            _dbContext = dbContext;
            InitializeComponent();
            SetupAdvancedStyles();
            LoadMetrics();
        }

        private void SetupAdvancedStyles()
        {
            this.BackColor = AdvancedUIHelper.Colors.Background;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
            
            // Apply advanced card styles with shadows
            ApplyAdvancedCardStyle(panelCard1, AdvancedUIHelper.Colors.Primary);
            ApplyAdvancedCardStyle(panelCard2, AdvancedUIHelper.Colors.Secondary);
            ApplyAdvancedCardStyle(panelCard3, AdvancedUIHelper.Colors.Danger);
            
            // Update title with advanced styling
            lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
            lblTitle.Padding = new Padding(0, 0, 0, 10);
            
            // Style value labels with larger, bolder fonts
            lblTotalValue.Font = new Font("Segoe UI", 42F, FontStyle.Bold, GraphicsUnit.Point);
            lblActiveValue.Font = new Font("Segoe UI", 42F, FontStyle.Bold, GraphicsUnit.Point);
            lblExpiredValue.Font = new Font("Segoe UI", 42F, FontStyle.Bold, GraphicsUnit.Point);
            
            // Style description labels
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            lblTotal.ForeColor = AdvancedUIHelper.Colors.TextSecondary;
            lblActive.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            lblActive.ForeColor = AdvancedUIHelper.Colors.TextSecondary;
            lblExpired.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            lblExpired.ForeColor = AdvancedUIHelper.Colors.TextSecondary;
            
            // Update progress bar style
            progressBar1.BackColor = AdvancedUIHelper.Colors.BorderLight;
            progressBar1.ForeColor = AdvancedUIHelper.Colors.Primary;
            progressBar1.Height = 16;
            progressBar1.Style = ProgressBarStyle.Continuous;
            
            lblProgress.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point);
            lblProgress.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
        }

        private void ApplyAdvancedCardStyle(Panel panel, Color accentColor)
        {
            panel.BackColor = AdvancedUIHelper.Colors.CardBackground;
            panel.BorderStyle = BorderStyle.None;
            
            panel.Paint += (s, e) =>
            {
                var pnl = s as Panel;
                if (pnl != null)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    var rect = pnl.ClientRectangle;
                    
                    // Draw card with shadow
                    AdvancedUIHelper.DrawRoundedRectangleWithShadow(e.Graphics, rect, 16, AdvancedUIHelper.Colors.CardBackground, 12);
                    
                    // Draw accent line at top
                    using (var brush = new LinearGradientBrush(
                        new Rectangle(0, 0, rect.Width, 4),
                        accentColor,
                        AdvancedUIHelper.LightenColor(accentColor, 20),
                        0f))
                    {
                        var topRect = new Rectangle(0, 0, rect.Width, 4);
                        var topPath = AdvancedUIHelper.GetRoundedRectanglePath(topRect, 16);
                        e.Graphics.FillPath(brush, topPath);
                    }
                }
            };
        }

        private void LoadMetrics()
        {
            try
            {
                _repository = new SqliteRepository(_dbContext);
                var all = _repository.GetAllProperties();
                
                var total = all.Count;
                var active = all.Count(p => p.Quantity > 0);
                var expired = all.Count(p => p.ExpiryDate.HasValue && p.ExpiryDate.Value < DateTime.Today);
                var lowStock = all.Count(p => p.Quantity < 10);
                var expiringSoon = all.Count(p => p.ExpiryDate.HasValue && p.ExpiryDate.Value >= DateTime.Today && p.ExpiryDate.Value <= DateTime.Today.AddDays(90));
                
                lblTotalValue.Text = total.ToString();
                lblActiveValue.Text = active.ToString();
                lblExpiredValue.Text = expired.ToString();
                
                // Load additional metrics if controls exist
                if (Controls.Find("lblLowStockValue", true).Length > 0)
                {
                    var lblLowStockValue = Controls.Find("lblLowStockValue", true)[0] as Label;
                    var lblExpiringSoonValue = Controls.Find("lblExpiringSoonValue", true).Length > 0 ? Controls.Find("lblExpiringSoonValue", true)[0] as Label : null;
                    var lblPendingValue = Controls.Find("lblPendingValue", true).Length > 0 ? Controls.Find("lblPendingValue", true)[0] as Label : null;
                    var listAlerts = Controls.Find("listAlerts", true).Length > 0 ? Controls.Find("listAlerts", true)[0] as ListBox : null;
                    
                    if (lblLowStockValue != null) lblLowStockValue.Text = lowStock.ToString();
                    if (lblExpiringSoonValue != null) lblExpiringSoonValue.Text = expiringSoon.ToString();
                    if (lblPendingValue != null) lblPendingValue.Text = "0";
                    
                    // Load alerts
                    if (listAlerts != null)
                    {
                        listAlerts.Items.Clear();
                        if (expired > 0) listAlerts.Items.Add($"⚠ {expired} assets have expired and need disposal review");
                        if (lowStock > 0) listAlerts.Items.Add($"📦 {lowStock} items are low in stock (< 10 units)");
                        if (expiringSoon > 0) listAlerts.Items.Add($"⏰ {expiringSoon} assets expiring within 90 days");
                        if (listAlerts.Items.Count == 0) listAlerts.Items.Add("✓ All systems operational - no critical alerts");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading metrics: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

