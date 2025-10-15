using Eag.BurgerHub.DataAccesLayer.Abstract;
using Eag.BurgerHub.DataAccesLayer.Concrete;
using Eag.BurgerHub.DataAccesLayer.Repositories;
using Eag.BurgerHub.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eag.BurgerHub.DataAccesLayer.EntityFramework
{
    public class EfBasketDal : GenericRepository<Basket>, IBasketDal
    {
        public EfBasketDal(BurgerHubContext context) : base(context)
        {
        }

        public void DeleteBasketByMenuTableId(int menuTableId)
        {
            using var context = new BurgerHubContext();
            var basketsToDelete = context.Baskets.Where(x => x.MenuTableId == menuTableId).ToList();
            context.Baskets.RemoveRange(basketsToDelete);
            context.SaveChanges();
        }
        public List<Basket> GetBasketByMenuTableNumber(int id)
        {
            using var context = new BurgerHubContext();
            var values = context.Baskets.Where(x => x.MenuTableId == id).Include(y => y.Product).ToList();
            return values;
        }
        public decimal TotalPriceBasketByMenuTableId(int menuTableId)
        {
            using var context = new BurgerHubContext();
            var basketPrice = context.Baskets.Where(x => x.MenuTableId == menuTableId).Sum(x => x.TotalPrice);
            return basketPrice;
        }
    }
}
