namespace Games_Launcher
{
    partial class AllPlayersList
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.whiteBackground = new System.Windows.Forms.Panel();
            this.HideWindow = new Games_Launcher.Controls.Button();
            this.CloseWindow = new Games_Launcher.Controls.Button();
            this.labelAllAuthorizePlayers = new System.Windows.Forms.Label();
            this.allAuthorizePlayers = new System.Windows.Forms.DataGridView();
            this.exitToLaucherWindow = new System.Windows.Forms.PictureBox();
            this.whiteBackground.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.allAuthorizePlayers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.exitToLaucherWindow)).BeginInit();
            this.SuspendLayout();
            // 
            // whiteBackground
            // 
            this.whiteBackground.BackColor = System.Drawing.SystemColors.Control;
            this.whiteBackground.Controls.Add(this.HideWindow);
            this.whiteBackground.Controls.Add(this.CloseWindow);
            this.whiteBackground.Controls.Add(this.labelAllAuthorizePlayers);
            this.whiteBackground.Controls.Add(this.allAuthorizePlayers);
            this.whiteBackground.Controls.Add(this.exitToLaucherWindow);
            this.whiteBackground.Location = new System.Drawing.Point(4, 4);
            this.whiteBackground.Name = "whiteBackground";
            this.whiteBackground.Size = new System.Drawing.Size(454, 443);
            this.whiteBackground.TabIndex = 31;
            this.whiteBackground.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.whiteBackground.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // HideWindow
            // 
            this.HideWindow.BackColor = System.Drawing.Color.Silver;
            this.HideWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HideWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.HideWindow.ForeColor = System.Drawing.Color.Black;
            this.HideWindow.Location = new System.Drawing.Point(390, 8);
            this.HideWindow.Name = "HideWindow";
            this.HideWindow.Rounding = 30;
            this.HideWindow.RoundingEnable = true;
            this.HideWindow.Size = new System.Drawing.Size(24, 26);
            this.HideWindow.TabIndex = 51;
            this.HideWindow.Text = "-";
            this.HideWindow.Click += new System.EventHandler(this.HideWindow_Click);
            // 
            // CloseWindow
            // 
            this.CloseWindow.BackColor = System.Drawing.Color.Silver;
            this.CloseWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.CloseWindow.ForeColor = System.Drawing.Color.Black;
            this.CloseWindow.Location = new System.Drawing.Point(420, 8);
            this.CloseWindow.Name = "CloseWindow";
            this.CloseWindow.Rounding = 30;
            this.CloseWindow.RoundingEnable = true;
            this.CloseWindow.Size = new System.Drawing.Size(24, 26);
            this.CloseWindow.TabIndex = 50;
            this.CloseWindow.Text = "X";
            this.CloseWindow.Click += new System.EventHandler(this.CloseWindow_Click);
            // 
            // labelAllAuthorizePlayers
            // 
            this.labelAllAuthorizePlayers.AutoSize = true;
            this.labelAllAuthorizePlayers.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelAllAuthorizePlayers.Location = new System.Drawing.Point(50, 35);
            this.labelAllAuthorizePlayers.Name = "labelAllAuthorizePlayers";
            this.labelAllAuthorizePlayers.Size = new System.Drawing.Size(359, 36);
            this.labelAllAuthorizePlayers.TabIndex = 31;
            this.labelAllAuthorizePlayers.Text = "Авторизованные игроки";
            this.labelAllAuthorizePlayers.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelAllAuthorizePlayers.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // allAuthorizePlayers
            // 
            this.allAuthorizePlayers.AllowUserToAddRows = false;
            this.allAuthorizePlayers.AllowUserToDeleteRows = false;
            this.allAuthorizePlayers.BackgroundColor = System.Drawing.SystemColors.Control;
            this.allAuthorizePlayers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.allAuthorizePlayers.Location = new System.Drawing.Point(67, 80);
            this.allAuthorizePlayers.Name = "allAuthorizePlayers";
            this.allAuthorizePlayers.ReadOnly = true;
            this.allAuthorizePlayers.Size = new System.Drawing.Size(312, 323);
            this.allAuthorizePlayers.TabIndex = 30;
            // 
            // exitToLaucherWindow
            // 
            this.exitToLaucherWindow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.exitToLaucherWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exitToLaucherWindow.Image = global::Games_Launcher.Properties.Resources.back;
            this.exitToLaucherWindow.Location = new System.Drawing.Point(9, 9);
            this.exitToLaucherWindow.Name = "exitToLaucherWindow";
            this.exitToLaucherWindow.Size = new System.Drawing.Size(35, 34);
            this.exitToLaucherWindow.TabIndex = 23;
            this.exitToLaucherWindow.TabStop = false;
            this.exitToLaucherWindow.Click += new System.EventHandler(this.ExitToLaucherWindow_Click);
            this.exitToLaucherWindow.MouseEnter += new System.EventHandler(this.ExitToLaucherWindow_MouseEnter);
            this.exitToLaucherWindow.MouseLeave += new System.EventHandler(this.ExitToLaucherWindow_MouseLeave);
            // 
            // AllPlayersList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(463, 450);
            this.Controls.Add(this.whiteBackground);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "AllPlayersList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AllPlayersList";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            this.whiteBackground.ResumeLayout(false);
            this.whiteBackground.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.allAuthorizePlayers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.exitToLaucherWindow)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel whiteBackground;
        private System.Windows.Forms.DataGridView allAuthorizePlayers;
        private System.Windows.Forms.PictureBox exitToLaucherWindow;
        private System.Windows.Forms.Label labelAllAuthorizePlayers;
        private Controls.Button HideWindow;
        private Controls.Button CloseWindow;
    }
}