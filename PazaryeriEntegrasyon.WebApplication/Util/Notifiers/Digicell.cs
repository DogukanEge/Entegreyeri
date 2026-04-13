using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Util.Notifiers
{
    public static class Digicell
    {
        public static void SmsGonder(string mesajIcerigi, string telefonNo)
        {
            string xml = "<sms><username>egebarkod</username>" +
            "<password>170c7a13d50048c4497146b0f2c9e0dd</password>"
            + "<header>EGEBARKOD</header>" +
            "<validity>2880</validity>" +
            "<message><gsm>" +
            "<no>" + telefonNo + "</no>" +
            "</gsm>" +
            "<msg><![CDATA[" + mesajIcerigi + "]]></msg>" + "</message></sms>";

            string url = "http://api.sms.digicell.com.tr:8080/api/smspost/v1";
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            byte[] requestBytes = System.Text.Encoding.UTF8.GetBytes(xml);
            req.Method = "POST";
            string backstr;
            try
            {
                req.ContentType = "text/xml;charset=utf-8";
                req.ContentLength = requestBytes.Length;
                Stream requestStream = req.GetRequestStream();
                requestStream.Write(requestBytes, 0, requestBytes.Length);
                requestStream.Close();

                HttpWebResponse res = (HttpWebResponse)req.GetResponse();
                StreamReader sr = new StreamReader(res.GetResponseStream(), System.Text.Encoding.Default);
                backstr = sr.ReadToEnd();
                sr.Close();
                res.Close();

            }
            catch (Exception error)
            {
            }
        }

    }
}
