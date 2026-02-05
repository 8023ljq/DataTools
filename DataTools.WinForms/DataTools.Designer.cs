namespace DataTools.WinForms
{
    partial class DataTools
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.titleBar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClose = new global::DataTools.WinForms.Style.WindowControlButton(global::DataTools.WinForms.Style.WindowControlButton.ButtonType.Close);
            this.btnMax = new global::DataTools.WinForms.Style.WindowControlButton(global::DataTools.WinForms.Style.WindowControlButton.ButtonType.Maximize);
            this.btnMin = new global::DataTools.WinForms.Style.WindowControlButton(global::DataTools.WinForms.Style.WindowControlButton.ButtonType.Minimize);
            
            this.bodyContainer = new System.Windows.Forms.SplitContainer();
            this.navAddress = new global::DataTools.WinForms.Style.NavigationButton();
            
            this.rightContainer = new System.Windows.Forms.SplitContainer();
            this.centerPanel = new System.Windows.Forms.Panel();
            this.lblJsonAddr = new System.Windows.Forms.Label();
            this.txtJsonAddr = new System.Windows.Forms.TextBox();
            this.btnSync = new global::DataTools.WinForms.Style.FlatButton();
            this.progressBar = new System.Windows.Forms.ProgressBar();

            this.titleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bodyContainer)).BeginInit();
            this.bodyContainer.Panel1.SuspendLayout();
            this.bodyContainer.Panel2.SuspendLayout();
            this.bodyContainer.SuspendLayout();
            
            ((System.ComponentModel.ISupportInitialize)(this.rightContainer)).BeginInit();
            this.rightContainer.Panel1.SuspendLayout();
            this.rightContainer.SuspendLayout();
            
            this.centerPanel.SuspendLayout();
            this.SuspendLayout();

            // 
            // titleBar
            // 
            this.titleBar.BackColor = global::DataTools.WinForms.Style.ColorPalette.Surface;
            this.titleBar.Controls.Add(this.lblTitle);
            this.titleBar.Controls.Add(this.btnMin);
            this.titleBar.Controls.Add(this.btnMax);
            this.titleBar.Controls.Add(this.btnClose);
            this.titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleBar.Height = 32;
            this.titleBar.TabIndex = 0;

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = global::DataTools.WinForms.Style.ColorPalette.TextPrimary;
            this.lblTitle.Location = new System.Drawing.Point(10, 8);
            this.lblTitle.Text = "DataTools";
            this.lblTitle.Font = global::DataTools.WinForms.Style.AppFonts.Caption;

            // 
            // btnClose
            // 
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClose.TabIndex = 1;

            // 
            // btnMax
            // 
            this.btnMax.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnMax.TabIndex = 2;

            // 
            // btnMin
            // 
            this.btnMin.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnMin.TabIndex = 3;

            // 
            // bodyContainer
            // 
            this.bodyContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyContainer.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.bodyContainer.IsSplitterFixed = true;
            this.bodyContainer.SplitterWidth = 1;
            this.bodyContainer.BackColor = global::DataTools.WinForms.Style.ColorPalette.Border;

            // 
            // bodyContainer.Panel1
            // 
            this.bodyContainer.Panel1.BackColor = global::DataTools.WinForms.Style.ColorPalette.Surface;
            this.bodyContainer.Panel1.Controls.Add(this.navAddress);

            // 
            // bodyContainer.Panel2
            // 
            this.bodyContainer.Panel2.BackColor = global::DataTools.WinForms.Style.ColorPalette.Background;
            this.bodyContainer.Panel2.Controls.Add(this.rightContainer);

            // 
            // navAddress
            // 
            this.navAddress.Text = "省市区地址";
            this.navAddress.Location = new System.Drawing.Point(0, 10);
            this.navAddress.Width = 250;
            this.navAddress.ForeColor = global::DataTools.WinForms.Style.ColorPalette.TextPrimary;

            // 
            // rightContainer
            // 
            this.rightContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.rightContainer.FixedPanel = System.Windows.Forms.FixedPanel.None;
            this.rightContainer.IsSplitterFixed = true;
            this.rightContainer.SplitterWidth = 1;
            this.rightContainer.BackColor = global::DataTools.WinForms.Style.ColorPalette.Border;

            // 
            // rightContainer.Panel1
            // 
            this.rightContainer.Panel1.BackColor = global::DataTools.WinForms.Style.ColorPalette.Background;
            this.rightContainer.Panel1.Controls.Add(this.centerPanel);

            // 
            // centerPanel
            // 
            this.centerPanel.Controls.Add(this.lblJsonAddr);
            this.centerPanel.Controls.Add(this.txtJsonAddr);
            this.centerPanel.Controls.Add(this.btnSync);
            this.centerPanel.Controls.Add(this.progressBar); // 添加进度条
            this.centerPanel.Size = new System.Drawing.Size(650, 120); // 稍微调高
            this.centerPanel.BackColor = System.Drawing.Color.Transparent;

            // 
            // lblJsonAddr
            // 
            this.lblJsonAddr.Text = "JSON地址:";
            this.lblJsonAddr.ForeColor = global::DataTools.WinForms.Style.ColorPalette.TextPrimary;
            this.lblJsonAddr.Location = new System.Drawing.Point(10, 38);
            this.lblJsonAddr.AutoSize = true;
            this.lblJsonAddr.Font = global::DataTools.WinForms.Style.AppFonts.Body;

            // 
            // txtJsonAddr
            // 
            this.txtJsonAddr.Location = new System.Drawing.Point(90, 34);
            this.txtJsonAddr.Width = 400;
            this.txtJsonAddr.BackColor = global::DataTools.WinForms.Style.ColorPalette.ControlBackground;
            this.txtJsonAddr.ForeColor = global::DataTools.WinForms.Style.ColorPalette.TextPrimary;
            this.txtJsonAddr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtJsonAddr.Font = global::DataTools.WinForms.Style.AppFonts.Body;

            // 
            // btnSync
            // 
            this.btnSync.Text = "确认同步";
            this.btnSync.Location = new System.Drawing.Point(510, 32);
            this.btnSync.Size = new System.Drawing.Size(120, 32);
            this.btnSync.BackColor = global::DataTools.WinForms.Style.ColorPalette.Primary;
            this.btnSync.ForeColor = System.Drawing.Color.Black;

            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(90, 85);
            this.progressBar.Size = new System.Drawing.Size(540, 4); // 细长现代风格
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee; // 跑马灯
            this.progressBar.MarqueeAnimationSpeed = 30;
            this.progressBar.Visible = false;

            // 
            // DataTools
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.bodyContainer);
            this.Controls.Add(this.titleBar);
            this.Name = "DataTools";
            this.Text = "DataTools";
            this.titleBar.ResumeLayout(false);
            this.titleBar.PerformLayout();
            this.centerPanel.ResumeLayout(false);
            this.centerPanel.PerformLayout();
            this.bodyContainer.Panel1.ResumeLayout(false);
            this.bodyContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bodyContainer)).EndInit();
            this.bodyContainer.ResumeLayout(false);
            this.rightContainer.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.rightContainer)).EndInit();
            this.rightContainer.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel titleBar;
        private System.Windows.Forms.Label lblTitle;
        private global::DataTools.WinForms.Style.WindowControlButton btnClose;
        private global::DataTools.WinForms.Style.WindowControlButton btnMax;
        private global::DataTools.WinForms.Style.WindowControlButton btnMin;
        private System.Windows.Forms.SplitContainer bodyContainer;
        private System.Windows.Forms.SplitContainer rightContainer;
        private global::DataTools.WinForms.Style.NavigationButton navAddress;
        private System.Windows.Forms.Panel centerPanel;
        private System.Windows.Forms.Label lblJsonAddr;
        private System.Windows.Forms.TextBox txtJsonAddr;
        private global::DataTools.WinForms.Style.FlatButton btnSync;
        private System.Windows.Forms.ProgressBar progressBar;
    }
}