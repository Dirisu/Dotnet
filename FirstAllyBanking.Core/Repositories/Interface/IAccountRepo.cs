namespace FirstAllyBanking.Core.Repositories.Interface
{
    public interface IAccountRepo
    {
        Task<dynamic> GetAccountDetails(string account_no);
        Task<dynamic> GetTransactionHistory(string account_no);
    }
}
