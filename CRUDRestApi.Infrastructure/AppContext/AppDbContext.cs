using CRUDRestApi.Core.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDRestApi.Infrastructure.AppContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<AppProduct> AppProducts { get; set; }
        public DbSet<AppAttribute> AppAttributes { get; set; }
        public DbSet<AppProductAttributeValue> AppProductAttributeValue { get; set; }
    }
}
