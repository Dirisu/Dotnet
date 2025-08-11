using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FirstAllyBanking.Core.DTOModels;
using FirstAllyBanking.Core.DTOModels.Commands;

namespace FirstAllyBanking.Infrastructure.Services.Interface
{
    public interface IUsersService
    {
        Task<GenericResponse<string>> RegisterUser(RegisterUser command);
        Task<GenericResponse<string>> UpdateUser(RegisterUser command);
    }
}
