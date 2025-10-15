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
    public class EfCategoryDal : GenericRepository<Category>, ICategoryDal
    {
        public EfCategoryDal(BurgerHubContext context) : base(context)
        {
        }

        public int ActiveCount()
        {
            using var context = new BurgerHubContext();
            return context.Categories.Where(x => x.Status == true).Count();
        }
        public int CategoryCount()
        {
            using var context = new BurgerHubContext();
            return context.Categories.Count();
        }
        public int PassiveCount()
        {
            using var context = new BurgerHubContext();
            return context.Categories.Where(x => x.Status == false).Count();
        }
    }
}
