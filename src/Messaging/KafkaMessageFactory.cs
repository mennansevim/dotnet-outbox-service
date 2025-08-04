using System;
using System.Collections.Generic;
using System.Text;
using Confluent.Kafka;
using Newtonsoft.Json;

namespace OutboxService.Messaging
{
    public static class KafkaMessageFactory
    {
        public static Message<string, string> Create(IMessage message)
        {
            var kafkaMessage = new Message<string, string>
            {
                Timestamp = new Timestamp(DateTime.UtcNow),
                Key = message.EventId,
                Value = message.Body
            };
            
            SetHeader(kafkaMessage, message.Header);
            
            return kafkaMessage;
        }
        
        private static void SetHeader(Message<string, string> message, string messageHeader)
        {
            if (string.IsNullOrEmpty(messageHeader))
            {
                return;
            }
            var headerDictionary = JsonConvert.DeserializeObject<Dictionary<string,string>>(messageHeader);
            
            message.Headers ??= new Headers();
            
            foreach (var header in headerDictionary)
            {
                AddHeader(message, header.Key, header.Value);
            }
        }

        private static void AddHeader(this Message<string, string> message, string key, string value)
        {
            var bytes = value == null
                ? Array.Empty<byte>()
                : Encoding.UTF8.GetBytes(value);
            var header = new Header(key, bytes);
            message.Headers.Add(header);
        }
    }
}