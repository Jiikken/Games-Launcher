namespace Games_Launcher.Games
{
    partial class ScreenSapper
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
            this.bestScoreForPlayer = new System.Windows.Forms.Label();
            this.labelBestScore = new System.Windows.Forms.Label();
            this.nickName = new System.Windows.Forms.Label();
            this.labelScore = new System.Windows.Forms.Label();
            this.scoreForPlayer = new System.Windows.Forms.Label();
            this.exit = new System.Windows.Forms.PictureBox();
            this.HideWindow = new Games_Launcher.Controls.Button();
            this.CloseWindow = new Games_Launcher.Controls.Button();
            ((System.ComponentModel.ISupportInitialize)(this.exit)).BeginInit();
            this.SuspendLayout();
            // 
            // bestScoreForPlayer
            // 
            this.bestScoreForPlayer.BackColor = System.Drawing.SystemColors.Control;
            this.bestScoreForPlayer.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.bestScoreForPlayer.Location = new System.Drawing.Point(693, 45);
            this.bestScoreForPlayer.Name = "bestScoreForPlayer";
            this.bestScoreForPlayer.Size = new System.Drawing.Size(199, 36);
            this.bestScoreForPlayer.TabIndex = 42;
            this.bestScoreForPlayer.Text = "0";
            this.bestScoreForPlayer.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.bestScoreForPlayer.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // labelBestScore
            // 
            this.labelBestScore.AutoSize = true;
            this.labelBestScore.BackColor = System.Drawing.SystemColors.Control;
            this.labelBestScore.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelBestScore.Location = new System.Drawing.Point(495, 45);
            this.labelBestScore.Name = "labelBestScore";
            this.labelBestScore.Size = new System.Drawing.Size(203, 36);
            this.labelBestScore.TabIndex = 41;
            this.labelBestScore.Text = "Лучший счёт:";
            this.labelBestScore.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelBestScore.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // nickName
            // 
            this.nickName.BackColor = System.Drawing.SystemColors.Control;
            this.nickName.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.nickName.Location = new System.Drawing.Point(495, 81);
            this.nickName.Name = "nickName";
            this.nickName.Size = new System.Drawing.Size(391, 256);
            this.nickName.TabIndex = 40;
            this.nickName.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.nickName.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // labelScore
            // 
            this.labelScore.AutoSize = true;
            this.labelScore.BackColor = System.Drawing.SystemColors.Control;
            this.labelScore.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelScore.Location = new System.Drawing.Point(495, 9);
            this.labelScore.Name = "labelScore";
            this.labelScore.Size = new System.Drawing.Size(88, 36);
            this.labelScore.TabIndex = 38;
            this.labelScore.Text = "Счёт:";
            this.labelScore.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelScore.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // scoreForPlayer
            // 
            this.scoreForPlayer.BackColor = System.Drawing.SystemColors.Control;
            this.scoreForPlayer.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.scoreForPlayer.Location = new System.Drawing.Point(579, 9);
            this.scoreForPlayer.Name = "scoreForPlayer";
            this.scoreForPlayer.Size = new System.Drawing.Size(240, 36);
            this.scoreForPlayer.TabIndex = 39;
            this.scoreForPlayer.Text = "0";
            this.scoreForPlayer.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.scoreForPlayer.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // exit
            // 
            this.exit.BackColor = System.Drawing.SystemColors.Control;
            this.exit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.exit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exit.Image = global::Games_Launcher.Properties.Resources.exit;
            this.exit.Location = new System.Drawing.Point(864, 433);
            this.exit.Name = "exit";
            this.exit.Size = new System.Drawing.Size(34, 36);
            this.exit.TabIndex = 43;
            this.exit.TabStop = false;
            this.exit.Click += new System.EventHandler(this.ExitToLauncher);
            this.exit.MouseEnter += new System.EventHandler(this.Exit_MouseEnter);
            this.exit.MouseLeave += new System.EventHandler(this.Exit_MouseLeave);
            // 
            // HideWindow
            // 
            this.HideWindow.BackColor = System.Drawing.Color.Silver;
            this.HideWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HideWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.HideWindow.ForeColor = System.Drawing.Color.Black;
            this.HideWindow.Location = new System.Drawing.Point(843, 11);
            this.HideWindow.Name = "HideWindow";
            this.HideWindow.Rounding = 30;
            this.HideWindow.RoundingEnable = true;
            this.HideWindow.Size = new System.Drawing.Size(24, 26);
            this.HideWindow.TabIndex = 49;
            this.HideWindow.Text = "-";
            this.HideWindow.Click += new System.EventHandler(this.HideWindow_Click);
            // 
            // CloseWindow
            // 
            this.CloseWindow.BackColor = System.Drawing.Color.Silver;
            this.CloseWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.CloseWindow.ForeColor = System.Drawing.Color.Black;
            this.CloseWindow.Location = new System.Drawing.Point(873, 11);
            this.CloseWindow.Name = "CloseWindow";
            this.CloseWindow.Rounding = 30;
            this.CloseWindow.RoundingEnable = true;
            this.CloseWindow.Size = new System.Drawing.Size(24, 26);
            this.CloseWindow.TabIndex = 48;
            this.CloseWindow.Text = "X";
            this.CloseWindow.Click += new System.EventHandler(this.CloseWindow_Click);
            // 
            // ScreenSapper
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(910, 481);
            this.Controls.Add(this.HideWindow);
            this.Controls.Add(this.CloseWindow);
            this.Controls.Add(this.exit);
            this.Controls.Add(this.bestScoreForPlayer);
            this.Controls.Add(this.labelBestScore);
            this.Controls.Add(this.nickName);
            this.Controls.Add(this.scoreForPlayer);
            this.Controls.Add(this.labelScore);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "ScreenSapper";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Сапёр";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            ((System.ComponentModel.ISupportInitialize)(this.exit)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label bestScoreForPlayer;
        private System.Windows.Forms.Label labelBestScore;
        private System.Windows.Forms.Label nickName;
        private System.Windows.Forms.Label labelScore;
        private System.Windows.Forms.Label scoreForPlayer;
        private System.Windows.Forms.PictureBox exit;
        private Controls.Button HideWindow;
        private Controls.Button CloseWindow;
    }
}