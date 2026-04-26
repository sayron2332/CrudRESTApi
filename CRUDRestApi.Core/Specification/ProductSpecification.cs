using Ardalis.Specification;
using CRUDRestApi.Core.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDRestApi.Core.Specification
{
    public class ProductSpecification 
    {
        public class GetListWithPagination : Specification<AppProduct>
        {
            public GetListWithPagination(int skip, int take)
            {
                Query.OrderBy(p => p.Id).Skip(skip).Take(take);
            }
        }
    }
}
