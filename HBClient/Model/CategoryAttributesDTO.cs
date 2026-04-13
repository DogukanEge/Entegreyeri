using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class CategoryAttributesDTO
    {

        [DataMember(Name = "baseAttributes")]
        public IList<BaseAttribute> BaseAttributes { get; set; }

        [DataMember(Name = "attributes")]
        public IList<Attribute> Attributes { get; set; }

        [DataMember(Name = "variantAttributes")]
        public IList<VariantAttribute> VariantAttributes { get; set; }

    }
}
