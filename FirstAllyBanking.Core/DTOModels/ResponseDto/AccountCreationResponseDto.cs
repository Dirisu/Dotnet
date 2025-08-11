namespace FirstAllyBanking.Core.DTOModels.ResponseDto
{
    public class AccountCreationResponseDto
    {
        public string Message { get; set; }
        public int StatusCode { get; set; }
        public string AccountNumber { get; set; }
        public string CustomerId { get; set; }
    }
}
