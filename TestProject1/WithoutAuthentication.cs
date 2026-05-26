using FluentAssertions;
using GraphQLProductApp.Data;
using RestSharp;
using TestProject1.Model;
using Xunit;

namespace TestProject1
{
    public class WithoutAuthentication
    {
        private readonly IRestBuilder? _restBuilder;
        private readonly IRestFactory _restFactory;
        private readonly RestClient client;

        private RestResponse? response;
        private Product? response1;

        private readonly string expectedName = "Keyboard";
        private readonly string expectedName1 = "Monitor";

        private int? _productId;

        // Constructor
        public WithoutAuthentication()
        {
            IRestLibrary _restLibrary = new RestLibrary();

            client = _restLibrary.Client;

           // _restFactory = new RestFactory(_restLibrary);

            _restBuilder = _restFactory.Create();
        }

        [Fact]
        public async Task GetOpertionTest()
        {
            var request = new RestRequest("/Product/GetProductById/1");

            try
            {
                response = await client.GetAsync(request);

                response.Should().NotBeNull();

                response!.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
                response.Content.Should().Contain("product");
                response.IsSuccessful.Should().BeTrue();
                response.IsSuccessStatusCode.Should().BeTrue();

                Console.WriteLine("Get response from API");

                response1 = await client.GetAsync<Product>(request);

                response1.Should().NotBeNull();

                response1!.Name.Should().Be(expectedName);
                response1.Price.Should().Be(150);
                response1.ProductId.Should().Be(1);
                response1.Name.Should().NotBeEmpty();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error happened: " + ex.Message);

                response.Should().BeNull();

                Assert.Fail("Request failed: " + ex.Message);
            }
        }

        [Fact]
        public async Task GetQuerySegmentTest()
        {
            var request = new RestRequest("/Product/GetProductById/{id}");

            request.AddUrlSegment("id", 1);

            try
            {
                response1 = await client.GetAsync<Product>(request);

                response1.Should().NotBeNull();

                response1!.Name.Should().Be(expectedName);
                response1.Price.Should().Be(150);
                response1.ProductId.Should().Be(1);
                response1.Name.Should().NotBeEmpty();
            }
            catch (Exception ex)
            {
                response.Should().BeNull();

                if (ex.Message.Contains("Unauthorized"))
                {
                    Console.WriteLine("Error happened: " + ex.Message);

                    Assert.Fail("Request is Unauthorized");
                }
                else
                {
                    Console.WriteLine("Error happened: " + ex.Message);

                    Console.WriteLine(
                        "Actual value: " + response1?.Name +
                        " Expected value: " + expectedName);

                    Assert.Fail(
                        "Actual value: " + response1?.Name +
                        " Expected value: " + expectedName +
                        " not matched");
                }
            }

            Console.WriteLine("Get response from API");
        }

        [Fact]
        public async Task GetQueryParameterTest()
        {
            var request = new RestRequest("/Product/GetProductByIdAndName/");

            request.AddQueryParameter("id", 2);
            request.AddQueryParameter("name", "Monitor");

            try
            {
                response1 = await client.GetAsync<Product>(request);

                response1.Should().NotBeNull();

                response1!.Name.Should().Be(expectedName1);
                response1.Price.Should().BeGreaterThan(0);
                response1.ProductId.Should().Be(2);
                response1.Name.Should().NotBeEmpty();
            }
            catch (Exception ex)
            {
                response.Should().BeNull();

                if (ex.Message.Contains("Unauthorized"))
                {
                    Console.WriteLine("Error happened: " + ex.Message);

                    Assert.Fail("Request is Unauthorized");
                }
                else
                {
                    Console.WriteLine("Error happened: " + ex.Message);

                    Console.WriteLine(
                        "Actual value: " + response1?.Name +
                        " Expected value: " + expectedName1);

                    Assert.Fail(
                        "Actual value: " + response1?.Name +
                        " Expected value: " + expectedName1 +
                        " not matched");
                }
            }

            Console.WriteLine("Get response from API");
        }

        [Fact]
        public async Task PostOpertionTest()
        {
            var request = new RestRequest("/Product/Create/");

            string name = "Tableplatform";

            request.AddJsonBody(new Product
            {
                Name = name,
                Description = "Playing Table Tennis",
                Price = 250,
                ProductType = ProductType.PERIPHARALS
            });

            try
            {
                response1 = await client.PostAsync<Product>(request);

                response1.Should().NotBeNull();

                response1!.Name.Should().Be(name);

                _productId = response1.ProductId;

                _productId.Should().NotBeNull();
            }
            catch (Exception ex)
            {
                response1.Should().BeNull();

                if (ex.Message.Contains("Unauthorized"))
                {
                    Console.WriteLine("Error happened: " + ex.Message);

                    Assert.Fail("Request is Unauthorized");
                }
                else
                {
                    Console.WriteLine("Error happened: " + ex.Message);

                    Console.WriteLine(
                        "Actual value: " + name +
                        " Expected value: " + response1?.Name);

                    Assert.Fail(
                        "Actual Name: " + name +
                        " Expected Name: " + response1?.Name +
                        " Actual ProductId: " + _productId +
                        " Expected ProductId: " + response1?.ProductId);
                }
            }

            Console.WriteLine("Post response from API");
        }

        [Fact]
        public async Task FileUploadTest()
        {
            var request = new RestRequest("Product", Method.Post);

            request.AddFile(
                "myFile",
                @"C:\Users\IBZ\Documents\test file.txt",
                "application/octet-stream");

            response = await client.ExecuteAsync(request);

            response.Should().NotBeNull();

            response!.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
        }

        // Builder Pattern Test
        [Fact]
        public async Task TestGet()
        {
            try
            {
                response1 = await _restBuilder
                    .WithRequest("/Product/GetProductById/1")
                    .WithGet<Product>();

                response1.Should().NotBeNull();

                response1!.Name.Should().Be(expectedName);
                response1.Price.Should().Be(150);
                response1.ProductId.Should().Be(1);
                response1.Name.Should().NotBeEmpty();

                Console.WriteLine("Get response from API");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error happened: " + ex.Message);

                Assert.Fail("Request failed: " + ex.Message);
            }
        }
    }
}