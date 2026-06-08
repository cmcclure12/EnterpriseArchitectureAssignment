using GLMS_Backend.DTO_s;
using GLMS_Backend.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
namespace TechMove_Tests
{
    //reference: https://blog.stackademic.com/integration-testing-in-net-api-a-step-by-step-guide-de37bf3abd6f
    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _httpClient;
        private readonly WebApplicationFactory<Program> _factory;

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _httpClient = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Creating a testing authentication handler
                    services.AddAuthentication("Test")
                        .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                            "Test", options => { });
                });
            }).CreateClient();
        }

        //Contract Controller Tests//
        [Fact]
        //testing if getting contracts returns ok
        public async Task GetContractsOk()
        {
            var response = await _httpClient.GetAsync("api/Contract/GetContracts");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        //checking if contracts return any values so not a null
        [Fact]
        public async Task GetContractsNonNull()
        {
            var response = await _httpClient.GetAsync("api/Contract/GetContracts");
            var content = await response.Content.ReadFromJsonAsync<List<ContractDto>>();
            Assert.NotNull(content);
        }
        //checking if a found active contract returns 200 ok
        [Fact]
        public async Task GetActiveContractsOk()
        {
            var response = await _httpClient.GetAsync("api/Contract/GetActiveContracts");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        //checking if 404 is returned
        [Fact]
        public async Task GetContractById404()
        {
            var response = await _httpClient.GetAsync("api/Contract/1000000");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        //checking if nocontent is correctly returned when status is updated
        [Fact]
        public async Task UpdateContractStatusNoContent()
        {
            // getting contracts first
            var getResponse = await _httpClient.GetAsync("api/Contract/GetContracts");
            var contracts = await getResponse.Content.ReadFromJsonAsync<List<ContractDto>>();

            if (contracts != null && contracts.Any())
            {
                //changing contract statyus of first one to active
                var contract = contracts.First();
                var statusUpdate = new ContractDto { Status = "Active" };
                var editResponse = await _httpClient.PatchAsJsonAsync($"api/Contract/{contract.Id}/status", statusUpdate);
                Assert.Equal(HttpStatusCode.NoContent, editResponse.StatusCode);
            }
        }

        //Service Request Tests
        
        [Fact]
        public async Task GetServiceRequestsOk()
        {
            var response = await _httpClient.GetAsync("api/ServiceRequest/GetServiceRequests");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetServiceRequestsNonNull()
        {
            var response = await _httpClient.GetAsync("api/ServiceRequest/GetServiceRequests");
            var content = await response.Content.ReadFromJsonAsync<List<ServiceRequestDto>>();
            Assert.NotNull(content);
        }

        [Fact]
        public async Task GetServiceRequestById404()
        {
            var response = await _httpClient.GetAsync("api/ServiceRequest/100000");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        //Client Tests
        [Fact]
        public async Task GetClientsOk()
        {
            var response = await _httpClient.GetAsync("api/Client/GetAllClients");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetClientsNonNull()
        {
            var response = await _httpClient.GetAsync("api/Client/GetAllClients");
            var content = await response.Content.ReadFromJsonAsync<List<ClientDto>>();
            Assert.NotNull(content);
        }

        [Fact]
        public async Task GetClientById404()
        {
            var response = await _httpClient.GetAsync("api/Client/10000");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateReadReturnClient()
        {
            // creating the new client and checking correct status code was returned
            var newClient = new ClientDto
            {
                FirstName = "Steven",
                LastName = "Gerrard",
                PhoneNumber = "233212123",
                Email = "sgerrard@email.com",
                Region = "Merseyside"
            };

            var createResponse = await _httpClient.PostAsJsonAsync("api/Client", newClient);
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            // reading and returning the new client
            var getResponse = await _httpClient.GetAsync("api/Client/GetAllClients");
            var clients = await getResponse.Content.ReadFromJsonAsync<List<ClientDto>>();

            Assert.NotNull(clients);
            Assert.Contains(clients, c => c.Email == "sgerrard@email.com");
        }
    }
}
