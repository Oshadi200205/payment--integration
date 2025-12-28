using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.api.Application.Interface;
using Ecommerce.api.Domain.Entities;
using Ecommerce.api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.api.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDBContext _cotext;
        public UserRepository(ApplicationDBContext context)
        {
            _cotext = context;
        }

        public async Task<User> AddAsync(User user)
        {
            await _cotext.Users.AddAsync(user);
            await _cotext.SaveChangesAsync();

            return user;

        }

        public Task<List<User>> GetAllAsync()
        {
            return _cotext.Users.ToListAsync();
        }

        public async Task<User?> GetById(string id)
        {
            return await _cotext.Users.FindAsync(id);
        }


    }
}