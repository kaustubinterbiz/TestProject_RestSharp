using GraphQLProductApp.Data;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    public interface IRestBuilder
    {
        IRestBuilder WithBody(object body);
        Task<T?> WithDelete<T>();
        Task<T?> WithGet<T>();
        IRestBuilder WithHeader(string name, string value);
        Task<T?> WithPatch<T>();
        Task<T?> WithPost<T>();
        Task<T?> WithPut<T>();
        IRestBuilder WithQueryParameter(string name, string value);
        IRestBuilder WithRequest(string request);
        IRestBuilder WithUrlSegment(string name, string value);
    }

    public class RestBuilder : IRestBuilder
    {
        private readonly IRestLibrary _restLibrary;

        //Constructor Intialize the IRestLibrary
        public RestBuilder(IRestLibrary restLibrary)
        {
            _restLibrary = restLibrary;
        }

        //RestRequest getter and setter
        private RestRequest restRequest { get; set; } = null!;

        public IRestBuilder WithRequest(string request)
        {
            restRequest = new RestRequest(request);
            return (IRestBuilder)this;
        }

        public IRestBuilder WithHeader(string name, string value)
        {
            restRequest.AddHeader(name, value);
            return (IRestBuilder)this;
        }

        public IRestBuilder WithQueryParameter(string name, string value)
        {
            restRequest.AddQueryParameter(name, value);
            return (IRestBuilder)this;
        }

        public IRestBuilder WithUrlSegment(string name, string value)
        {
            restRequest.AddUrlSegment(name, value);
            return (IRestBuilder)this;
        }

        public IRestBuilder WithBody(object body)
        {
            restRequest.AddJsonBody(body);
            return (IRestBuilder)this;
        }

        public async Task<T?> WithGet<T>()
        {
            return await _restLibrary.Client.GetAsync<T>(restRequest);
        }

        public async Task<T?> WithPost<T>()
        {
            return await _restLibrary.Client.PostAsync<T>(restRequest);
        }

        public async Task<T?> WithPut<T>()
        {
            return await _restLibrary.Client.PutAsync<T>(restRequest);
        }

        public async Task<T?> WithDelete<T>()
        {
            return await _restLibrary.Client.DeleteAsync<T>(restRequest);
        }

        public async Task<T?> WithPatch<T>()
        {
            return await _restLibrary.Client.PatchAsync<T>(restRequest);
        }



    }
}
