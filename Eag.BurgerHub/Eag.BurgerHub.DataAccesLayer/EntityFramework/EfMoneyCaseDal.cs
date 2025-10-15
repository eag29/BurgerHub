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
    public class EfMoneyCaseDal : GenericRepository<MoneyCase>, IMoneyCaseDal
    {
        public EfMoneyCaseDal(BurgerHubContext context) : base(context)
        {
        }

        public decimal TotalMoney()
        {
            using var context = new BurgerHubContext();
            return context.MoneyCases.Select(x => x.TotalAmount).FirstOrDefault();
        }
    }
}
