using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FirstAllyBanking.Infrastructure.Commands;

namespace FirstAllyBanking.Infrastructure.Services.Interface
{
    public interface ITransactionService
    {
        Task<dynamic> DoTransfer(TransactionCommand transaction);
        Task<dynamic> DoDeposit(DepositCommand deposit);
        Task<dynamic> DoWithdrawal(WithdrawalCommand transaction);
    }
}
