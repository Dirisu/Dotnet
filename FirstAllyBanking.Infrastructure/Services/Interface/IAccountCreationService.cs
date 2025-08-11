using FirstAllyBanking.Core.DTOModels.RequestDto;
using FirstAllyBanking.Core.DTOModels.ResponseDto;
using FirstAllyBanking.Core.Entities;

namespace FirstAllyBanking.Infrastructure.Services.Interface
{
    public interface IAccountCreationService
    {
        Task<AccountCreationResponseDto> CreateAccountAsync(AccountCreationRequestDto customerInfo);
    }
}
