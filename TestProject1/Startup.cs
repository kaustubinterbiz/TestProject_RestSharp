using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace TestProject1
{
    public class Startup
    {
        public void ConfigureService(IServiceCollection services)
        {
            services.AddSingleton<IRestLibrary, RestLibrary>();
        }
    }
}
