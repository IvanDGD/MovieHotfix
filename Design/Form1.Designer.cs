
namespace Design
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            MenuPanel = new System.Windows.Forms.Panel();
            MoviesButton = new System.Windows.Forms.Button();
            LogoPanel = new System.Windows.Forms.Panel();
            LogoLabel = new System.Windows.Forms.Label();
            TitlePanel = new System.Windows.Forms.Panel();
            MinimizeButton = new System.Windows.Forms.Button();
            MaximizeButton = new System.Windows.Forms.Button();
            CloseFormButton = new System.Windows.Forms.Button();
            CloseButton = new System.Windows.Forms.Button();
            TitleLabel = new System.Windows.Forms.Label();
            DesktopPanel = new System.Windows.Forms.Panel();
            MenuPanel.SuspendLayout();
            LogoPanel.SuspendLayout();
            TitlePanel.SuspendLayout();
            SuspendLayout();
            // 
            // MenuPanel
            // 
            MenuPanel.Controls.Add(MoviesButton);
            MenuPanel.Controls.Add(LogoPanel);
            MenuPanel.Dock = System.Windows.Forms.DockStyle.Left;
            MenuPanel.Location = new System.Drawing.Point(0, 0);
            MenuPanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            MenuPanel.Name = "MenuPanel";
            MenuPanel.Size = new System.Drawing.Size(251, 777);
            MenuPanel.TabIndex = 0;
            // 
            // MoviesButton
            // 
            MoviesButton.Dock = System.Windows.Forms.DockStyle.Top;
            MoviesButton.FlatAppearance.BorderSize = 0;
            MoviesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            MoviesButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            MoviesButton.ForeColor = System.Drawing.Color.Gainsboro;
            MoviesButton.Image = Properties.Resources.movie;
            MoviesButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            MoviesButton.Location = new System.Drawing.Point(0, 107);
            MoviesButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            MoviesButton.Name = "MoviesButton";
            MoviesButton.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            MoviesButton.Size = new System.Drawing.Size(251, 80);
            MoviesButton.TabIndex = 1;
            MoviesButton.Text = "   Movies";
            MoviesButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            MoviesButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            MoviesButton.UseVisualStyleBackColor = true;
            MoviesButton.Click += MoviesButton_Click;
            // 
            // LogoPanel
            // 
            LogoPanel.Controls.Add(LogoLabel);
            LogoPanel.Dock = System.Windows.Forms.DockStyle.Top;
            LogoPanel.Location = new System.Drawing.Point(0, 0);
            LogoPanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            LogoPanel.Name = "LogoPanel";
            LogoPanel.Size = new System.Drawing.Size(251, 107);
            LogoPanel.TabIndex = 0;
            // 
            // LogoLabel
            // 
            LogoLabel.AutoSize = true;
            LogoLabel.Font = new System.Drawing.Font("Sitka Text", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            LogoLabel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            LogoLabel.Location = new System.Drawing.Point(48, 32);
            LogoLabel.Name = "LogoLabel";
            LogoLabel.Size = new System.Drawing.Size(145, 39);
            LogoLabel.TabIndex = 0;
            LogoLabel.Text = "Your Logo";
            // 
            // TitlePanel
            // 
            TitlePanel.Controls.Add(MinimizeButton);
            TitlePanel.Controls.Add(MaximizeButton);
            TitlePanel.Controls.Add(CloseFormButton);
            TitlePanel.Controls.Add(CloseButton);
            TitlePanel.Controls.Add(TitleLabel);
            TitlePanel.Dock = System.Windows.Forms.DockStyle.Top;
            TitlePanel.Location = new System.Drawing.Point(251, 0);
            TitlePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            TitlePanel.Name = "TitlePanel";
            TitlePanel.Size = new System.Drawing.Size(850, 107);
            TitlePanel.TabIndex = 1;
            TitlePanel.MouseDown += TitlePanel_MouseDown;
            // 
            // MinimizeButton
            // 
            MinimizeButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            MinimizeButton.FlatAppearance.BorderSize = 0;
            MinimizeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            MinimizeButton.Font = new System.Drawing.Font("Algerian", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            MinimizeButton.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            MinimizeButton.Location = new System.Drawing.Point(730, 4);
            MinimizeButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            MinimizeButton.Name = "MinimizeButton";
            MinimizeButton.Size = new System.Drawing.Size(34, 40);
            MinimizeButton.TabIndex = 4;
            MinimizeButton.Text = "_";
            MinimizeButton.UseVisualStyleBackColor = true;
            MinimizeButton.Click += MinimizeButton_Click;
            // 
            // MaximizeButton
            // 
            MaximizeButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            MaximizeButton.FlatAppearance.BorderSize = 0;
            MaximizeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            MaximizeButton.Font = new System.Drawing.Font("Algerian", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            MaximizeButton.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            MaximizeButton.Location = new System.Drawing.Point(771, 4);
            MaximizeButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            MaximizeButton.Name = "MaximizeButton";
            MaximizeButton.Size = new System.Drawing.Size(34, 40);
            MaximizeButton.TabIndex = 3;
            MaximizeButton.Text = "O";
            MaximizeButton.UseVisualStyleBackColor = true;
            MaximizeButton.Click += MaximizeButton_Click;
            // 
            // CloseFormButton
            // 
            CloseFormButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            CloseFormButton.FlatAppearance.BorderSize = 0;
            CloseFormButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            CloseFormButton.Font = new System.Drawing.Font("Algerian", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            CloseFormButton.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            CloseFormButton.Location = new System.Drawing.Point(812, 4);
            CloseFormButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            CloseFormButton.Name = "CloseFormButton";
            CloseFormButton.Size = new System.Drawing.Size(34, 40);
            CloseFormButton.TabIndex = 2;
            CloseFormButton.Text = "X";
            CloseFormButton.UseVisualStyleBackColor = true;
            CloseFormButton.Click += CloseFormButton_Click;
            // 
            // CloseButton
            // 
            CloseButton.Dock = System.Windows.Forms.DockStyle.Left;
            CloseButton.FlatAppearance.BorderSize = 0;
            CloseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            CloseButton.Image = Properties.Resources.cross_out;
            CloseButton.Location = new System.Drawing.Point(0, 0);
            CloseButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            CloseButton.Name = "CloseButton";
            CloseButton.Size = new System.Drawing.Size(86, 107);
            CloseButton.TabIndex = 1;
            CloseButton.UseVisualStyleBackColor = true;
            CloseButton.Click += CloseButton_Click;
            // 
            // TitleLabel
            // 
            TitleLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            TitleLabel.AutoSize = true;
            TitleLabel.Font = new System.Drawing.Font("Sitka Text", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            TitleLabel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            TitleLabel.Location = new System.Drawing.Point(360, 32);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new System.Drawing.Size(98, 39);
            TitleLabel.TabIndex = 0;
            TitleLabel.Text = "HOME";
            // 
            // DesktopPanel
            // 
            DesktopPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            DesktopPanel.Location = new System.Drawing.Point(251, 107);
            DesktopPanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            DesktopPanel.Name = "DesktopPanel";
            DesktopPanel.Size = new System.Drawing.Size(850, 670);
            DesktopPanel.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1101, 777);
            Controls.Add(DesktopPanel);
            Controls.Add(TitlePanel);
            Controls.Add(MenuPanel);
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            MenuPanel.ResumeLayout(false);
            LogoPanel.ResumeLayout(false);
            LogoPanel.PerformLayout();
            TitlePanel.ResumeLayout(false);
            TitlePanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel MenuPanel;
        private System.Windows.Forms.Panel LogoPanel;
        private System.Windows.Forms.Button MoviesButton;
        private System.Windows.Forms.Panel TitlePanel;
        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.Label LogoLabel;
        private System.Windows.Forms.Panel DesktopPanel;
        private System.Windows.Forms.Button CloseButton;
        private System.Windows.Forms.Button CloseFormButton;
        private System.Windows.Forms.Button MinimizeButton;
        private System.Windows.Forms.Button MaximizeButton;
    }
}

