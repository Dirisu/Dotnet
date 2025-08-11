using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAllyBanking.Core.Entities
{
    public class AuditLog
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public string LogId { get; set; }
        public string PerformedBy { get; set; }
        public string PerformedAt { get; set; }
        public string Details { get; set; }
    }

}
