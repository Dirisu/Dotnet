using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAllyBanking.Infrastructure.Services.Interface
{
    internal interface IUserContextService
    {
        string? GetUserId();
    }
}
