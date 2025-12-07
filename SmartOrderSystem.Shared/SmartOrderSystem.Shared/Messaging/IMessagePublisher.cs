using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartOrderSystem.Shared.Messaging
{
    public interface IMessagePublisher
    {
        void Publish<T>(T message, string routingKey);
    }
}
