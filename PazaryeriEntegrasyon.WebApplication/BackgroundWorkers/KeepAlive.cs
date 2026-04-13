using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using PazaryeriEntegrasyon.WebApplication.Data.Settings;
using PazaryeriEntegrasyon.WebApplication.Util.Loggers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.BackgroundWorkers
{   //todo log

    public class KeepAlive : BackgroundService
    {
        private readonly ApplicationURL applicationURL;
        private Timer _timer;
        private FileLogger _logger;

        public KeepAlive(IOptions<ApplicationURL> settings)
        {

            applicationURL = settings.Value;
            _logger = new FileLogger("keepAlive");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _timer = new Timer( async o => await HeartBeat(),
                null,
                TimeSpan.Zero,
                TimeSpan.FromSeconds(15));

        }

        private async Task HeartBeat()
        {
            _logger.Info("HeartBeat ping ");
            HttpContextAccessor httpContextAccessor = new HttpContextAccessor();
            await Task.Run(() =>
            {
                try
                {
                    HttpWebRequest request = WebRequest.Create(new Uri(applicationURL.BaseURL)) as HttpWebRequest;
                    using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                    {
                        if (response.StatusCode == HttpStatusCode.OK)
                            Debug.WriteLine("başarılı :" + DateTime.Now);
                        else
                            Debug.WriteLine("keep alive error: " + response.StatusCode);

                        response.Dispose();
                    }
                }
                catch (Exception e)
                {
                    Debug.WriteLine("Error: " + e.Message);
                }
            });
        }
    }
}
