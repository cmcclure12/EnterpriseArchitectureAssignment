using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace GLMS_ST10435598_POE.Services
{
    public class CurrencyConversionService
    {
        private readonly HttpClient _httpClient;
        private readonly string _currencyApi;

        public CurrencyConversionService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _currencyApi = configuration["CurrencyApi:UsdToZarKey"];
        }
        // Reference: https://www.newtonsoft.com/json/help/html/SerializingJSONFragments.htm
        // Getting the conversion rate from the api and returning it as a decimal
        public async Task<decimal> GetUsdtoZar()
        {
            try
            {
                var response = await _httpClient.GetAsync(_currencyApi);
                if(!response.IsSuccessStatusCode)
                {
                    throw new Exception($"API request failed with status code: {response.StatusCode}");
                }
                //reading the json reponse as a string and parsing it to a JObject
                string apiAsString = await response.Content.ReadAsStringAsync();
                JObject jsonResponse = JObject.Parse(apiAsString);
                //IList<ApiJson> results = new List<ApiJson>();
                ApiJson results = jsonResponse.ToObject<ApiJson>();
                if(results == null)
                {
                    throw new Exception("Failed to parse API response.");
                }
                return results.ConversionRate;

            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching conversion rate: " + ex.Message);
            }
            
        }
        //Performing the calculation to convert USD to ZAR and rounding it to 2 decimal places
        public decimal PerformCalculation(decimal usdAmount, decimal conversionRate) 
        {
            if (usdAmount < 0)
            {
                throw new ArgumentException("Amount cannot be negative.");
            }
            var zarAmount = usdAmount * conversionRate;
            zarAmount = Math.Round(zarAmount, 2);
            return zarAmount;
        }

        public async Task<decimal> ConvertUsdToZar(decimal usdAmount) 
        {
            //if (usdAmount < 0) 
            //{
            //    throw new ArgumentException("Amount cannot be negative.");
            //}
            //var conversionRate = await GetUsdtoZar();
            //var zarAmount = usdAmount * conversionRate;
            //zarAmount = Math.Round(zarAmount, 2);
            //return zarAmount;
            var conversionRate = await GetUsdtoZar();
            return PerformCalculation(usdAmount, conversionRate);
        }

        //Mapping the json response from the api to a class
        public class ApiJson 
        {
            [JsonProperty("result")]
            public string Result { get; set; }
            [JsonProperty("base_code")]
            public string BaseCode { get; set; }
            [JsonProperty("target_code")]
            public string TargetCode { get; set; }
            [JsonProperty("conversion_rate")]
            public decimal ConversionRate { get; set; }
        }
    }
}
