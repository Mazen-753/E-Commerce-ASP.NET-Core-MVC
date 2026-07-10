using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Repository
{
    public class ContactUsRepository : Repository<ContactUs>, IContactUsRepository
    {
        private readonly ApplicationDbContext dbContext;

        public ContactUsRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public IQueryable<ContactUs> AsQueryable()
        {
            return dbContext.ContactUs.AsQueryable();
        }
        public async Task<int> CountAsync()
        {
            return await dbContext.ContactUs.CountAsync(c => !c.IsRead);
        }

        public async Task<int> GetUserUnreadCountAsync(string userId)
        {
            return await dbContext.ContactUs
                .CountAsync(c => c.UserId == userId && c.IsResponded && !c.IsRead);
        }

        public async Task<List<ContactUs>> GetMessagesWithUserOrderedAsync()
        {
            return await dbContext.ContactUs
                .Include(c => c.User)
                .OrderByDescending(c => c.SubmissionDate)
                .ToListAsync();
        }

        public async Task<List<ContactUs>> GetMessageWithUserId(string userId)
        {
            return await dbContext.ContactUs.Where(w => w.UserId == userId)
                .OrderByDescending(c => c.SubmissionDate)
                .ToListAsync();
        }

        public async Task<ContactUs> GetOneMessageWithUserId(string userId, int id)
        {
            return await dbContext.ContactUs.FirstOrDefaultAsync(w => w.UserId == userId && w.Id == id);
        }

        public async Task<ContactUs> GetByIdAsync(int id)
        {
            return await dbContext.ContactUs.FindAsync(id);
        }

    }
}
