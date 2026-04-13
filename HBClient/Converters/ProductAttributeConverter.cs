using HBClient.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HBClient.Converters
{
    public class ProductAttributeConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return (objectType == typeof(List<AttributeNameValues>));
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            throw new NotImplementedException();

        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            JObject containerObj = new JObject();
            foreach (var attribute in (List<AttributeNameValues>)value)
            {
                containerObj.Add(attribute.AttributeKey, attribute.AttributeValue.Count == 1 ? JToken.FromObject(attribute.AttributeValue.First()) : JToken.FromObject(attribute.AttributeValue));
            }

            containerObj.WriteTo(writer);

        }
    }
}
