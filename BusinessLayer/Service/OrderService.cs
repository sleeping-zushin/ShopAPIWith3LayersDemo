using AutoMapper;
using BusinessLayer.IService;
using DataAccessLayer.IRepository;
using DataAccessLayer.ViewModels.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository orderRepository, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
        }

        public async Task<OrderVM> GetByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
            {
                throw new Exception($"Order with ID {id} not found.");
            }
            var orderVM = _mapper.Map<OrderVM>(order);
            return orderVM;
        }
        public async Task<List<OrderVM>> GetAllAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            var orderVMs = _mapper.Map<List<OrderVM>>(orders);
            return orderVMs;
        }
    }
}
