using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Games_Launcher.Authorize.Controllers;

namespace Games_Launcher.Authorize.ForgotPassword
{
    class ConfirmationClass
    {
        public static bool IsValidConfirmationCode(string confirmationCode, out string error)
        {
            if (confirmationCode == ForgotPasswordClass.GetConfirmationCode())
            {
                error = "";
                return true;
            }
            else
            {
                error = "Код подтверждение не сходится с тем, что был отправлен";
                return false;
            }
        }
    }
}
