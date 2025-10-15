using Eag.BurgerHub.DataAccesLayer.Abstract;
using Eag.BurgerHub.DataAccesLayer.Concrete;
using Eag.BurgerHub.DataAccesLayer.Repositories;
using Eag.BurgerHub.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eag.BurgerHub.DataAccesLayer.EntityFramework
{
    public class EfDiscountDal : GenericRepository<Discount>, IDiscountDal
    {
        public EfDiscountDal(BurgerHubContext context) : base(context)
        {
        }

        public void ChangeStatusToFalse(int id)
        {
            using var context = new BurgerHubContext();
            var value = context.Discounts.Find(id);
            value.Status = false;
            context.SaveChanges();
        }
        public void ChangeStatusToTrue(int id)
        {
            using var context = new BurgerHubContext();
            var value = context.Discounts.Find(id);
            value.Status = true;
            context.SaveChanges();
        }
        public List<Discount> GetListByStatusTrue()
        {
            using var context = new BurgerHubContext();
            return context.Discounts.Where(x => x.Status == true).ToList();
        }
    }
}
