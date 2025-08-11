using FirstAllyBanking.Core.Entities;
using FirstAllyBanking.Core.Helpers;
using FirstAllyBanking.Core.Repositories.Implementation;
using Microsoft.Extensions.Options;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace FirstAllyBanking.UnitTest
{
    public class UnitTest1
    {
        private readonly Mock<IOptions<AppSettings>> _mockAppSettings;
        private readonly Mock<ICryptographyService> _mockCryptographyService;
        private readonly AccountRepo _accountRepo;

        public UnitTest1()
        {
            _mockAppSettings = new Mock<IOptions<AppSettings>>();
            _mockCryptographyService = new Mock<ICryptographyService>();

            _mockAppSettings.Setup(a => a.Value).Returns(new AppSettings
            {
                ConnectionString = "FakeConnectionString"
            });

            // FirstAllyBankingDBContext is not used in GetAccountDetails, so we can pass null
            _accountRepo = new AccountRepo(_mockAppSettings.Object, null, _mockCryptographyService.Object);
        }

        [Fact]
        public async Task GetAccountDetails_ReturnsNotFound_WhenNoRecordExists()
        {
            // Arrange
            string fakeAccountNo = "0000000000";

            // Act
            var result = await _accountRepo.GetAccountDetails(fakeAccountNo);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Not Found", result.Status);
            Assert.Contains("No account found", result.Message);
        }

        [Fact]
        public async Task GetAccountDetails_ReturnsError_WhenConnectionFails()
        {
            // Arrange
            var mockAppSettings = new Mock<IOptions<AppSettings>>();
            mockAppSettings.Setup(a => a.Value).Returns(new AppSettings
            {
                ConnectionString = "InvalidConnectionString" 
            });

            var repoWithBadConn = new AccountRepo(mockAppSettings.Object, null, _mockCryptographyService.Object);

            // Act
            var result = await repoWithBadConn.GetAccountDetails("123456");

            // Assert
            Assert.Equal("Error", result.Status);
            Assert.Equal("An error occurred while retrieving account details.", result.Message);
            Assert.False(string.IsNullOrEmpty(result.Error));
        }
    }
}
