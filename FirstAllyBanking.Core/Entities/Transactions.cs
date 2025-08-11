using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAllyBanking.Core.Entities
{
    public class Transactions
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public string Id { get; set; }
        public string account_no { get; set; }
        public double available_balance { get; set; }
        public string currency { get; set; }
        public string transaction_type { get; set; }
        public double transaction_amount { get; set; }
        public string transaction_ref { get; set; }
        public DateTime transaction_date { get; set; }
        public string narration { get; set; }
        public double closing_balance { get; set; }
        public string debit_account { get; set; }
        public string credit_account { get; set; }
    }

}
