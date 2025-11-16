namespace Games_Launcher
{
    partial class GamesLauncher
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GamesLauncher));
            this.userLogin = new System.Windows.Forms.TextBox();
            this.whiteBackground = new System.Windows.Forms.Panel();
            this.HideWindow = new Games_Launcher.Controls.Button();
            this.CloseWindow = new Games_Launcher.Controls.Button();
            this.playersList = new Games_Launcher.Controls.Button();
            this.topPlayersList = new Games_Launcher.Controls.Button();
            this.playSapper = new System.Windows.Forms.PictureBox();
            this.playSnake = new System.Windows.Forms.PictureBox();
            this.gamesBackground = new System.Windows.Forms.Panel();
            this.exit = new System.Windows.Forms.PictureBox();
            this.editLogin = new System.Windows.Forms.PictureBox();
            this.whiteBackground.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.playSapper)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.playSnake)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.exit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.editLogin)).BeginInit();
            this.SuspendLayout();
            // 
            // userLogin
            // 
            this.userLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.userLogin.Font = new System.Drawing.Font("Rubik", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.userLogin.Location = new System.Drawing.Point(12, 15);
            this.userLogin.Name = "userLogin";
            this.userLogin.ReadOnly = true;
            this.userLogin.Size = new System.Drawing.Size(351, 36);
            this.userLogin.TabIndex = 26;
            this.userLogin.Text = "unknown";
            // 
            // whiteBackground
            // 
            this.whiteBackground.BackColor = System.Drawing.SystemColors.Control;
            this.whiteBackground.Controls.Add(this.HideWindow);
            this.whiteBackground.Controls.Add(this.CloseWindow);
            this.whiteBackground.Controls.Add(this.playersList);
            this.whiteBackground.Controls.Add(this.topPlayersList);
            this.whiteBackground.Controls.Add(this.playSapper);
            this.whiteBackground.Controls.Add(this.playSnake);
            this.whiteBackground.Controls.Add(this.gamesBackground);
            this.whiteBackground.Location = new System.Drawing.Point(3, 3);
            this.whiteBackground.Name = "whiteBackground";
            this.whiteBackground.Size = new System.Drawing.Size(680, 443);
            this.whiteBackground.TabIndex = 29;
            this.whiteBackground.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.whiteBackground.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // HideWindow
            // 
            this.HideWindow.BackColor = System.Drawing.Color.Silver;
            this.HideWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HideWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.HideWindow.ForeColor = System.Drawing.Color.Black;
            this.HideWindow.Location = new System.Drawing.Point(615, 12);
            this.HideWindow.Name = "HideWindow";
            this.HideWindow.Rounding = 30;
            this.HideWindow.RoundingEnable = true;
            this.HideWindow.Size = new System.Drawing.Size(24, 26);
            this.HideWindow.TabIndex = 33;
            this.HideWindow.Text = "-";
            this.HideWindow.Click += new System.EventHandler(this.HideWindow_Click);
            // 
            // CloseWindow
            // 
            this.CloseWindow.BackColor = System.Drawing.Color.Silver;
            this.CloseWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.CloseWindow.ForeColor = System.Drawing.Color.Black;
            this.CloseWindow.Location = new System.Drawing.Point(645, 12);
            this.CloseWindow.Name = "CloseWindow";
            this.CloseWindow.Rounding = 30;
            this.CloseWindow.RoundingEnable = true;
            this.CloseWindow.Size = new System.Drawing.Size(24, 26);
            this.CloseWindow.TabIndex = 32;
            this.CloseWindow.Text = "X";
            this.CloseWindow.Click += new System.EventHandler(this.CloseWindow_Click);
            // 
            // playersList
            // 
            this.playersList.BackColor = System.Drawing.Color.Tomato;
            this.playersList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.playersList.Font = new System.Drawing.Font("Rubik", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.playersList.ForeColor = System.Drawing.Color.White;
            this.playersList.Location = new System.Drawing.Point(49, 373);
            this.playersList.Name = "playersList";
            this.playersList.Rounding = 50;
            this.playersList.RoundingEnable = true;
            this.playersList.Size = new System.Drawing.Size(263, 43);
            this.playersList.TabIndex = 0;
            this.playersList.Text = "Список игроков";
            this.playersList.Click += new System.EventHandler(this.PlayersList_Click);
            // 
            // topPlayersList
            // 
            this.topPlayersList.BackColor = System.Drawing.Color.Tomato;
            this.topPlayersList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.topPlayersList.Font = new System.Drawing.Font("Rubik", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.topPlayersList.ForeColor = System.Drawing.Color.White;
            this.topPlayersList.Location = new System.Drawing.Point(366, 373);
            this.topPlayersList.Name = "topPlayersList";
            this.topPlayersList.Rounding = 50;
            this.topPlayersList.RoundingEnable = true;
            this.topPlayersList.Size = new System.Drawing.Size(264, 43);
            this.topPlayersList.TabIndex = 31;
            this.topPlayersList.Text = "Рекорды";
            this.topPlayersList.Click += new System.EventHandler(this.TopPlayersList_Click);
            // 
            // playSapper
            // 
            this.playSapper.Cursor = System.Windows.Forms.Cursors.Hand;
            this.playSapper.Image = ((System.Drawing.Image)(resources.GetObject("playSapper.Image")));
            this.playSapper.Location = new System.Drawing.Point(366, 77);
            this.playSapper.Name = "playSapper";
            this.playSapper.Size = new System.Drawing.Size(264, 265);
            this.playSapper.TabIndex = 27;
            this.playSapper.TabStop = false;
            this.playSapper.Click += new System.EventHandler(this.PlaySapper_Click);
            this.playSapper.MouseEnter += new System.EventHandler(this.PlaySapper_MouseEnter);
            this.playSapper.MouseLeave += new System.EventHandler(this.PlaySapper_MouseLeave);
            // 
            // playSnake
            // 
            this.playSnake.Cursor = System.Windows.Forms.Cursors.Hand;
            this.playSnake.Image = ((System.Drawing.Image)(resources.GetObject("playSnake.Image")));
            this.playSnake.Location = new System.Drawing.Point(49, 77);
            this.playSnake.Name = "playSnake";
            this.playSnake.Size = new System.Drawing.Size(263, 265);
            this.playSnake.TabIndex = 26;
            this.playSnake.TabStop = false;
            this.playSnake.Click += new System.EventHandler(this.PlaySnake_Click);
            this.playSnake.MouseEnter += new System.EventHandler(this.PlaySnake_MouseEnter);
            this.playSnake.MouseLeave += new System.EventHandler(this.PlaySnake_MouseLeave);
            // 
            // gamesBackground
            // 
            this.gamesBackground.BackColor = System.Drawing.Color.Gainsboro;
            this.gamesBackground.Location = new System.Drawing.Point(20, 60);
            this.gamesBackground.Name = "gamesBackground";
            this.gamesBackground.Size = new System.Drawing.Size(639, 302);
            this.gamesBackground.TabIndex = 28;
            this.gamesBackground.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.gamesBackground.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // exit
            // 
            this.exit.BackColor = System.Drawing.SystemColors.Control;
            this.exit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.exit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exit.Image = global::Games_Launcher.Properties.Resources.exit;
            this.exit.Location = new System.Drawing.Point(409, 15);
            this.exit.Name = "exit";
            this.exit.Size = new System.Drawing.Size(34, 36);
            this.exit.TabIndex = 28;
            this.exit.TabStop = false;
            this.exit.Click += new System.EventHandler(this.Exit_Click);
            this.exit.MouseEnter += new System.EventHandler(this.Exit_MouseEnter);
            this.exit.MouseLeave += new System.EventHandler(this.Exit_MouseLeave);
            // 
            // editLogin
            // 
            this.editLogin.BackColor = System.Drawing.SystemColors.Control;
            this.editLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.editLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.editLogin.Image = global::Games_Launcher.Properties.Resources.edit_login;
            this.editLogin.Location = new System.Drawing.Point(369, 15);
            this.editLogin.Name = "editLogin";
            this.editLogin.Size = new System.Drawing.Size(34, 36);
            this.editLogin.TabIndex = 27;
            this.editLogin.TabStop = false;
            this.editLogin.Click += new System.EventHandler(this.EditLogin_Click);
            this.editLogin.MouseEnter += new System.EventHandler(this.EditLogin_MouseEnter);
            this.editLogin.MouseLeave += new System.EventHandler(this.EditLogin_MouseLeave);
            // 
            // GamesLauncher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(687, 450);
            this.Controls.Add(this.exit);
            this.Controls.Add(this.editLogin);
            this.Controls.Add(this.userLogin);
            this.Controls.Add(this.whiteBackground);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GamesLauncher";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GamesLauncher";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            this.whiteBackground.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.playSapper)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.playSnake)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.exit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.editLogin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox userLogin;
        private System.Windows.Forms.PictureBox editLogin;
        private System.Windows.Forms.PictureBox exit;
        private System.Windows.Forms.Panel whiteBackground;
        private System.Windows.Forms.PictureBox playSnake;
        private System.Windows.Forms.PictureBox playSapper;
        private System.Windows.Forms.Panel gamesBackground;
        private Controls.Button topPlayersList;
        private Controls.Button playersList;
        private Controls.Button CloseWindow;
        private Controls.Button HideWindow;
    }
}