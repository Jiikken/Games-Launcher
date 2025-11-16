using System.Drawing;

namespace Games_Launcher.Games
{
    partial class ScreenSnake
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
            this.scoreForPlayer = new System.Windows.Forms.Label();
            this.nickName = new System.Windows.Forms.Label();
            this.labelScore = new System.Windows.Forms.Label();
            this.labelBestScore = new System.Windows.Forms.Label();
            this.bestScoreForPlayer = new System.Windows.Forms.Label();
            this.background = new System.Windows.Forms.Panel();
            this.exit = new System.Windows.Forms.PictureBox();
            this.arrowDown = new System.Windows.Forms.PictureBox();
            this.arrowRight = new System.Windows.Forms.PictureBox();
            this.arrowUp = new System.Windows.Forms.PictureBox();
            this.arrowLeft = new System.Windows.Forms.PictureBox();
            this.HideWindow = new Games_Launcher.Controls.Button();
            this.CloseWindow = new Games_Launcher.Controls.Button();
            ((System.ComponentModel.ISupportInitialize)(this.exit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.arrowDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.arrowRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.arrowUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.arrowLeft)).BeginInit();
            this.SuspendLayout();
            // 
            // scoreForPlayer
            // 
            this.scoreForPlayer.BackColor = System.Drawing.SystemColors.Control;
            this.scoreForPlayer.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.scoreForPlayer.Location = new System.Drawing.Point(588, 31);
            this.scoreForPlayer.Name = "scoreForPlayer";
            this.scoreForPlayer.Size = new System.Drawing.Size(240, 36);
            this.scoreForPlayer.TabIndex = 33;
            this.scoreForPlayer.Text = "0";
            this.scoreForPlayer.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.scoreForPlayer.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // nickName
            // 
            this.nickName.BackColor = System.Drawing.SystemColors.Control;
            this.nickName.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.nickName.Location = new System.Drawing.Point(504, 103);
            this.nickName.Name = "nickName";
            this.nickName.Size = new System.Drawing.Size(391, 149);
            this.nickName.TabIndex = 35;
            this.nickName.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.nickName.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // labelScore
            // 
            this.labelScore.AutoSize = true;
            this.labelScore.BackColor = System.Drawing.SystemColors.Control;
            this.labelScore.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelScore.Location = new System.Drawing.Point(504, 31);
            this.labelScore.Name = "labelScore";
            this.labelScore.Size = new System.Drawing.Size(88, 36);
            this.labelScore.TabIndex = 32;
            this.labelScore.Text = "Счёт:";
            this.labelScore.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelScore.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // labelBestScore
            // 
            this.labelBestScore.AutoSize = true;
            this.labelBestScore.BackColor = System.Drawing.SystemColors.Control;
            this.labelBestScore.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelBestScore.Location = new System.Drawing.Point(504, 67);
            this.labelBestScore.Name = "labelBestScore";
            this.labelBestScore.Size = new System.Drawing.Size(203, 36);
            this.labelBestScore.TabIndex = 36;
            this.labelBestScore.Text = "Лучший счёт:";
            this.labelBestScore.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelBestScore.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // bestScoreForPlayer
            // 
            this.bestScoreForPlayer.BackColor = System.Drawing.SystemColors.Control;
            this.bestScoreForPlayer.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.bestScoreForPlayer.Location = new System.Drawing.Point(702, 67);
            this.bestScoreForPlayer.Name = "bestScoreForPlayer";
            this.bestScoreForPlayer.Size = new System.Drawing.Size(199, 36);
            this.bestScoreForPlayer.TabIndex = 37;
            this.bestScoreForPlayer.Text = "0";
            this.bestScoreForPlayer.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.bestScoreForPlayer.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // background
            // 
            this.background.Location = new System.Drawing.Point(481, 0);
            this.background.Name = "background";
            this.background.Size = new System.Drawing.Size(178, 480);
            this.background.TabIndex = 45;
            this.background.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.background.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // exit
            // 
            this.exit.BackColor = System.Drawing.SystemColors.Control;
            this.exit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.exit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exit.Image = global::Games_Launcher.Properties.Resources.exit;
            this.exit.Location = new System.Drawing.Point(861, 433);
            this.exit.Name = "exit";
            this.exit.Size = new System.Drawing.Size(34, 36);
            this.exit.TabIndex = 44;
            this.exit.TabStop = false;
            this.exit.Click += new System.EventHandler(this.ExitToLauncher);
            this.exit.MouseEnter += new System.EventHandler(this.Exit_MouseEnter);
            this.exit.MouseLeave += new System.EventHandler(this.Exit_MouseLeave);
            // 
            // arrowDown
            // 
            this.arrowDown.BackColor = System.Drawing.SystemColors.Control;
            this.arrowDown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.arrowDown.Cursor = System.Windows.Forms.Cursors.Hand;
            this.arrowDown.Image = global::Games_Launcher.Properties.Resources.arrow_down;
            this.arrowDown.Location = new System.Drawing.Point(567, 419);
            this.arrowDown.Name = "arrowDown";
            this.arrowDown.Size = new System.Drawing.Size(57, 50);
            this.arrowDown.TabIndex = 31;
            this.arrowDown.TabStop = false;
            this.arrowDown.Click += new System.EventHandler(this.ArrowDown_Click);
            this.arrowDown.MouseEnter += new System.EventHandler(this.ArrowDown_MouseEnter);
            this.arrowDown.MouseLeave += new System.EventHandler(this.ArrowDown_MouseLeave);
            // 
            // arrowRight
            // 
            this.arrowRight.BackColor = System.Drawing.SystemColors.Control;
            this.arrowRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.arrowRight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.arrowRight.Image = global::Games_Launcher.Properties.Resources.arrow_right;
            this.arrowRight.Location = new System.Drawing.Point(630, 419);
            this.arrowRight.Name = "arrowRight";
            this.arrowRight.Size = new System.Drawing.Size(57, 50);
            this.arrowRight.TabIndex = 30;
            this.arrowRight.TabStop = false;
            this.arrowRight.Click += new System.EventHandler(this.ArrowRight_Click);
            this.arrowRight.MouseEnter += new System.EventHandler(this.ArrowRight_MouseEnter);
            this.arrowRight.MouseLeave += new System.EventHandler(this.ArrowRight_MouseLeave);
            // 
            // arrowUp
            // 
            this.arrowUp.BackColor = System.Drawing.SystemColors.Control;
            this.arrowUp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.arrowUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.arrowUp.Image = global::Games_Launcher.Properties.Resources.arrow_up;
            this.arrowUp.Location = new System.Drawing.Point(567, 363);
            this.arrowUp.Name = "arrowUp";
            this.arrowUp.Size = new System.Drawing.Size(57, 50);
            this.arrowUp.TabIndex = 29;
            this.arrowUp.TabStop = false;
            this.arrowUp.Click += new System.EventHandler(this.ArrowUp_Click);
            this.arrowUp.MouseEnter += new System.EventHandler(this.ArrowUp_MouseEnter);
            this.arrowUp.MouseLeave += new System.EventHandler(this.ArrowUp_MouseLeave);
            // 
            // arrowLeft
            // 
            this.arrowLeft.BackColor = System.Drawing.SystemColors.Control;
            this.arrowLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.arrowLeft.Cursor = System.Windows.Forms.Cursors.Hand;
            this.arrowLeft.Image = global::Games_Launcher.Properties.Resources.arrow_left;
            this.arrowLeft.Location = new System.Drawing.Point(504, 419);
            this.arrowLeft.Name = "arrowLeft";
            this.arrowLeft.Size = new System.Drawing.Size(57, 50);
            this.arrowLeft.TabIndex = 28;
            this.arrowLeft.TabStop = false;
            this.arrowLeft.Click += new System.EventHandler(this.ArrowLeft_Click);
            this.arrowLeft.MouseEnter += new System.EventHandler(this.ArrowLeft_MouseEnter);
            this.arrowLeft.MouseLeave += new System.EventHandler(this.ArrowLeft_MouseLeave);
            // 
            // HideWindow
            // 
            this.HideWindow.BackColor = System.Drawing.Color.Silver;
            this.HideWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HideWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.HideWindow.ForeColor = System.Drawing.Color.Black;
            this.HideWindow.Location = new System.Drawing.Point(843, 9);
            this.HideWindow.Name = "HideWindow";
            this.HideWindow.Rounding = 30;
            this.HideWindow.RoundingEnable = true;
            this.HideWindow.Size = new System.Drawing.Size(24, 26);
            this.HideWindow.TabIndex = 47;
            this.HideWindow.Text = "-";
            this.HideWindow.Click += new System.EventHandler(this.HideWindow_Click);
            // 
            // CloseWindow
            // 
            this.CloseWindow.BackColor = System.Drawing.Color.Silver;
            this.CloseWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.CloseWindow.ForeColor = System.Drawing.Color.Black;
            this.CloseWindow.Location = new System.Drawing.Point(873, 9);
            this.CloseWindow.Name = "CloseWindow";
            this.CloseWindow.Rounding = 30;
            this.CloseWindow.RoundingEnable = true;
            this.CloseWindow.Size = new System.Drawing.Size(24, 26);
            this.CloseWindow.TabIndex = 46;
            this.CloseWindow.Text = "X";
            this.CloseWindow.Click += new System.EventHandler(this.CloseWindow_Click);
            // 
            // ScreenSnake
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(910, 481);
            this.Controls.Add(this.HideWindow);
            this.Controls.Add(this.CloseWindow);
            this.Controls.Add(this.exit);
            this.Controls.Add(this.bestScoreForPlayer);
            this.Controls.Add(this.labelBestScore);
            this.Controls.Add(this.nickName);
            this.Controls.Add(this.scoreForPlayer);
            this.Controls.Add(this.labelScore);
            this.Controls.Add(this.arrowDown);
            this.Controls.Add(this.arrowRight);
            this.Controls.Add(this.arrowUp);
            this.Controls.Add(this.arrowLeft);
            this.Controls.Add(this.background);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "ScreenSnake";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Snake";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            ((System.ComponentModel.ISupportInitialize)(this.exit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.arrowDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.arrowRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.arrowUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.arrowLeft)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox arrowLeft;
        private System.Windows.Forms.PictureBox arrowUp;
        private System.Windows.Forms.PictureBox arrowRight;
        private System.Windows.Forms.PictureBox arrowDown;
        private System.Windows.Forms.Label scoreForPlayer;
        private System.Windows.Forms.Label nickName;
        private System.Windows.Forms.Label labelScore;
        private System.Windows.Forms.Label labelBestScore;
        private System.Windows.Forms.Label bestScoreForPlayer;
        private System.Windows.Forms.PictureBox exit;
        private System.Windows.Forms.Panel background;
        private Controls.Button HideWindow;
        private Controls.Button CloseWindow;
    }
}