using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAllyBanking.Infrastructure.Commands
{
    public class TransactionCommand
    {
        public string? TransactionId { get; set; }
        [Required]
        public string DebitAccount { get; set; }
        [Required]
        public string CreditAccount { get; set; }
        public double Amount { get; set; }
        [StringLength(3)]
        public string Currency { get; set; } // e.g., "USD", "EUR"
        [Required]
        public string TransactionType { get; set; } // e.g., "Transfer", "Deposit", "Withdrawal"
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
        public string Narration { get; set; } // Optional description of the transaction
    }
}
