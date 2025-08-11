using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAllyBanking.Core.DTOModels.Commands
{
    public class LoginRequestCommand
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
