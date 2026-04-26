using AutoMapper;
using CRUDRestApi.Core.Dtos.Products;
using CRUDRestApi.Core.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDRestApi.Core.Mapper
{
    public class MapperProduct : Profile
    {
        public MapperProduct()
        {
            CreateMap<AppProduct, ProductDto>().ReverseMap(); 
        }
    }
}
