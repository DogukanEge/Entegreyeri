using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PazaryeriEntegrasyon.WebApplication.Data;

[assembly: HostingStartup(typeof(PazaryeriEntegrasyon.WebApplication.Areas.Identity.IdentityHostingStartup))]
namespace PazaryeriEntegrasyon.WebApplication.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) => {
            });
        }
    }
}