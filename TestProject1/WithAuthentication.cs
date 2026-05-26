using FluentAssertions;
using GraphQLProductApp.Data;
using Newtonsoft.Json.Linq;
using RestSharp;
using TestProject1.Model;
using Xunit;
using Xunit.Abstractions;


namespace TestProject1
{
    public class WithAuthentication(ITestOutputHelper testOutputHelper)
    {
        private readonly ITestOutputHelper testOutputHelper = testOutputHelper;

        private RestResponse? response;
        private Product? response1;

        private readonly string expectedName = "Keyboard";
        private readonly string expectedName1 = "Monitor";

        private int? _productId;

        public RestClientOptions _restClientOptions = new RestClientOptions
        {
            BaseUrl = new Uri("https://localhost:5001/"),
            RemoteCertificateValidationCallback = (sender, certificate, chain, errors) => true,
            //Timeout = TimeSpan.FromMicroseconds(3000) 
        };

        [Fact]
        public async Task GetOpertionTest()
        {
            string token = await GetToken();

            var client = new RestClient(_restClientOptions);

            var request = new RestRequest("/Product/GetProductById/1");

            request.AddHeader("Authorization", $"Bearer {token?.ToString()}");

            response = await client.GetAsync(request);

            response.Should().NotBeNull();
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
            response.IsSuccessful.Should().BeTrue();
            response.Content.Should().Contain("product");

            response1 = await client.GetAsync<Product>(request);

            response1.Should().NotBeNull();
            response1?.Name.Should().Be(expectedName);
            response1?.Price.Should().Be(150);
            response1?.ProductId.Should().Be(1);

            testOutputHelper.WriteLine("Get response from API");
        }

        [Fact]
        public async Task GetQuerySegmentTest()
        {
            string token = await GetToken();

            var client = new RestClient(_restClientOptions);

            var request = new RestRequest("/Product/GetProductById/{id}");

            request.AddUrlSegment("id", 1);

            request.AddHeader("Authorization", $"Bearer {token?.ToString()}");

            response1 = await client.GetAsync<Product>(request);

            response1.Should().NotBeNull();
            response1?.Name.Should().Be(expectedName);
            response1?.Price.Should().Be(150);
            response1?.ProductId.Should().Be(1);

            testOutputHelper.WriteLine("Get response from API");
        }

        [Fact]
        public async Task GetQueryParameterTest()
        {
            string token = await GetToken();

            var client = new RestClient(_restClientOptions);

            var request = new RestRequest("/Product/GetProductByIdAndName/");

            request.AddQueryParameter("id", 2);
            request.AddQueryParameter("name", "Monitor");

            request.AddHeader("Authorization", $"Bearer {token?.ToString()}");

            response1 = await client.GetAsync<Product>(request);

            response1.Should().NotBeNull();
            response1?.Name.Should().Be(expectedName1);
            response1?.ProductId.Should().Be(2);

            testOutputHelper.WriteLine("Get response from API");
        }

        [Fact]
        public async Task PostOpertionTest()
        {
            string token = await GetToken();

            var client = new RestClient(_restClientOptions);

            var request = new RestRequest("/Product/Create/", Method.Post);

            request.AddHeader("Authorization", $"Bearer {token?.ToString()}");

            string productName = "Tableplatform";

            request.AddJsonBody(new Product
            {
                Name = productName,
                Description = "Plaing Table Tennis",
                Price = 250,
                ProductType = ProductType.PERIPHARALS
            });

            response1 = await client.PostAsync<Product>(request);

            response1.Should().NotBeNull();
            response1?.Name.Should().Be(productName);

            _productId = response1?.ProductId;

            testOutputHelper.WriteLine("Product created successfully");
        }

        [Fact]
        public async Task FileUploadTest()
        {
            string token = await GetToken();

            var client = new RestClient(_restClientOptions);

            var request = new RestRequest("Product", Method.Post);

            request.AddHeader("Authorization", $"Bearer {token?.ToString()}");

            request.AddFile(
                "myFile",
                @"C:\Users\IBZ\Documents\test file.txt",
                "application/octet-stream"
            );

            response = await client.ExecuteAsync(request);

            response.Should().NotBeNull();
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
        }

        [Fact]
        public async Task Login_Should_Return_Token()
        {
            string token = await GetToken();

            token.Should().NotBeNullOrEmpty();

            testOutputHelper.WriteLine($"Token: {token}");
        }

        // Helper Method
        private async Task<string> GetToken()
        {
            var client = new RestClient(_restClientOptions);

            var request = new RestRequest("api/Authenticate/Login", Method.Post);

            request.AddJsonBody(new LoginModel
            {
                UserName = "KK",
                Password = "123456"
            });

            var response = await client.PostAsync(request);

            response.Should().NotBeNull();
            response.Content.Should().NotBeNullOrEmpty();

            var jsonResponse = JObject.Parse(response.Content!);

            return jsonResponse["token"]?.ToString() ?? string.Empty;
        }
    }
}