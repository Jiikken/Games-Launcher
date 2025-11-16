using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Games_Launcher
{
    public class Attributes
    {
        private static Point _lastPoint;

        private static readonly string HWID = GetUserHWID();

        public static bool IsLoginValid(string login)
        {
            string upper_login = login.ToLower();
            int differences = 0;
            int comboDigits = 0;
            for (int i = 0; i < login.Length; i++)
            {
                if (login[i] != upper_login[i])
                {
                    differences++;
                }
            }

            for (int i = 0; i < login.Length; i++)
            {
                if (IsDigit(login[i].ToString()))
                {
                    comboDigits++;
                }
                else
                {
                    comboDigits = 0;
                }
            }

            if (comboDigits > 3)
            {
                return false;
            }

            return (login.Length >= 3 && login.Length <= 255) && Math.Round(login.Length * 30.0 / 100) >= differences;
        }

        public static bool IsDigit(string obj)
        {
            return int.TryParse(obj, out _);
        }

        public static bool IsMailValid(string mail, out string error)
        {
            if (mail.Length == 0)
            {
                error = "Почта не введена";
                return false;
            }

            if (mail.IndexOf("@") > -1)
            {
                if (mail.IndexOf(".", mail.IndexOf("@")) > mail.IndexOf("@"))
                {
                    error = "";
                    return true;
                }
            }

            error = "Адрес электронной почты должен быть в допустимом формате адреса электронной почты. Например \'one@example.com\'";
            return false;
        }

        public static string GetUserHWID()
        {
            ManagementObjectCollection moc = new ManagementClass("Win32_Processor").GetInstances();
            string id = "";
            foreach (ManagementObject mo in moc)
            {
                id = mo.Properties["ProcessorId"].Value.ToString();
                break;
            }
            return id;
        }

        public static string GetHWID()
        {
            return HWID;
        }

        public static void SetLastPoint(MouseEventArgs e)
        {
            _lastPoint = new Point(e.X, e.Y);
        }

        public static void MoveScreen(MouseEventArgs e, Form currentForm)
        {
            if (e.Button == MouseButtons.Left)
            {
                currentForm.Left += e.X - _lastPoint.X;
                currentForm.Top += e.Y - _lastPoint.Y;
            }
        }

        public static void ExitToLauncher(Form currentForm)
        {
            currentForm.Close();
            GamesLauncher launcher = new GamesLauncher();
            launcher.Show();
        }

        
    }
}
