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

            // CI builds once and runs these tests on other machines. The generated *.staticwebassets.runtime.json
            // holds absolute paths of the build machine (e.g. obj/Release/net10.0/compressed/), which don't exist
            // there. Pointing the setting to a non-existing manifest makes ASP.NET Core skip static web assets;
            // no test needs them.
            builder?.UseSetting(WebHostDefaults.StaticWebAssetsKey, System.IO.Path.Combine(System.AppContext.BaseDirectory, "static-web-assets-disabled-for-tests.json"));

            builder?.ConfigureServices(services =>
        {
            // Build the service provider.
            services.BuildServiceProvider();
        });
        }
    }
}