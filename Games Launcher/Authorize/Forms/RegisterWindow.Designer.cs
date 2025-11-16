namespace Games_Launcher
{
    partial class RegisterWindow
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
            this.components = new System.ComponentModel.Container();
            this.errorRegister = new System.Windows.Forms.Label();
            this.mail = new System.Windows.Forms.TextBox();
            this.passwordRegister = new System.Windows.Forms.TextBox();
            this.loginRegister = new System.Windows.Forms.TextBox();
            this.labelMail = new System.Windows.Forms.Label();
            this.labelPasswordRegister = new System.Windows.Forms.Label();
            this.labelLoginRegister = new System.Windows.Forms.Label();
            this.labelRegister = new System.Windows.Forms.Label();
            this.infoLogin = new System.Windows.Forms.ToolTip(this.components);
            this.pictureInfoLogin = new System.Windows.Forms.PictureBox();
            this.exitToLoginWindow = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Register = new Games_Launcher.Controls.Button();
            this.HideWindow = new Games_Launcher.Controls.Button();
            this.CloseWindow = new Games_Launcher.Controls.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureInfoLogin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.exitToLoginWindow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // errorRegister
            // 
            this.errorRegister.Font = new System.Drawing.Font("Rubik", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.errorRegister.ForeColor = System.Drawing.Color.Red;
            this.errorRegister.Location = new System.Drawing.Point(18, 296);
            this.errorRegister.Name = "errorRegister";
            this.errorRegister.Size = new System.Drawing.Size(562, 47);
            this.errorRegister.TabIndex = 18;
            this.errorRegister.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.errorRegister.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.errorRegister.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // mail
            // 
            this.mail.Font = new System.Drawing.Font("Rubik", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.mail.Location = new System.Drawing.Point(204, 269);
            this.mail.Name = "mail";
            this.mail.Size = new System.Drawing.Size(194, 26);
            this.mail.TabIndex = 16;
            // 
            // passwordRegister
            // 
            this.passwordRegister.Font = new System.Drawing.Font("Rubik", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.passwordRegister.Location = new System.Drawing.Point(204, 217);
            this.passwordRegister.Name = "passwordRegister";
            this.passwordRegister.PasswordChar = '*';
            this.passwordRegister.Size = new System.Drawing.Size(194, 26);
            this.passwordRegister.TabIndex = 15;
            // 
            // loginRegister
            // 
            this.loginRegister.Font = new System.Drawing.Font("Rubik", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.loginRegister.Location = new System.Drawing.Point(204, 169);
            this.loginRegister.Name = "loginRegister";
            this.loginRegister.Size = new System.Drawing.Size(194, 26);
            this.loginRegister.TabIndex = 14;
            // 
            // labelMail
            // 
            this.labelMail.AutoSize = true;
            this.labelMail.Font = new System.Drawing.Font("Rubik", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelMail.Location = new System.Drawing.Point(128, 269);
            this.labelMail.Name = "labelMail";
            this.labelMail.Size = new System.Drawing.Size(74, 26);
            this.labelMail.TabIndex = 13;
            this.labelMail.Text = "Почта";
            this.labelMail.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelMail.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // labelPasswordRegister
            // 
            this.labelPasswordRegister.AutoSize = true;
            this.labelPasswordRegister.Font = new System.Drawing.Font("Rubik", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPasswordRegister.Location = new System.Drawing.Point(115, 217);
            this.labelPasswordRegister.Name = "labelPasswordRegister";
            this.labelPasswordRegister.Size = new System.Drawing.Size(87, 26);
            this.labelPasswordRegister.TabIndex = 12;
            this.labelPasswordRegister.Text = "Пароль";
            this.labelPasswordRegister.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelPasswordRegister.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // labelLoginRegister
            // 
            this.labelLoginRegister.AutoSize = true;
            this.labelLoginRegister.Font = new System.Drawing.Font("Rubik", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelLoginRegister.Location = new System.Drawing.Point(128, 169);
            this.labelLoginRegister.Name = "labelLoginRegister";
            this.labelLoginRegister.Size = new System.Drawing.Size(74, 26);
            this.labelLoginRegister.TabIndex = 11;
            this.labelLoginRegister.Text = "Логин";
            this.labelLoginRegister.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelLoginRegister.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // labelRegister
            // 
            this.labelRegister.AutoSize = true;
            this.labelRegister.Font = new System.Drawing.Font("Rubik", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelRegister.Location = new System.Drawing.Point(169, 94);
            this.labelRegister.Name = "labelRegister";
            this.labelRegister.Size = new System.Drawing.Size(251, 46);
            this.labelRegister.TabIndex = 10;
            this.labelRegister.Text = "Регистрация";
            this.labelRegister.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelRegister.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // infoLogin
            // 
            this.infoLogin.AutoPopDelay = 5000;
            this.infoLogin.InitialDelay = 500;
            this.infoLogin.ReshowDelay = 1;
            this.infoLogin.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.infoLogin.ToolTipTitle = "Критерии для логина";
            // 
            // pictureInfoLogin
            // 
            this.pictureInfoLogin.Image = global::Games_Launcher.Properties.Resources.info_black;
            this.pictureInfoLogin.Location = new System.Drawing.Point(111, 169);
            this.pictureInfoLogin.Name = "pictureInfoLogin";
            this.pictureInfoLogin.Size = new System.Drawing.Size(24, 26);
            this.pictureInfoLogin.TabIndex = 19;
            this.pictureInfoLogin.TabStop = false;
            this.infoLogin.SetToolTip(this.pictureInfoLogin, "Логин обязательно должен быть больше 3-ёх символов, но меньше 255-и.\n\nВ логине до" +
        "лжно быть не больше 30% заглавных букв от всего логина.\n\nТакже, не должно быть б" +
        "ольше трёх цифр подряд.");
            // 
            // exitToLoginWindow
            // 
            this.exitToLoginWindow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.exitToLoginWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exitToLoginWindow.Image = global::Games_Launcher.Properties.Resources.back;
            this.exitToLoginWindow.Location = new System.Drawing.Point(12, 12);
            this.exitToLoginWindow.Name = "exitToLoginWindow";
            this.exitToLoginWindow.Size = new System.Drawing.Size(35, 34);
            this.exitToLoginWindow.TabIndex = 22;
            this.exitToLoginWindow.TabStop = false;
            this.exitToLoginWindow.Click += new System.EventHandler(this.ExitToLoginWindow_Click);
            this.exitToLoginWindow.MouseEnter += new System.EventHandler(this.ExitToLoginWindow_MouseEnter);
            this.exitToLoginWindow.MouseLeave += new System.EventHandler(this.ExitToLoginWindow_MouseLeave);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Games_Launcher.Properties.Resources.visibility_password;
            this.pictureBox1.Location = new System.Drawing.Point(400, 219);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(25, 22);
            this.pictureBox1.TabIndex = 60;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SeePassword);
            this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DontSeePassword);
            // 
            // Register
            // 
            this.Register.BackColor = System.Drawing.Color.Tomato;
            this.Register.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Register.Font = new System.Drawing.Font("Rubik", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Register.ForeColor = System.Drawing.Color.White;
            this.Register.Location = new System.Drawing.Point(157, 336);
            this.Register.Name = "Register";
            this.Register.Rounding = 50;
            this.Register.RoundingEnable = true;
            this.Register.Size = new System.Drawing.Size(263, 43);
            this.Register.TabIndex = 56;
            this.Register.Text = "Регистрировать";
            this.Register.Click += new System.EventHandler(this.Register_Click);
            // 
            // HideWindow
            // 
            this.HideWindow.BackColor = System.Drawing.Color.Silver;
            this.HideWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HideWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.HideWindow.ForeColor = System.Drawing.Color.Black;
            this.HideWindow.Location = new System.Drawing.Point(524, 9);
            this.HideWindow.Name = "HideWindow";
            this.HideWindow.Rounding = 30;
            this.HideWindow.RoundingEnable = true;
            this.HideWindow.Size = new System.Drawing.Size(24, 26);
            this.HideWindow.TabIndex = 55;
            this.HideWindow.Text = "-";
            this.HideWindow.Click += new System.EventHandler(this.HideWindow_Click);
            // 
            // CloseWindow
            // 
            this.CloseWindow.BackColor = System.Drawing.Color.Silver;
            this.CloseWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.CloseWindow.ForeColor = System.Drawing.Color.Black;
            this.CloseWindow.Location = new System.Drawing.Point(554, 9);
            this.CloseWindow.Name = "CloseWindow";
            this.CloseWindow.Rounding = 30;
            this.CloseWindow.RoundingEnable = true;
            this.CloseWindow.Size = new System.Drawing.Size(24, 26);
            this.CloseWindow.TabIndex = 54;
            this.CloseWindow.Text = "X";
            this.CloseWindow.Click += new System.EventHandler(this.CloseWindow_Click);
            // 
            // RegisterWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(590, 442);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Register);
            this.Controls.Add(this.HideWindow);
            this.Controls.Add(this.CloseWindow);
            this.Controls.Add(this.exitToLoginWindow);
            this.Controls.Add(this.pictureInfoLogin);
            this.Controls.Add(this.errorRegister);
            this.Controls.Add(this.mail);
            this.Controls.Add(this.passwordRegister);
            this.Controls.Add(this.loginRegister);
            this.Controls.Add(this.labelMail);
            this.Controls.Add(this.labelPasswordRegister);
            this.Controls.Add(this.labelLoginRegister);
            this.Controls.Add(this.labelRegister);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "RegisterWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Регистрация";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            ((System.ComponentModel.ISupportInitialize)(this.pictureInfoLogin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.exitToLoginWindow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureInfoLogin;
        private System.Windows.Forms.Label errorRegister;
        private System.Windows.Forms.TextBox mail;
        private System.Windows.Forms.TextBox passwordRegister;
        private System.Windows.Forms.TextBox loginRegister;
        private System.Windows.Forms.Label labelMail;
        private System.Windows.Forms.Label labelPasswordRegister;
        private System.Windows.Forms.Label labelLoginRegister;
        private System.Windows.Forms.Label labelRegister;
        private System.Windows.Forms.ToolTip infoLogin;
        private System.Windows.Forms.PictureBox exitToLoginWindow;
        private Controls.Button HideWindow;
        private Controls.Button CloseWindow;
        private Controls.Button Register;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}