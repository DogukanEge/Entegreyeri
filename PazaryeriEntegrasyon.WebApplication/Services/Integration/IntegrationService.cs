using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada;
using PazaryeriEntegrasyon.WebApplication.Services.Korgun;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Integration
{
    public class IntegrationService : IIntegrationService
    {
        #region Fields
        private readonly ITrendyolIntegrationService _trendyolIntegrationService;
        private readonly IHepsiburadaIntegrationService _hepsiburadaIntegrationService;
        private readonly IKorgunIntegrationService _korgunIntegrationService;
        private readonly IIntegrationInfoService _integrationInfoService;
        private readonly IConfigurationService<KorgunConfiguration> _korgunConfigurationService;
        private readonly IActiveMarketplaceService _activeMarketplaceService;
        #endregion

        #region Properties
        private readonly KorgunConfiguration korgunConfig;
        private bool HepsiburadaActive = false;
        private bool TrendyolActive = false;
        #endregion

        #region Ctor
        public IntegrationService(ITrendyolIntegrationService trendyolIntegrationService,
                                  IHepsiburadaIntegrationService hepsiburadaIntegrationService,
                                  IKorgunIntegrationService korgunIntegrationService,
                                  IIntegrationInfoService integrationInfoSerivce,
                                  IConfigurationService<KorgunConfiguration> korgunConfigurationService,
                                  IActiveMarketplaceService activeMarketplaceService)
        {
            _trendyolIntegrationService = trendyolIntegrationService;
            _hepsiburadaIntegrationService = hepsiburadaIntegrationService;
            _korgunIntegrationService = korgunIntegrationService;
            _integrationInfoService = integrationInfoSerivce;
            _korgunConfigurationService = korgunConfigurationService;
            _activeMarketplaceService = activeMarketplaceService;

            HepsiburadaActive = activeMarketplaceService.HepsiburadaActive();
            TrendyolActive = activeMarketplaceService.TrendyolActive();

            korgunConfig = _korgunConfigurationService.GetConfigration();
        }
        #endregion

        #region Private
        private bool IntegrationActive()
        {
            if (korgunConfig == null)
                return false;

            return korgunConfig.StartIntegration;
        }
        #endregion

        #region Start
        public void Start()
        {
            var sw = new Stopwatch();
            sw.Start();
            var startDate = DateTime.Now;

            if (!IntegrationActive())
            {
                sw.Stop();
                _integrationInfoService.Insert(new IntegrationInfo()
                {
                    AdminComment = "Korgün konfigürasyonu bulunamadı. Entegrasyon çalışmayacak!",
                    CompletedWihoutExceptions = true,
                    EndDate = DateTime.Now,
                    StartDate = startDate,
                    IntegrationType = (int)IntegrationType.CORE_MARKETPLACE,
                    RunTimeSpan = sw.Elapsed,
                });
                return;
            }

            if (korgunConfig.KGWSVersion == 0)
            {
                _integrationInfoService.Insert(new IntegrationInfo()
                {
                    AdminComment = "Korgün web servis versiyonu seçili değil. Entegrasyon çalışmayacak!",
                    CompletedWihoutExceptions = true,
                    EndDate = DateTime.Now,
                    StartDate = startDate,
                    IntegrationType = (int)IntegrationType.CORE_MARKETPLACE,
                    RunTimeSpan = sw.Elapsed,
                });
                return;
            }

            var integrationInfo = new IntegrationInfo()
            {
                StartDate = startDate,
                IntegrationType = (int)IntegrationType.CORE_MARKETPLACE,
            };

            List<RunTimeInfo> runTimeInfos = new List<RunTimeInfo>();
            try
            {

                //Önceki requestlerin durumlarını kontrol et
                if (HepsiburadaActive)
                {
                    //runTimeInfos.Add(_hepsiburadaIntegrationService.CheckProductCreateResults());
                    //runTimeInfos.Add(_hepsiburadaIntegrationService.CheckProductUpdateResults());
                    //runTimeInfos.Add(_hepsiburadaIntegrationService.CheckProductStatusesForActivating());
                }
                if (TrendyolActive)
                {
                    //runTimeInfos.Add(_trendyolIntegrationService.CheckProductCreateRequestForTrendyol());
                    //runTimeInfos.Add(_trendyolIntegrationService.CheckUpdateRequestForTrendyol());
                }

                //siparişleri içeri aktar
                if (TrendyolActive)
                {
                    runTimeInfos.Add(_trendyolIntegrationService.GetOrdersFromTrendyol());

                }
                if (HepsiburadaActive)
                {
                    runTimeInfos.Add(_hepsiburadaIntegrationService.GetOrders());
                }

                //siparişleri muhasebeye aktar
                runTimeInfos.Add(_korgunIntegrationService.ProcessOrders());

                //ürün stok vs. güncellemelerini kontrol et
                runTimeInfos.Add(_korgunIntegrationService.FetchAndProcessProductUpdates(out RunTimeInfo processForQueueRunTimeInfo));
                runTimeInfos.Add(processForQueueRunTimeInfo);

                //güncellemeleri ve ürün açmaları pazaryerlerinde gerçekleştir
                if (TrendyolActive)
                {
                    runTimeInfos.Add(_trendyolIntegrationService.UpdatePriceOrStockForTrendyol());
                    runTimeInfos.Add(_trendyolIntegrationService.CheckNewProductsForTrendyol());
                }
                if (HepsiburadaActive)
                {
                    runTimeInfos.Add(_hepsiburadaIntegrationService.ProcessProductUpdates());
                    runTimeInfos.Add(_hepsiburadaIntegrationService.PublishProducts());
                }
            }
            catch (Exception ex)
            {
                sw.Stop();
                integrationInfo.CompletedWihoutExceptions = false;
                integrationInfo.AdminComment = "Beklenmeyen bir hata oluştu. Entegrasyon kesildi.";
                integrationInfo.RunTimeSpan = sw.Elapsed;
                integrationInfo.StartDate = startDate;
                integrationInfo.EndDate = DateTime.Now;
                integrationInfo.ErrorMsg = ex.Message;
                integrationInfo.ErrorStackTrace = ex.StackTrace;
                integrationInfo.CompletedWithoutErrors = false;

                if (runTimeInfos.Count > 0)
                    integrationInfo.RunTimeInfos = runTimeInfos;

                _integrationInfoService.Insert(integrationInfo);
                return;
            }



            var adminMsg = "Entegrasyon tamamlandı.";
            var finishedWithOutErrors = true;

            if (runTimeInfos.Select(o => o.FinishedWithoutExceptions).Contains(false))
            {
                finishedWithOutErrors = false;
                adminMsg = "Entegrasyon hatalarla tamamlandı. Detayları kontrol edin";
            }

            sw.Stop();

            integrationInfo.CompletedWihoutExceptions = true;
            integrationInfo.AdminComment = adminMsg;
            integrationInfo.RunTimeSpan = sw.Elapsed;
            integrationInfo.StartDate = startDate;
            integrationInfo.EndDate = DateTime.Now;
            integrationInfo.RunTimeInfos = runTimeInfos;
            integrationInfo.CompletedWithoutErrors = finishedWithOutErrors;

            _integrationInfoService.Insert(integrationInfo);
        }

        #endregion
    }
}
