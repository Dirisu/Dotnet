using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAllyBanking.Infrastructure.Commands
{
    public class DepositCommand
    {
        public string? TransactionId { get; set; }
        public string CreditAccount { get; set; }
        public double Amount { get; set; }
        public string Currency { get; set; }
        public string TransactionType { get; } = "Deposit";
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
        public string? Narration { get; set; } // Optional description of the transaction

    }
}
