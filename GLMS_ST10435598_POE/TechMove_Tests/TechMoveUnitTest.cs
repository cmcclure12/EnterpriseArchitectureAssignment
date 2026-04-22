using GLMS_ST10435598_POE.Factories;
using GLMS_ST10435598_POE.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Configuration;

namespace TechMove_Tests
{
    public class TechMoveUnitTest
    {
        private readonly CurrencyConversionService _currencyConversionService;
        private readonly IFileService _fileService;
        private readonly IContractFactory _contractFactory;


        public TechMoveUnitTest()
        {
            var mockConfiguration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>())
            .Build();
            var httpClient = new HttpClient();
            _currencyConversionService = new CurrencyConversionService(httpClient, mockConfiguration);
            _fileService = new FileService(null);
            _contractFactory = new ContractFactory();
        }
        [Fact]
        public void TestPerformCalculationValues()
        {
            decimal usdAmount = 25;
            decimal fixedExchangeRate = 16.5m;

            var result = _currencyConversionService.PerformCalculation(usdAmount, fixedExchangeRate);

            var expected = 412.5m;
            Assert.Equal(expected, result);

        }

        [Fact]
        public void TestPerformCalculationErrors()
        {
            decimal usdAmount = -10;
            decimal fixedExchangeRate = 16.5m;

            var exception = Assert.Throws<ArgumentException>(() => _currencyConversionService.PerformCalculation(usdAmount, fixedExchangeRate));
            Assert.Equal("Amount cannot be negative.", exception.Message);
        }

        [Fact]
        public async Task TestFileValidation()
        {

            var stream = new MemoryStream();
            var file = new FormFile(stream, 0, 0, "file", "test.docx");

            var message = await Assert.ThrowsAsync<ArgumentException>(async () => await _fileService.SaveContractFile(file, 1));
            Assert.Equal("Only PDF files are allowed.", message.Message);
        }

        [Fact]
        public async Task TestContractFactory()
        {
            var startDate = new DateOnly(2024, 1, 1);
            var endDate = new DateOnly(2024, 12, 31);
            var contract = _contractFactory.CreateContract(1, startDate, endDate, "Standard", "contract.pdf");

            Assert.Equal(1, contract.ClientId);
            Assert.Equal(startDate, contract.StartDate);
            Assert.Equal(endDate, contract.EndDate);
            Assert.Equal("Standard", contract.ServiceLevel);



        }

        [Fact]
        public async Task TestContractFactoryInvalidServiceLevel()
        {
            var startDate = new DateOnly(2024, 1, 1);
            var endDate = new DateOnly(2024, 12, 31);
            var exception = Assert.Throws<ArgumentException>(() => _contractFactory.CreateContract(1, startDate, endDate, "Gold", "contract.pdf"));
            Assert.Equal("Ensure Service Level is Standard, Premium or Express", exception.Message);
        }
        [Fact]
        public async Task TestContractFactoryInvalidClientId() 
        {
            var startDate = new DateOnly(2024, 1, 1);
            var endDate = new DateOnly(2024, 12, 31);
            var exception = Assert.Throws<ArgumentException>(() => _contractFactory.CreateContract(-1, startDate, endDate, "Standard", "contract.pdf"));
            Assert.Equal("Please enter a valid client ID.", exception.Message);
        }
    }
}
