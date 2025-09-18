using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Repository.Data.Configurations
{
    public class OrderConfig :IEntityTypeConfiguration<Order>
    {
    }
}
