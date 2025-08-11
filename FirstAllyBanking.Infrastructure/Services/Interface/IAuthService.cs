using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAllyBanking.Infrastructure.Services.Interface
{
    public interface IAuthService
    {
        Task<dynamic> AuthenticateUser(string username, string password);
    }
}
