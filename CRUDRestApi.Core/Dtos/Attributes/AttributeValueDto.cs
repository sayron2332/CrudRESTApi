using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDRestApi.Core.Dtos.Attributes
{
    public class AttributeValueDto
    {
        public int AttributeId { get; set; }
        public string Value { get; set; } = string.Empty;
        public int? OptionId { get; set; } 
    }
}
