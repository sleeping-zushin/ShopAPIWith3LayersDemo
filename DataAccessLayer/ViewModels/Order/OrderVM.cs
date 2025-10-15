using DataAccessLayer.ViewModels.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels.Order
{
    public class OrderVM
    {
        public int OrderId { get; set; }

        public int UserId { get; set; }

        public DateOnly OrderDate { get; set; }

        public UserVM User { get; set; } = null!;

        List<OrderDetailVM> OrderDetails { get; set; }
    }
}
