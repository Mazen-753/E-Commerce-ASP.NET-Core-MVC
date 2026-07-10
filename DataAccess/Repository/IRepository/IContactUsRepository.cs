using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Repository.IRepository
{
    public interface IContactUsRepository : IRepository<ContactUs>
    {
        public Task<int> CountAsync();
        public Task<int> GetUserUnreadCountAsync(string userId);
        Task<List<ContactUs>> GetMessagesWithUserOrderedAsync();

        Task<List<ContactUs>> GetMessageWithUserId(string userId);

        public Task<ContactUs> GetOneMessageWithUserId(string userId, int id);

        public IQueryable<ContactUs> AsQueryable();

        public Task<ContactUs> GetByIdAsync(int id);


    }
}
