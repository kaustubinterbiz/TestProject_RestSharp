using RestSharp;

namespace TestProject1
{
    public interface IRestLibrary
    {
        RestClient Client { get; }
    }

    // Working only for WithoutAuthentication class
    // because BaseUrl is https://localhost:44330/

    public class RestLibrary : IRestLibrary
    {
        public RestClient Client { get; }

        // Constructor
        public RestLibrary()
        {
            var restClientOptions = new RestClientOptions
            {
                BaseUrl = new Uri("https://localhost:44330/"),

                // Ignore SSL certificate validation (for local testing only)
                RemoteCertificateValidationCallback =
                    (sender, certificate, chain, sslPolicyErrors) => true
            };

            Client = new RestClient(restClientOptions);
        }
    }
}