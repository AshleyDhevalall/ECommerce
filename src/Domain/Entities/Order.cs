using Domain.Common;
using Domain.Enums;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Order : BaseEntity
    {
        public Guid CustomerId { get; private set; }
        public OrderStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private Order() { } // For ORM engines

        public Order(Guid customerId)
        {
            CustomerId = customerId;
            Status = OrderStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public void CancelOrder()
        {
            if (Status != OrderStatus.Pending)
            {
                throw new InvalidOrderStateException($"Cannot cancel order in {Status} status. Only Pending orders can be cancelled.");
            }

            Status = OrderStatus.Cancelled;
        }
    }
}
