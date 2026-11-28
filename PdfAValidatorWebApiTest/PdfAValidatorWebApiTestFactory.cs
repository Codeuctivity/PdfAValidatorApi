using System;
using System.IO;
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

            // WebApplicationFactory takes the content root from MvcTestingAppManifest.json, which holds an absolute path
            // of the machine that built the tests. CI builds once and runs the tests elsewhere, so resolve it from the
            // checkout the tests run in instead.
            builder?.UseContentRoot(FindWebApiContentRoot());

            builder?.ConfigureServices(services =>
        {
            // Build the service provider.
            services.BuildServiceProvider();
        });
        }

        private static string FindWebApiContentRoot()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "PdfAValidator.sln")))
            {
                directory = directory.Parent;
            }

            if (directory == null)
            {
                throw new DirectoryNotFoundException($"PdfAValidator.sln not found in {AppContext.BaseDirectory} or any parent directory.");
            }

            return Path.Combine(directory.FullName, "PdfAValidatorWebApi");
        }
    }
}
