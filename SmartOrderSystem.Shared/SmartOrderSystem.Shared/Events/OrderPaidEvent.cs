using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartOrderSystem.Shared.Events
{
    public record OrderPaidEvent(
    Guid OrderId,
    decimal Amount,
    DateTime PaidAt
);
}
