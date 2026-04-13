using Korgun.Common.Enums;
using Korgun.Common.Exceptions;
using Korgun.Connected_Services.Base;
using Korgun.Model;
using Korgun.V1;
using Korgun.V1.Mapper;
using KorgunWSV1;
using KorgunWSV2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Korgun
{
    public class KorgunEntegrasyon : IKorgunEntegrasyon
    {
        #region Fields
        private readonly KorgunWebServisSoapClientV1 korgunClientv1;
        private readonly KorgunWebServisSoapClientV2 korgunClientv2;
        private readonly WSVersion activeVersion;
        private readonly string WSUrl;
        #endregion Fields

        #region Ctor
        public KorgunEntegrasyon(string WSUrl)
        {
            this.WSUrl = WSUrl;
            korgunClientv1 = new KorgunWebServisSoapClientV1(KorgunWebServisSoapClientV1.EndpointConfiguration.KorgunWebServisSoap12, WSUrl);
            korgunClientv1.InnerChannel.OperationTimeout = new TimeSpan(0, 10, 0);
            activeVersion = WSVersion.V1;
        }

        public KorgunEntegrasyon(string WSUrl, WSVersion version)
        {
            this.WSUrl = WSUrl;
            if (version == WSVersion.V1)
            {
                korgunClientv1 = new KorgunWebServisSoapClientV1(KorgunWebServisSoapClientV1.EndpointConfiguration.KorgunWebServisSoap12, WSUrl);
                korgunClientv1.InnerChannel.OperationTimeout = new TimeSpan(0, 10, 0);

            }
            else if (version == WSVersion.V2)
            {
                korgunClientv2 = new KorgunWebServisSoapClientV2(KorgunWebServisSoapClientV2.EndpointConfiguration.KorgunWebServisSoap12, WSUrl);
                korgunClientv2.InnerChannel.OperationTimeout = new TimeSpan(0, 10, 0);
            }
            else
                throw new Exception("Unknown korgun web service version");

            activeVersion = version;
        }

        #endregion Ctor

        #region Private Helpers
        
        private object GetActiveClient()
        {
            if (activeVersion == WSVersion.V1)
                return korgunClientv1;
            else if (activeVersion == WSVersion.V2)
                return korgunClientv2;

            throw new Exception("Unsupported web service version");
        }

        private static Exception UnwrapInvocationException(Exception ex)
        {
            while (ex is TargetInvocationException && ex.InnerException != null)
            {
                ex = ex.InnerException;
            }

            return ex;
        }

        private static string BuildExceptionMessage(Exception ex)
        {
            List<string> messages = new List<string>();

            while (ex != null)
            {
                if (!string.IsNullOrWhiteSpace(ex.Message) && !messages.Contains(ex.Message))
                {
                    messages.Add(ex.Message);
                }

                ex = ex.InnerException;
            }

            return string.Join(" --> ", messages);
        }

        private ArrayOfXElement BaseKorgunMethod(string nethodName, object korgunObject)
        {
            object client = GetActiveClient();
            MethodInfo mi = client.GetType().GetMethod(nethodName);

            if (mi == null)
                throw new Exception($"{nethodName}' e ait bilgiler alınamadı");

            List<object> paramList = new List<object>();

            foreach (ParameterInfo parameterInfo in mi.GetParameters())
            {
                if (korgunObject.GetType().GetProperty(parameterInfo.Name)?.GetValue(korgunObject) != null)
                {
                    paramList.Add(korgunObject.GetType().GetProperty(parameterInfo.Name).GetValue(korgunObject));
                }
                else
                {
                    paramList.Add("");
                }
            }

            try
            {
                return mi.Invoke(client, paramList.ToArray()) as ArrayOfXElement;
            }
            catch(Exception ex)
            {
                Exception rootException = UnwrapInvocationException(ex);
                string detailMessage = BuildExceptionMessage(rootException);
                throw new KorgunClientException($"Error occured while calling -> {nethodName}. WSUrl: {WSUrl}. Version: {activeVersion}. Detail: {detailMessage}", rootException);
            }
        }

        private ArrayOfXElement BaseKorgunMethod(string nethodName, Dictionary<string, object> parameterAndValues)
        {
            object client = GetActiveClient();
            MethodInfo mi = client.GetType().GetMethod(nethodName);

            if (mi == null)
                throw new Exception($"{nethodName}' e ait bilgiler alınamadı");

            parameterAndValues = parameterAndValues ?? new Dictionary<string, object>();
            List<object> paramList = new List<object>();

            foreach (ParameterInfo parameterInfo in mi.GetParameters())
            {
                if (!parameterAndValues.ContainsKey(parameterInfo.Name))
                {
                    paramList.Add("");
                }
                else
                {
                    if (parameterAndValues[parameterInfo.Name] != null)
                    {
                        paramList.Add(parameterAndValues[parameterInfo.Name]);
                    }
                    else
                    {
                        paramList.Add("");
                    }
                }
            }

            try
            {
                return mi.Invoke(client, paramList.ToArray()) as ArrayOfXElement;
            }
            catch(Exception ex)
            {
                Exception rootException = UnwrapInvocationException(ex);
                string detailMessage = BuildExceptionMessage(rootException);
                throw new KorgunClientException($"Error occured while calling -> {nethodName}. WSUrl: {WSUrl}. Version: {activeVersion}. Detail: {detailMessage}", rootException);
            }
        }

        //Resmi indirip byte array olarak döndürür.
        private void GetPictureInBytes(KorgunProductPicture pictureModel, string basePictureFolder)
        {

            using (var webClient = new WebClient())
            {
                List<string> imgSplit = pictureModel.PictureURL.Split('\\').ToList();
                int index = imgSplit.IndexOf(basePictureFolder);
                string url = WSUrl.Replace("/KorgunWebService.asmx", "") + "/" + string.Join("/", imgSplit.Skip(index).Take(imgSplit.Count() - index).ToList());

                pictureModel.Picture = webClient.DownloadData(new Uri(url));
            }
        }

        //ArrayOfXElement olarak gönderilen veriyi dataset olarak döndürür.
        private DataSet XElementToDataSet(ArrayOfXElement response)
        {
            DataSet dataSet = new DataSet();
            dataSet.ReadXmlSchema(new System.IO.StringReader(response.Nodes.First().ToString()));
            dataSet.ReadXml(new System.IO.StringReader(response.Nodes.Skip(1).First().ToString()), XmlReadMode.DiffGram);
            return dataSet;
        }


        #endregion Private Helpers

        #region Korgun Methods


        #region Get Info

        public bool IsWSLicensed()
        {
            return korgunClientv1.CheckLicense().Contains("lisanslı");
        }

        public KorgunMusteri GetMusteriKart(long? tcKimlikNo = null, string musteriKod = null)
        {
            Dictionary<string, object> paramAndValues = new Dictionary<string, object>();

            if (tcKimlikNo != null)
            {
                paramAndValues.Add("TC", tcKimlikNo.ToString());
            }
            else
            {
                paramAndValues.Add("TC", "");
            }


            if (string.IsNullOrWhiteSpace(musteriKod))
            {
                paramAndValues.Add("MKod", musteriKod);
            }
            else
            {
                paramAndValues.Add("MKod", "");
            }


            DataSet response = XElementToDataSet(BaseKorgunMethod("GetMusteriKart", paramAndValues));

            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunMusteriMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            return mapper.Map<List<DataRow>, KorgunMusteri>(response.Tables[0].Rows.OfType<DataRow>().ToList());
        }


        public List<KorgunProductPicture> GetStokResim(string skod, string basePictureFolder)
        {
            Dictionary<string, object> paramAndValues = new Dictionary<string, object>();

            if (skod != null)
            {
                paramAndValues.Add("skod", skod);
            }
            else
            {
                paramAndValues.Add("skod", "");
            }

            DataSet response = XElementToDataSet(BaseKorgunMethod("GetStokResim", paramAndValues));
            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunProductPictureMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            List<KorgunProductPicture> korgunProductPictureModels = mapper.Map<List<DataRow>, List<KorgunProductPicture>>(response.Tables[0].Rows.OfType<DataRow>().ToList());

            foreach (KorgunProductPicture korgunProductPictureModel in korgunProductPictureModels)
            {
                GetPictureInBytes(korgunProductPictureModel, basePictureFolder);
            }

            return korgunProductPictureModels;
        }

        public List<KorgunProductPicture> GetStokResim(string skod)
        {
            Dictionary<string, object> paramAndValues = new Dictionary<string, object>();

            if (skod != null)
            {
                paramAndValues.Add("skod", skod);
            }
            else
            {
                paramAndValues.Add("skod", "");
            }

            DataSet response = XElementToDataSet(BaseKorgunMethod("GetStokResim", paramAndValues));
            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunProductPictureMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            List<KorgunProductPicture> korgunProductPictureModels = mapper.Map<List<DataRow>, List<KorgunProductPicture>>(response.Tables[0].Rows.OfType<DataRow>().ToList());

            return korgunProductPictureModels;
        }


        public List<KorgunProductPicture> GetStokResim()
        {
            Dictionary<string, object> paramAndValues = new Dictionary<string, object>();

            DataSet response = XElementToDataSet(BaseKorgunMethod("GetStokResim", paramAndValues));
            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunProductPictureMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            List<KorgunProductPicture> korgunProductPictureModels = mapper.Map<List<DataRow>, List<KorgunProductPicture>>(response.Tables[0].Rows.OfType<DataRow>().ToList());

            return korgunProductPictureModels;
        }


        public List<KorgunProduct> GetProducts(GetKorgunProductRequest searchParams)
        {
            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("GetWeb_Full_info_Stk_in_MevDet", searchParams));

            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunProductModelMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            return mapper.Map<List<DataRow>, List<KorgunProduct>>(dataSet.Tables[0].Rows.OfType<DataRow>().ToList());
        }

        public List<KorgunProduct> GetProducts()
        {
            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("GetWeb_Full_info_Stk_in_MevDet", null));

            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunProductModelMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            return mapper.Map<List<DataRow>, List<KorgunProduct>>(dataSet.Tables[0].Rows.OfType<DataRow>().ToList());
        }

        public List<UreticiMarka> GetUreticiMarka()
        {
            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("getURTMarka", null));

            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunUreticiMarkaMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            return mapper.Map<List<DataRow>, List<UreticiMarka>>(dataSet.Tables[0].Rows.OfType<DataRow>().ToList());
        }

        public List<UreticiTip> GetUreticiTip()
        {

            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("getURTTip", null));

            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunUreticiTipMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            return mapper.Map<List<DataRow>, List<UreticiTip>>(dataSet.Tables[0].Rows.OfType<DataRow>().ToList());
        }

        public List<StokTip> GetStokTip()
        {

            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("getStokTip", null));

            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunStokTipMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            return mapper.Map<List<DataRow>, List<StokTip>>(dataSet.Tables[0].Rows.OfType<DataRow>().ToList());
        }

        public List<StokGrup> GetStokGrup()
        {

            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("getStokGrup", null));

            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunStokGrupMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            return mapper.Map<List<DataRow>, List<StokGrup>>(dataSet.Tables[0].Rows.OfType<DataRow>().ToList());
        }

        public List<Beden> GetAllBeden()
        {
            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("GetAllBdnList", null));

            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunBedenMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            return mapper.Map<List<DataRow>, List<Beden>>(dataSet.Tables[0].Rows.OfType<DataRow>().ToList());
        }

        //bütün tanınmlı stokları çekiyor üründe olsa yada olmasa bile çalışmıyor yani
        public List<StokBdn> GetStokBdn(string skod)
        {

            Dictionary<string, object> paramAndValues = new Dictionary<string, object>();

            if (skod != null)
            {
                paramAndValues.Add("stokkodu", skod);
            }
            else
            {
                paramAndValues.Add("stokkodu", "");
            }

            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("GetStokBdn", paramAndValues));

            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunStokBdnMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            return mapper.Map<List<DataRow>, List<StokBdn>>(dataSet.Tables[0].Rows.OfType<DataRow>().ToList());

        }

        public List<GrupKod> GetAllGrupKod()
        {
            GetKorgunProductRequest getKorgunProductRequest = new GetKorgunProductRequest();

            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("GetWeb_Full_info_Stk_in_MevDet", getKorgunProductRequest));

            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new KorgunGrupKodMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            List<GrupKod> uniqueGrupKods = new List<GrupKod>();
            List<GrupKod> allGrupKods = mapper.Map<List<DataRow>, List<GrupKod>>(dataSet.Tables[0].Rows.OfType<DataRow>().ToList());

            foreach(GrupKod grupKod in allGrupKods)
            {
                if(!uniqueGrupKods.Any(o => o.Kod == grupKod.Kod && o.Tanim == grupKod.Tanim))
                {
                    uniqueGrupKods.Add(grupKod);
                }
            }

            return uniqueGrupKods;
        }

        public List<ProductStok> GetProductStoks()
        {
            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("GetWebStkMevDetail", null));

            AutoMapper.MapperConfiguration configuration = new AutoMapper.MapperConfiguration(a => { a.AddProfile(new ProductStokMapper()); });
            AutoMapper.IMapper mapper = configuration.CreateMapper();

            return mapper.Map<List<DataRow>, List<ProductStok>>(dataSet.Tables[0].Rows.OfType<DataRow>().ToList());
        }


        #endregion Get Info

        #region Set Info

        public string MusteriKartOlustur(KorgunMusteriKart korgunMusteriKart)
        {
            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("SetMusteriKart", korgunMusteriKart));

            return dataSet.Tables[0].Rows[0]["Column1"].ToString();
        }

        public string SiparisiIptalEt(SiparisIptal siparisIptal)
        {
            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("SetSipiptal", siparisIptal));

            return dataSet.Tables[0].Rows[0]["Durum"].ToString();

        }

        public string KorgunSatisOlustur(KorgunSatisFis korgunSatisFis)
        {
            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("SetKprFis", korgunSatisFis));

            return dataSet.Tables[0].Rows[0]["FisNo"].ToString();
        }

        public string KorgunSatisBilgiDoldur(KorgunSatisFisHar korgunSatisFisHar)
        {
            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("SetKprFisHar", korgunSatisFisHar));

            return dataSet.Tables[0].Rows[0]["SatHarinx"].ToString();
        }

        public string KorgunSatisOdeme(KorgunSatisFisOde korgunSatisFisOde)
        {
            DataSet dataSet = XElementToDataSet(BaseKorgunMethod("SetKprFisOde", korgunSatisFisOde));

            return dataSet.Tables[0].Rows[0]["OdemeInx"].ToString();
        }
        #endregion Set Info

        #endregion Korgun Methods
    }
}
