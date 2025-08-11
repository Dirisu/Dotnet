using System.ComponentModel.DataAnnotations;

namespace FirstAllyBanking.Core.DTOModels.RequestDto
{
    public class AccountCreationRequestDto
    {
        public string title { get; set; }
        public string first_name { get; set; }
        public string middle_name { get; set; }
        public string last_name { get; set; }
        public string full_name { get; set; }
        public string address { get; set; }
        public string gender { get; set; }
        public string date_of_birth { get; set; }
        public string email { get; set; }

        [StringLength(11, MinimumLength = 11, ErrorMessage = "Phone number must be exactly 11 digits.")]
        public string phone_number { get; set; }
        public string id_type { get; set; }
        public string id_number { get; set; }
        public string id_issue_date { get; set; }
        public string id_expiry_date { get; set; }

        [StringLength(11, MinimumLength = 11, ErrorMessage = "BVN must be exactly 11 digits.")]
        public string bvn_number { get; set; }
        public string mothers_maiden_name { get; set; }
        public string marital_status { get; set; }
        public string nationality { get; set; }
        public string account_type { get; set; }
        public string account_officer { get; set; }
        public string account_branch_code { get; set; }
        public string religion { get; set; }
        public string customer_id { get; set; }
    }
}
