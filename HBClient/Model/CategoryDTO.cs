using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class CategoryDTO
    {

        [DataMember(Name = "categoryId")]
        public long CategoryId { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "parentCategoryId")]
        public long? ParentCategoryId { get; set; }

        [DataMember(Name = "paths")]
        public IList<string> Paths { get; set; }

        [DataMember(Name = "leaf")]
        public bool Leaf { get; set; }

        [DataMember(Name = "status")]
        public string Status { get; set; }

        [DataMember(Name = "available")]
        public bool Available { get; set; }

    }
}
