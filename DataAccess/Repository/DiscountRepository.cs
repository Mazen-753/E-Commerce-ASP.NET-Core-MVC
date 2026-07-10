using DataAccess.Repository.IRepository;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Repository
{
    public class DiscountRepository : Repository<Discount> , IDiscountRepository
    {
        private readonly ApplicationDbContext dbContext;

        public DiscountRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
