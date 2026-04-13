using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class PublishResult
    {
        [DataMember(Name = "itemOrderID")]
        public int ItemOrderID { get; set; }

        [DataMember(Name = "merchant")]
        public string Merchant { get; set; }

        [DataMember(Name = "merchantSku")]
        public string MerchantSku { get; set; }

        [DataMember(Name = "productStatus")]
        public string ProductStatus { get; set; }

        [DataMember(Name = "taskDetails")]
        public IList<object> TaskDetails { get; set; }

        [DataMember(Name = "validationResults")]
        public IList<ValidationResult> ValidationResults { get; set; }

        [DataMember(Name = "importStatus")]
        public string ImportStatus { get; set; }

        [DataMember(Name = "importMessages")]
        public List<ImportMessage> ImportMessages { get; set; }
    }

    [DataContract]
    public class ImportMessage
    {
        [DataMember(Name = "severity")]
        public string Severity { get; set; }

        [DataMember(Name = "message")]

        public string Message { get; set; }
    }
}
