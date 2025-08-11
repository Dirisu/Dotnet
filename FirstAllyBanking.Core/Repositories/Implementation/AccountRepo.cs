using FirstAllyBanking.Core.Context;
using FirstAllyBanking.Core.DTOModels.ResponseDto;
using FirstAllyBanking.Core.Entities;
using FirstAllyBanking.Core.Helpers;
using FirstAllyBanking.Core.Repositories.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Diagnostics;

namespace FirstAllyBanking.Core.Repositories.Implementation
{
    public class AccountRepo : IAccountRepo
    {
        private readonly AppSettings _appsettings;
        private readonly FirstAllyBankingDBContext _firstAllyBankingDBContext;
        private readonly ICryptographyService _cryptography;

        public AccountRepo(IOptions<AppSettings> appsettings, FirstAllyBankingDBContext firstAllyBankingDBContext, ICryptographyService cryptography)
        {
            _appsettings = appsettings.Value;
            _firstAllyBankingDBContext = firstAllyBankingDBContext;
            _cryptography = cryptography;
        }

        public async Task<dynamic> GetAccountDetails(string account_no)
        {
            var query = @"
                SELECT 
                    b.title, 
                    b.first_name, 
                    b.middle_name, 
                    b.last_name, 
                    b.full_name, 
                    b.address, 
                    b.gender, 
                    b.date_of_birth, 
                    b.email, 
                    b.phone_number, 
                    b.id_type, 
                    b.id_number, 
                    b.id_issue_date, 
                    b.id_expiry_date, 
                    b.bvn_number, 
                    b.mothers_maiden_name, 
                    b.marital_status, 
                    b.nationality, 
                    b.account_type, 
                    b.account_officer, 
                    b.account_branch_code, 
                    b.religion, 
                    b.customer_id
                FROM 
                    CustomerInformation b
                INNER JOIN 
                    Account a ON b.customer_id = a.customer_id
                WHERE 
                    a.account_no = @account_no;
            ";


            var result = new List<AccountEnquiryResponseDto>();

            try
            {
                using (var connection = new SqlConnection(_appsettings.ConnectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@account_no", account_no);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                result.Add(new AccountEnquiryResponseDto
                                {
                                    title = reader["title"].ToString(),
                                    first_name = reader["first_name"].ToString(),
                                    middle_name = reader["middle_name"].ToString(),
                                    last_name = reader["last_name"].ToString(),
                                    full_name = reader["full_name"].ToString(),
                                    address = _cryptography.Decrypt(reader["address"].ToString()),
                                    gender = reader["gender"].ToString(),
                                    date_of_birth = reader["date_of_birth"].ToString(),
                                    email = _cryptography.Decrypt(reader["email"].ToString()),
                                    phone_number = _cryptography.Decrypt(reader["phone_number"].ToString()),
                                    id_type = reader["id_type"].ToString(),
                                    id_number = _cryptography.Decrypt(reader["id_number"].ToString()),
                                    id_issue_date = reader["id_issue_date"].ToString(),
                                    id_expiry_date = reader["id_expiry_date"].ToString(),
                                    bvn_number = _cryptography.Decrypt(reader["bvn_number"].ToString()),
                                    mothers_maiden_name = _cryptography.Decrypt(reader["mothers_maiden_name"].ToString()),
                                    marital_status = reader["marital_status"].ToString(),
                                    nationality = reader["nationality"].ToString(),
                                    account_type = reader["account_type"].ToString(),
                                    account_officer = reader["account_officer"].ToString(),
                                    account_branch_code = reader["account_branch_code"].ToString(),
                                    religion = reader["religion"].ToString(),
                                    customer_id = reader["customer_id"].ToString()
                                });

                            }
                        }
                    }
                    if (!result.Any())
                    {
                        return new
                        {
                            Message = $"No account found with the provided account number - {account_no}.",
                            Status = "Not Found"
                        };
                    }

                    return new
                    {
                        Message = "Account details retrieved successfully",
                        Status = "Success",
                        AccountDetails = result
                    };
                }
            }
            catch (Exception ex)
            {
                Activity.Current?.AddTag("Error", ex.Message);

                return new
                {
                    Message = "An error occurred while retrieving account details.",
                    Status = "Error",
                    Error = ex.Message
                };
            }
        }

        public async Task<dynamic> GetTransactionHistory(string account_no)
        {
            var query = @"
                SELECT 
                    account_no, 
                    available_balance, 
                    currency, 
                    transaction_type, 
                    transaction_amount, 
                    transaction_ref, 
                    transaction_date, 
                    narration, 
                    closing_balance, 
                    debit_account, 
                    credit_account
                FROM 
                    TransactionInformation

                WHERE 
                    account_no = @account_no;
            ";


            var result = new List<TransactionHistoryResponseDto>();

            try
            {
                using (var connection = new SqlConnection(_appsettings.ConnectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@account_no", account_no);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                result.Add(new TransactionHistoryResponseDto
                                {
                                    account_no = reader["account_no"].ToString(),
                                    available_balance = Convert.ToDouble(reader["available_balance"]),
                                    currency = reader["currency"].ToString(),
                                    transaction_type = reader["transaction_type"].ToString(),
                                    transaction_amount = Convert.ToDouble(reader["transaction_amount"]),
                                    transaction_ref = reader["transaction_ref"].ToString(),
                                    transaction_date = Convert.ToDateTime(reader["transaction_date"]),
                                    narration = reader["narration"].ToString(),
                                    closing_balance = Convert.ToDouble(reader["closing_balance"]),
                                    debit_account = reader["debit_account"].ToString(),
                                    credit_account = reader["credit_account"].ToString()
                                });

                            }
                        }
                    }
                    if (!result.Any())
                    {
                        return new
                        {
                            Message = $"No transaction(s) found with the provided account number: - {account_no}.",
                            Status = "Not Found"
                        };
                    }

                    return new
                    {
                        Message = "Transaction details retrieved successfully",
                        Status = "Success",
                        AccountDetails = result

                    };
                }
            }
            catch (Exception ex)
            {
                Activity.Current?.AddTag("Error", ex.Message);

                return new
                {
                    Message = "An error occurred while retrieving transaction history.",
                    Status = "Error",
                    Error = ex.Message
                };
            }
        }
    }
}
