using GraphQLProductApp.Data;
using RestSharp;
using FluentAssertions;
using System;
using System.Text;
using System.Threading.Tasks;
using Xunit; // Added missing import so Visual Studio Enterprise discovers [Fact]
using GraphQLProductApp.Controllers;
using Newtonsoft.Json.Linq;
 
namespace TestProject1
{
    public class Authentication    
    {
        private RestClientOptions _restClientOptions;
 
        public Authentication()
        {
            // Centralized setup for reusability across all test methods
            _restClientOptions = new RestClientOptions            
            {
                BaseUrl = new Uri("https://localhost:5001/"),
                RemoteCertificateValidationCallback = (sender, certificate, chain, errors) => true            
            };
        }
 
        [Fact]
        public async Task GetAuthenticationTest()
        {
            // 1. Initialize client using the shared configuration options
            var client = new RestClient(_restClientOptions);
 
            // 2. FIX: Explicitly set the HTTP Method directly inside the RestRequest constructor
            var request = new RestRequest("api/Authenticate/Login", Method.Post);
            
            // 3. Attach payload
            request.AddJsonBody(new LoginModel            
            {
                UserName = "KK",
                Password = "123456"            
            });
 
            try            
            {
                // 4. FIX: Await the execution single-line cleanly without secondary .Result calls
                var response = await client.ExecuteAsync(request);
                
                // 5. Assertions using FluentAssertions to assist debugging failures
                response.IsSuccessful.Should().BeTrue($"because login should succeed, but returned status code {response.StatusCode} and content: {response.Content}");
                response.Content.Should().NotBeNullOrEmpty();
 
                // 6. Parse and read the actual dynamic token returned from your working controller logic
                var jsonResponse = JObject.Parse(response.Content!);
               // var value = JObject.Parse(response)["token"];
                string token = jsonResponse["token"]?.ToString() ?? jsonResponse["Token"]?.ToString()!;
                
                token.Should().NotBeNullOrEmpty("because the API should return a valid JWT token string");
            }
            catch (Exception ex)            
            {
                Assert.Fail($"Test exception intercepted: {ex.Message}");
            }
        }
    }
}