namespace Games_Launcher.Authorize.Forms
{
    partial class ForgotPassword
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
            this.labelWriteLogin = new System.Windows.Forms.Label();
            this.login = new System.Windows.Forms.TextBox();
            this.ready = new Games_Launcher.Controls.Button();
            this.HideWindow = new Games_Launcher.Controls.Button();
            this.CloseWindow = new Games_Launcher.Controls.Button();
            this.error = new System.Windows.Forms.Label();
            this.backToLoginWindow = new System.Windows.Forms.PictureBox();
            this.exitToLoginWindow = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.backToLoginWindow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.exitToLoginWindow)).BeginInit();
            this.SuspendLayout();
            // 
            // labelWriteLogin
            // 
            this.labelWriteLogin.AutoSize = true;
            this.labelWriteLogin.Font = new System.Drawing.Font("Rubik", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelWriteLogin.Location = new System.Drawing.Point(95, 72);
            this.labelWriteLogin.Name = "labelWriteLogin";
            this.labelWriteLogin.Size = new System.Drawing.Size(217, 26);
            this.labelWriteLogin.TabIndex = 2;
            this.labelWriteLogin.Text = "Введите свой логин";
            // 
            // login
            // 
            this.login.Font = new System.Drawing.Font("Rubik", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.login.Location = new System.Drawing.Point(104, 110);
            this.login.Name = "login";
            this.login.Size = new System.Drawing.Size(194, 26);
            this.login.TabIndex = 3;
            // 
            // ready
            // 
            this.ready.BackColor = System.Drawing.Color.Tomato;
            this.ready.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ready.Font = new System.Drawing.Font("Rubik", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ready.ForeColor = System.Drawing.Color.White;
            this.ready.Location = new System.Drawing.Point(100, 167);
            this.ready.Name = "ready";
            this.ready.Rounding = 50;
            this.ready.RoundingEnable = true;
            this.ready.Size = new System.Drawing.Size(212, 45);
            this.ready.TabIndex = 59;
            this.ready.Text = "Готово";
            this.ready.Click += new System.EventHandler(this.Ready_Click);
            // 
            // HideWindow
            // 
            this.HideWindow.BackColor = System.Drawing.Color.Silver;
            this.HideWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HideWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.HideWindow.ForeColor = System.Drawing.Color.Black;
            this.HideWindow.Location = new System.Drawing.Point(349, 12);
            this.HideWindow.Name = "HideWindow";
            this.HideWindow.Rounding = 30;
            this.HideWindow.RoundingEnable = true;
            this.HideWindow.Size = new System.Drawing.Size(24, 26);
            this.HideWindow.TabIndex = 62;
            this.HideWindow.Text = "-";
            this.HideWindow.Click += new System.EventHandler(this.HideWindow_Click);
            // 
            // CloseWindow
            // 
            this.CloseWindow.BackColor = System.Drawing.Color.Silver;
            this.CloseWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.CloseWindow.ForeColor = System.Drawing.Color.Black;
            this.CloseWindow.Location = new System.Drawing.Point(379, 12);
            this.CloseWindow.Name = "CloseWindow";
            this.CloseWindow.Rounding = 30;
            this.CloseWindow.RoundingEnable = true;
            this.CloseWindow.Size = new System.Drawing.Size(24, 26);
            this.CloseWindow.TabIndex = 61;
            this.CloseWindow.Text = "X";
            this.CloseWindow.Click += new System.EventHandler(this.CloseWindow_Click);
            // 
            // error
            // 
            this.error.Font = new System.Drawing.Font("Rubik", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.error.ForeColor = System.Drawing.Color.Red;
            this.error.Location = new System.Drawing.Point(55, 139);
            this.error.Name = "error";
            this.error.Size = new System.Drawing.Size(305, 22);
            this.error.TabIndex = 64;
            this.error.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // backToLoginWindow
            // 
            this.backToLoginWindow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.backToLoginWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.backToLoginWindow.Image = global::Games_Launcher.Properties.Resources.back;
            this.backToLoginWindow.Location = new System.Drawing.Point(12, 12);
            this.backToLoginWindow.Name = "backToLoginWindow";
            this.backToLoginWindow.Size = new System.Drawing.Size(35, 34);
            this.backToLoginWindow.TabIndex = 63;
            this.backToLoginWindow.TabStop = false;
            this.backToLoginWindow.Click += new System.EventHandler(this.Back);
            // 
            // exitToLoginWindow
            // 
            this.exitToLoginWindow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.exitToLoginWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exitToLoginWindow.Image = global::Games_Launcher.Properties.Resources.back;
            this.exitToLoginWindow.Location = new System.Drawing.Point(-162, 15);
            this.exitToLoginWindow.Name = "exitToLoginWindow";
            this.exitToLoginWindow.Size = new System.Drawing.Size(35, 34);
            this.exitToLoginWindow.TabIndex = 60;
            this.exitToLoginWindow.TabStop = false;
            // 
            // ForgotPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(414, 285);
            this.Controls.Add(this.error);
            this.Controls.Add(this.backToLoginWindow);
            this.Controls.Add(this.HideWindow);
            this.Controls.Add(this.CloseWindow);
            this.Controls.Add(this.exitToLoginWindow);
            this.Controls.Add(this.ready);
            this.Controls.Add(this.login);
            this.Controls.Add(this.labelWriteLogin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ForgotPassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ForgotPasswordFirstStep";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            ((System.ComponentModel.ISupportInitialize)(this.backToLoginWindow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.exitToLoginWindow)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelWriteLogin;
        private System.Windows.Forms.TextBox login;
        private Controls.Button ready;
        private Controls.Button HideWindow;
        private Controls.Button CloseWindow;
        private System.Windows.Forms.PictureBox exitToLoginWindow;
        private System.Windows.Forms.PictureBox backToLoginWindow;
        private System.Windows.Forms.Label error;
    }
}