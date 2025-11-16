using System.Windows.Forms;

namespace Games_Launcher
{
    partial class LoginWindow
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelAuthorization = new System.Windows.Forms.Label();
            this.labelLoginAuthorize = new System.Windows.Forms.Label();
            this.loginAuthorize = new System.Windows.Forms.TextBox();
            this.labelPasswordAuthorize = new System.Windows.Forms.Label();
            this.passwordAuthorize = new System.Windows.Forms.TextBox();
            this.errorAuthorize = new System.Windows.Forms.Label();
            this.labelDontHaveAccount = new System.Windows.Forms.Label();
            this.createAccount = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.forgotPassword = new System.Windows.Forms.Label();
            this.login = new Games_Launcher.Controls.Button();
            this.HideWindow = new Games_Launcher.Controls.Button();
            this.CloseWindow = new Games_Launcher.Controls.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelAuthorization
            // 
            this.labelAuthorization.AutoSize = true;
            this.labelAuthorization.Font = new System.Drawing.Font("Rubik", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelAuthorization.Location = new System.Drawing.Point(169, 94);
            this.labelAuthorization.Name = "labelAuthorization";
            this.labelAuthorization.Size = new System.Drawing.Size(255, 46);
            this.labelAuthorization.TabIndex = 0;
            this.labelAuthorization.Text = "Ауторизация";
            this.labelAuthorization.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelAuthorization.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelAuthorization.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // labelLoginAuthorize
            // 
            this.labelLoginAuthorize.AutoSize = true;
            this.labelLoginAuthorize.Font = new System.Drawing.Font("Rubik", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelLoginAuthorize.Location = new System.Drawing.Point(128, 169);
            this.labelLoginAuthorize.Name = "labelLoginAuthorize";
            this.labelLoginAuthorize.Size = new System.Drawing.Size(74, 26);
            this.labelLoginAuthorize.TabIndex = 1;
            this.labelLoginAuthorize.Text = "Логин";
            this.labelLoginAuthorize.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelLoginAuthorize.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // loginAuthorize
            // 
            this.loginAuthorize.Font = new System.Drawing.Font("Rubik", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.loginAuthorize.Location = new System.Drawing.Point(204, 169);
            this.loginAuthorize.Name = "loginAuthorize";
            this.loginAuthorize.Size = new System.Drawing.Size(194, 26);
            this.loginAuthorize.TabIndex = 2;
            // 
            // labelPasswordAuthorize
            // 
            this.labelPasswordAuthorize.AutoSize = true;
            this.labelPasswordAuthorize.Font = new System.Drawing.Font("Rubik", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPasswordAuthorize.Location = new System.Drawing.Point(115, 217);
            this.labelPasswordAuthorize.Name = "labelPasswordAuthorize";
            this.labelPasswordAuthorize.Size = new System.Drawing.Size(87, 26);
            this.labelPasswordAuthorize.TabIndex = 3;
            this.labelPasswordAuthorize.Text = "Пароль";
            this.labelPasswordAuthorize.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelPasswordAuthorize.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // passwordAuthorize
            // 
            this.passwordAuthorize.Font = new System.Drawing.Font("Rubik", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.passwordAuthorize.Location = new System.Drawing.Point(204, 217);
            this.passwordAuthorize.Name = "passwordAuthorize";
            this.passwordAuthorize.PasswordChar = '*';
            this.passwordAuthorize.Size = new System.Drawing.Size(194, 26);
            this.passwordAuthorize.TabIndex = 4;
            // 
            // errorAuthorize
            // 
            this.errorAuthorize.Font = new System.Drawing.Font("Rubik", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.errorAuthorize.ForeColor = System.Drawing.Color.Red;
            this.errorAuthorize.Location = new System.Drawing.Point(18, 252);
            this.errorAuthorize.Name = "errorAuthorize";
            this.errorAuthorize.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.errorAuthorize.Size = new System.Drawing.Size(570, 16);
            this.errorAuthorize.TabIndex = 6;
            this.errorAuthorize.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.errorAuthorize.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.errorAuthorize.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // labelDontHaveAccount
            // 
            this.labelDontHaveAccount.AutoSize = true;
            this.labelDontHaveAccount.Font = new System.Drawing.Font("Rubik", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDontHaveAccount.Location = new System.Drawing.Point(174, 343);
            this.labelDontHaveAccount.Name = "labelDontHaveAccount";
            this.labelDontHaveAccount.Size = new System.Drawing.Size(121, 20);
            this.labelDontHaveAccount.TabIndex = 7;
            this.labelDontHaveAccount.Text = "Нет аккаунта?";
            this.labelDontHaveAccount.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.labelDontHaveAccount.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            // 
            // createAccount
            // 
            this.createAccount.AutoSize = true;
            this.createAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.createAccount.Font = new System.Drawing.Font("Rubik", 12F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.createAccount.Location = new System.Drawing.Point(292, 343);
            this.createAccount.Name = "createAccount";
            this.createAccount.Size = new System.Drawing.Size(95, 20);
            this.createAccount.TabIndex = 8;
            this.createAccount.Text = "Так создай";
            this.createAccount.Click += new System.EventHandler(this.CreateAccount_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Games_Launcher.Properties.Resources.visibility_password;
            this.pictureBox1.Location = new System.Drawing.Point(400, 219);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(25, 22);
            this.pictureBox1.TabIndex = 59;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SeePassword);
            this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DontSeePassword);
            // 
            // forgotPassword
            // 
            this.forgotPassword.AutoSize = true;
            this.forgotPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.forgotPassword.Font = new System.Drawing.Font("Rubik", 12F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.forgotPassword.Location = new System.Drawing.Point(227, 374);
            this.forgotPassword.Name = "forgotPassword";
            this.forgotPassword.Size = new System.Drawing.Size(123, 20);
            this.forgotPassword.TabIndex = 60;
            this.forgotPassword.Text = "Забыл пароль?";
            this.forgotPassword.Click += new System.EventHandler(this.ForgotPasswordClick);
            // 
            // login
            // 
            this.login.BackColor = System.Drawing.Color.Tomato;
            this.login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.login.Font = new System.Drawing.Font("Rubik", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.login.ForeColor = System.Drawing.Color.White;
            this.login.Location = new System.Drawing.Point(161, 271);
            this.login.Name = "login";
            this.login.Rounding = 50;
            this.login.RoundingEnable = true;
            this.login.Size = new System.Drawing.Size(263, 43);
            this.login.TabIndex = 58;
            this.login.Text = "Войти";
            this.login.Click += new System.EventHandler(this.Login_Click);
            // 
            // HideWindow
            // 
            this.HideWindow.BackColor = System.Drawing.Color.Silver;
            this.HideWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HideWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.HideWindow.ForeColor = System.Drawing.Color.Black;
            this.HideWindow.Location = new System.Drawing.Point(525, 7);
            this.HideWindow.Name = "HideWindow";
            this.HideWindow.Rounding = 30;
            this.HideWindow.RoundingEnable = true;
            this.HideWindow.Size = new System.Drawing.Size(24, 26);
            this.HideWindow.TabIndex = 57;
            this.HideWindow.Text = "-";
            this.HideWindow.Click += new System.EventHandler(this.HideWindow_Click);
            // 
            // CloseWindow
            // 
            this.CloseWindow.BackColor = System.Drawing.Color.Silver;
            this.CloseWindow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseWindow.Font = new System.Drawing.Font("Rubik", 14.25F);
            this.CloseWindow.ForeColor = System.Drawing.Color.Black;
            this.CloseWindow.Location = new System.Drawing.Point(555, 7);
            this.CloseWindow.Name = "CloseWindow";
            this.CloseWindow.Rounding = 30;
            this.CloseWindow.RoundingEnable = true;
            this.CloseWindow.Size = new System.Drawing.Size(24, 26);
            this.CloseWindow.TabIndex = 56;
            this.CloseWindow.Text = "X";
            this.CloseWindow.Click += new System.EventHandler(this.CloseWindow_Click);
            // 
            // LoginWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(590, 403);
            this.Controls.Add(this.forgotPassword);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.login);
            this.Controls.Add(this.HideWindow);
            this.Controls.Add(this.CloseWindow);
            this.Controls.Add(this.createAccount);
            this.Controls.Add(this.labelDontHaveAccount);
            this.Controls.Add(this.errorAuthorize);
            this.Controls.Add(this.passwordAuthorize);
            this.Controls.Add(this.labelPasswordAuthorize);
            this.Controls.Add(this.loginAuthorize);
            this.Controls.Add(this.labelLoginAuthorize);
            this.Controls.Add(this.labelAuthorization);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "LoginWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ауторизация";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SetLastPoint);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MoveScreen);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelAuthorization;
        private System.Windows.Forms.Label labelLoginAuthorize;
        private System.Windows.Forms.TextBox loginAuthorize;
        private System.Windows.Forms.Label labelPasswordAuthorize;
        private System.Windows.Forms.TextBox passwordAuthorize;
        private System.Windows.Forms.Label errorAuthorize;
        private System.Windows.Forms.Label labelDontHaveAccount;
        private System.Windows.Forms.Label createAccount;
        private Controls.Button HideWindow;
        private Controls.Button CloseWindow;
        private Controls.Button login;
        private PictureBox pictureBox1;
        private Label forgotPassword;
    }
}

