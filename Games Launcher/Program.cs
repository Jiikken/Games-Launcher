using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Management;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Games_Launcher
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            /** 
               Запуск загрузочного экрана 
            **/

            int isAuthorize = DataBase.Authorize.IsAuthorizeUser();

            if (isAuthorize >= 0)
            {
                if (isAuthorize == 1)
                {
                    Application.Run(new GamesLauncher());
                }
                else if (isAuthorize == 0)
                {
                    Application.Run(new LoginWindow());
                }
            }
            else if (isAuthorize == -1)
            {
                Application.Run(new RegisterWindow());
            }
        }
    }
}
