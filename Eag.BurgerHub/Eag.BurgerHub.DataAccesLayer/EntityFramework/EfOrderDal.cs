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
    public class EfOrderDal : GenericRepository<Order>, IOrderDal
    {
        public EfOrderDal(BurgerHubContext context) : base(context)
        {
        }

        public int TotalOrderCount()
        {
            using var context = new BurgerHubContext();
            return context.Orders.Count();
        }
        public int ActiveOrderCount()
        {
            using var context = new BurgerHubContext();
            return context.Orders.Where(x => x.Description == "Müşteri Masada").Count();
        }
        public decimal LastOrderPrice()
        {
            using var context = new BurgerHubContext();
            return context.Orders.OrderByDescending(x => x.Id).Take(1).Select(x => x.TotalPrice).FirstOrDefault();
        }
        public decimal TodayTotalPrice()
        {
            using var context = new BurgerHubContext();
            return context.Orders.Where(x => x.Date == DateTime.Today).Sum(x => x.TotalPrice);
        }
    }
}
