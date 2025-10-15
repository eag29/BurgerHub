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
    public class EfMenuTableDal : GenericRepository<MenuTable>, IMenuTableDal
    {
        public EfMenuTableDal(BurgerHubContext context) : base(context)
        {
        }

        public void ChangeMenuTableStatusToFalse(int id)
        {
            using var context = new BurgerHubContext();
            var value = context.MenuTables.Where(x => x.Id == id).FirstOrDefault();
            value.Status = false;
            context.SaveChanges();
        }
        public void ChangeMenuTableStatusToTrue(int id)
        {
            using var context = new BurgerHubContext();
            var value = context.MenuTables.Where(x => x.Id == id).FirstOrDefault();
            value.Status = true;
            context.SaveChanges();
        }
        public int MenuTableCount()
        {
            using var context = new BurgerHubContext();
            return context.MenuTables.Count();
        }
    }
}
