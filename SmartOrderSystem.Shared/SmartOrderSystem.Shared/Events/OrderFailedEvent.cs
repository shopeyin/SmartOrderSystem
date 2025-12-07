using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartOrderSystem.Shared.Events
{
    public record OrderFailedEvent(
     Guid OrderId,
     string Reason,
     DateTime FailedAt
 );
}
