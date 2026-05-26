using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    public interface IRestFactory
    {
        RestBuilder Create();
    }

    public class RestFactory : IRestFactory
    {
        private readonly RestBuilder _restBuilder;

        public RestFactory(RestBuilder restBuilder)
        {
            _restBuilder = restBuilder;
        }

        public RestBuilder Create()
        {
            return _restBuilder;
        }

    }
}
