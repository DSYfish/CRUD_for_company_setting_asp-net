using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CRUD11210360.Models;

namespace CRUD11210360.Data
{
    public class MyProduct60Context : DbContext
    {
        public MyProduct60Context (DbContextOptions<MyProduct60Context> options)
            : base(options)
        {
        }

        public DbSet<CRUD11210360.Models.Product60> Product60 { get; set; } = default!;
    }
}
