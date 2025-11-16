namespace Games_Launcher.images
{
    partial class PlayersTop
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
            this.myPlaceInTopSapper = new System.Windows.Forms.Label();
            this.myPlaceInTopSnake = new System.Windows.Forms.Label();
            this.exitToLaucherWindow = new System.Windows.Forms.PictureBox();
            this.labelPlayersTopSapper = new System.Windows.Forms.Label();
            this.playersListSapperTop = new System.Windows.Forms.DataGridView();
            this.playersListSnakeTop = new System.Windows.Forms.DataGridView();
            this.labelPlayersTopSnake = new System.Windows.Forms.Label();
            this.mySqlDataAdapter1 = new MySql.Data.MySqlClient.MySqlDataAdapter();
            this.whiteBackground.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.exitToLaucherWindow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.playersListSapperTop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.playersListSnakeTop)).BeginInit();
            this.SuspendLayout();
            // 
            // whiteBackground
            // 
            this.whiteBackground.BackColor = System.Drawing.SystemColors.Control;
            this.whiteBackground.Controls.Add(this.HideWindow);
            this.whiteBackground.Controls.Add(this.CloseWindow);
            this.whiteBackground.Controls.Add(this.myPlaceInTopSapper);
            this.whiteBackground.Controls.Add(this.myPlaceInTopSnake);
            this.whiteBackground.Controls.Add(this.exitToLaucherWindow);
            this.whiteBackground.Controls.Add(this.labelPlayersTopSapper);
            this.whiteBackground.Controls.Add(this.playersListSapperTop);
            this.whiteBackground.Controls.Add(this.playersListSnakeTop);
            this.whiteBackground.Controls.Add(this.labelPlayersTopSnake);
            this.whiteBackground.Location = new System.Drawing.Point(3, 4);
            this.whiteBackground.Name = "whiteBackground";
            this.whiteBackground.Size = new System.Drawing.Size(680, 443);
            this.whiteBackground.TabIndex = 30;
            this.whiteBackground.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.whiteBackground.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // HideWindow
            // 
            this.HideWindow.BackColor = System.Drawing.Color.Silver;
            this.HideWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HideWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.HideWindow.ForeColor = System.Drawing.Color.Black;
            this.HideWindow.Location = new System.Drawing.Point(615, 8);
            this.HideWindow.Name = "HideWindow";
            this.HideWindow.Rounding = 30;
            this.HideWindow.RoundingEnable = true;
            this.HideWindow.Size = new System.Drawing.Size(24, 26);
            this.HideWindow.TabIndex = 53;
            this.HideWindow.Text = "-";
            this.HideWindow.Click += new System.EventHandler(this.HideWindow_Click);
            // 
            // CloseWindow
            // 
            this.CloseWindow.BackColor = System.Drawing.Color.Silver;
            this.CloseWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.CloseWindow.ForeColor = System.Drawing.Color.Black;
            this.CloseWindow.Location = new System.Drawing.Point(645, 8);
            this.CloseWindow.Name = "CloseWindow";
            this.CloseWindow.Rounding = 30;
            this.CloseWindow.RoundingEnable = true;
            this.CloseWindow.Size = new System.Drawing.Size(24, 26);
            this.CloseWindow.TabIndex = 52;
            this.CloseWindow.Text = "X";
            this.CloseWindow.Click += new System.EventHandler(this.CloseWindow_Click);
            // 
            // myPlaceInTopSapper
            // 
            this.myPlaceInTopSapper.AutoSize = true;
            this.myPlaceInTopSapper.Font = new System.Drawing.Font("Rubik", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.myPlaceInTopSapper.Location = new System.Drawing.Point(351, 402);
            this.myPlaceInTopSapper.Name = "myPlaceInTopSapper";
            this.myPlaceInTopSapper.Size = new System.Drawing.Size(153, 30);
            this.myPlaceInTopSapper.TabIndex = 26;
            this.myPlaceInTopSapper.Text = "Вы на месте";
            this.myPlaceInTopSapper.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.myPlaceInTopSapper.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // myPlaceInTopSnake
            // 
            this.myPlaceInTopSnake.AutoSize = true;
            this.myPlaceInTopSnake.Font = new System.Drawing.Font("Rubik", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.myPlaceInTopSnake.Location = new System.Drawing.Point(4, 402);
            this.myPlaceInTopSnake.Name = "myPlaceInTopSnake";
            this.myPlaceInTopSnake.Size = new System.Drawing.Size(153, 30);
            this.myPlaceInTopSnake.TabIndex = 24;
            this.myPlaceInTopSnake.Text = "Вы на месте";
            this.myPlaceInTopSnake.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.myPlaceInTopSnake.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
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
            // labelPlayersTopSapper
            // 
            this.labelPlayersTopSapper.AutoSize = true;
            this.labelPlayersTopSapper.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPlayersTopSapper.Location = new System.Drawing.Point(438, 34);
            this.labelPlayersTopSapper.Name = "labelPlayersTopSapper";
            this.labelPlayersTopSapper.Size = new System.Drawing.Size(171, 36);
            this.labelPlayersTopSapper.TabIndex = 4;
            this.labelPlayersTopSapper.Text = "Топ сапёра";
            this.labelPlayersTopSapper.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelPlayersTopSapper.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // playersListSapperTop
            // 
            this.playersListSapperTop.AllowUserToAddRows = false;
            this.playersListSapperTop.AllowUserToDeleteRows = false;
            this.playersListSapperTop.BackgroundColor = System.Drawing.SystemColors.Control;
            this.playersListSapperTop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.playersListSapperTop.Location = new System.Drawing.Point(356, 91);
            this.playersListSapperTop.Name = "playersListSapperTop";
            this.playersListSapperTop.ReadOnly = true;
            this.playersListSapperTop.Size = new System.Drawing.Size(316, 303);
            this.playersListSapperTop.TabIndex = 3;
            // 
            // playersListSnakeTop
            // 
            this.playersListSnakeTop.AllowUserToAddRows = false;
            this.playersListSnakeTop.AllowUserToDeleteRows = false;
            this.playersListSnakeTop.BackgroundColor = System.Drawing.SystemColors.Control;
            this.playersListSnakeTop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.playersListSnakeTop.Location = new System.Drawing.Point(9, 91);
            this.playersListSnakeTop.Name = "playersListSnakeTop";
            this.playersListSnakeTop.ReadOnly = true;
            this.playersListSnakeTop.Size = new System.Drawing.Size(317, 303);
            this.playersListSnakeTop.TabIndex = 2;
            // 
            // labelPlayersTopSnake
            // 
            this.labelPlayersTopSnake.AutoSize = true;
            this.labelPlayersTopSnake.Font = new System.Drawing.Font("Rubik", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPlayersTopSnake.Location = new System.Drawing.Point(80, 34);
            this.labelPlayersTopSnake.Name = "labelPlayersTopSnake";
            this.labelPlayersTopSnake.Size = new System.Drawing.Size(176, 36);
            this.labelPlayersTopSnake.TabIndex = 0;
            this.labelPlayersTopSnake.Text = "Топ змейки";
            this.labelPlayersTopSnake.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelPlayersTopSnake.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // mySqlDataAdapter1
            // 
            this.mySqlDataAdapter1.DeleteCommand = null;
            this.mySqlDataAdapter1.InsertCommand = null;
            this.mySqlDataAdapter1.SelectCommand = null;
            this.mySqlDataAdapter1.UpdateCommand = null;
            // 
            // PlayersTop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(687, 450);
            this.Controls.Add(this.whiteBackground);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "PlayersTop";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Топ игроков";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            this.whiteBackground.ResumeLayout(false);
            this.whiteBackground.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.exitToLaucherWindow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.playersListSapperTop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.playersListSnakeTop)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel whiteBackground;
        private System.Windows.Forms.Label labelPlayersTopSnake;
        private System.Windows.Forms.DataGridView playersListSnakeTop;
        private System.Windows.Forms.Label labelPlayersTopSapper;
        private System.Windows.Forms.DataGridView playersListSapperTop;
        private MySql.Data.MySqlClient.MySqlDataAdapter mySqlDataAdapter1;
        private System.Windows.Forms.PictureBox exitToLaucherWindow;
        private System.Windows.Forms.Label myPlaceInTopSapper;
        private System.Windows.Forms.Label myPlaceInTopSnake;
        private Controls.Button HideWindow;
        private Controls.Button CloseWindow;
    }
}