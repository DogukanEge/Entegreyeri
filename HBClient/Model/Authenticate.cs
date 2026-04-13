using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class Authenticate
    {
        [DataMember(Name ="id_token")]
        public string IdToken { get; set; }
    }
}
