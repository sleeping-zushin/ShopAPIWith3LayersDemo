using AutoMapper;
using DataAccessLayer.Models;
using DataAccessLayer.ViewModels.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Mapper
{
    public partial class MapperConfigs : Profile
    {
        public MapperConfigs()
        {
            // CreateMap<Source, Destination>();
            CreateProductMap();
            CreateUserMap();

            CreateOrderMap();
        }

        partial void CreateProductMap();
        partial void CreateUserMap();

        public void CreateOrderMap()
        {
            CreateMap<OrderVM, Order>().ReverseMap();
            //CreateMap<OrderAddVM, Order>().ReverseMap();
        }
    }
}
