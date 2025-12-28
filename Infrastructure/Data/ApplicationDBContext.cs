using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.api.Infrastructure.Data
{
    public class ApplicationDBContext : DbContext
    {

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            :base(options){}

        public DbSet<Cart> Carts{ get; set;}
        public DbSet<CartItem> CartItemsartItems{get; set;}
        public DbSet<Category> Categories{ get; set;}
        public DbSet<Order> Orders{ get; set;}
        public DbSet<OrderItem> OrderItems{get; set;}
        public DbSet<Payment> Payments{get; set;}
        public DbSet<Product> Products{get; set;}
        public DbSet<Role> Roles{get; set;}
        public DbSet<User> Users{get; set;}
        public DbSet<UserRoles> UserRoles{get; set;}
        
    }
}