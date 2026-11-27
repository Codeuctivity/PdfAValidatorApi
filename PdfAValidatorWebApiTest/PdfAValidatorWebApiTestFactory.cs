using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CodeuctivityWebApiTest
{
    public class PdfAValidatorWebApiTestFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // see https://docs.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-3.1 for things you could place here

            // CI builds once and runs these tests on other machines. In the Development environment ASP.NET Core
            // loads *.staticwebassets.runtime.json, which holds absolute paths of the build machine (e.g.
            // obj/Release/net10.0/compressed/) that don't exist there. No test needs static web assets or
            // Development-only behaviour, so run the test host in its own environment.
            builder?.UseEnvironment("Testing");

            builder?.ConfigureServices(services =>
        {
            // Build the service provider.
            services.BuildServiceProvider();
        });
        }
    }
}