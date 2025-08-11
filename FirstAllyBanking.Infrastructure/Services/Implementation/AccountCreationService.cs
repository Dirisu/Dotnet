using FirstAllyBanking.Core.Context;
using FirstAllyBanking.Core.DTOModels.RequestDto;
using FirstAllyBanking.Core.DTOModels.ResponseDto;
using FirstAllyBanking.Core.Entities;
using FirstAllyBanking.Core.Helpers;
using FirstAllyBanking.Infrastructure.Services.Interface;
using Microsoft.Extensions.Options;
using System.Diagnostics;

namespace FirstAllyBanking.Infrastructure.Services.Implementation
{
    public class AccountCreationService : IAccountCreationService
    {
        private readonly AppSettings _appsettings;
        private readonly FirstAllyBankingDBContext _firstAllyBankingDBContext;

        public AccountCreationService(IOptions<AppSettings> appsettings, FirstAllyBankingDBContext firstAllyBankingDBContext)
        {
            _appsettings = appsettings.Value;
            _firstAllyBankingDBContext = firstAllyBankingDBContext;
        }

        public async Task<AccountCreationResponseDto> CreateAccountAsync(AccountCreationRequestDto customerInfo)
        {

            var result = new AccountCreationResponseDto();

            

            if (customerInfo == null)
            {
                throw new ArgumentNullException(nameof(customerInfo), "Customer information cannot be null.");
            }
            try
            {
                var request = new CustomerInformation
                {
                    title = customerInfo.title,
                    first_name = customerInfo.first_name,
                    middle_name = customerInfo.middle_name,
                    last_name = customerInfo.last_name,
                    full_name = customerInfo.full_name,
                    address = customerInfo.address,
                    gender = customerInfo.gender,
                    date_of_birth = customerInfo.date_of_birth,
                    email = customerInfo.email,
                    phone_number = customerInfo.phone_number,
                    id_type = customerInfo.id_type,
                    id_number = customerInfo.id_number,
                    id_issue_date = customerInfo.id_issue_date,
                    id_expiry_date = customerInfo.id_expiry_date,
                    bvn_number = customerInfo.bvn_number,
                    mothers_maiden_name = customerInfo.mothers_maiden_name,
                    marital_status = customerInfo.marital_status,
                    nationality = customerInfo.nationality,
                    account_type = customerInfo.account_type,
                    account_officer = customerInfo.account_officer,
                    account_branch_code = customerInfo.account_branch_code,
                    religion = customerInfo.religion,
                    customer_id = Utilities.GenerateCustomerId()
                };



                await _firstAllyBankingDBContext.CustomerInformation.AddAsync(request);

                var account = new Account
                {
                    customer_id = request.customer_id,
                    account_no = Utilities.GenerateAccountNumber(),
                    date_opened = DateTime.UtcNow,
                    account_balance = 0.0 // Initial balance set to zero
                };

                await _firstAllyBankingDBContext.Account.AddAsync(account);

                await _firstAllyBankingDBContext.SaveChangesAsync();

                result.Message = "Account created successfully.";
                result.StatusCode = 200;
                result.AccountNumber = account.account_no;
                result.CustomerId = request.customer_id;

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                result.Message = "An error occurred while creating the account.";
                result.StatusCode = 500;

                return result;
            }
        }

    }
}
