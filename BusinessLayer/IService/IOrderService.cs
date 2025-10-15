using DataAccessLayer.ViewModels.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.IService
{
    public interface IOrderService
    {
        public Task<OrderVM> GetByIdAsync(int id);
        public Task<List<OrderVM>> GetAllAsync();

    }
}
