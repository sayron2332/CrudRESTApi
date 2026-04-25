using CRUDRestApi.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDRestApi.Core.Entites
{
    public class AppProductAttributeValue : IEntity
    {
        public int Id { get; set; }
        public AppProduct AppProduct { get; set; } = null!;
        public int ProductId { get; set; }
        public AppAttribute AppAttribute { get; set; } = null!;
        public int AttributeId { get; set; }
        public string Value { get; set; } = string.Empty;
     
    }
}
