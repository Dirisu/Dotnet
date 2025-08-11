using System.Security.Cryptography;

namespace FirstAllyBanking.Core.Helpers
{
    public class Utilities
    {
        public static string GenerateAccountNumber()
        {
            using(var random = RandomNumberGenerator.Create())
            {
                var bytes = new byte[4];
                random.GetBytes(bytes);
                var accountNumber = BitConverter.ToInt32(bytes, 0);

                accountNumber = (int)(Math.Abs(accountNumber) % 10000000000); // Ensure it's a 9-digit number
                return accountNumber.ToString("D10"); // Format as a 10-digit string
            }
        }

        public static string GenerateCustomerId()
        {
            using (var random = RandomNumberGenerator.Create())
            {
                var bytes = new byte[4];
                random.GetBytes(bytes);
                var customerNumber = BitConverter.ToInt32(bytes, 0);

                // Ensure the number is positive and within the 9-digit range
                customerNumber = Math.Abs(customerNumber) % 1000000000; // Ensure it's a 9-digit number

                // Return a 10-digit string, padded with leading zeros if necessary
                return customerNumber.ToString("D9"); // "D10" ensures a 9-digit string
            }
        }

    }
}
