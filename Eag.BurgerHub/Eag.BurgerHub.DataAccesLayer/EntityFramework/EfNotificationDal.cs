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
    public class EfNotificationDal : GenericRepository<Notification>, INotificationDal
    {
        public EfNotificationDal(BurgerHubContext context) : base(context)
        {
        }

        public List<Notification> GetAllNotificationByFalse()
        {
            using var context = new BurgerHubContext();
            return context.Notifications.Where(x => x.Status == false).ToList();
        }
        public int NotificationCountByStatusFalse()
        {
            using var context = new BurgerHubContext();
            return context.Notifications.Where(x => x.Status == false).Count();
        }
        public void NotificationStatusChangeToFalse(int id)
        {
            using var context = new BurgerHubContext();
            var value = context.Notifications.Find(id);
            value.Status = false;
            context.SaveChanges();
        }
        public void NotificationStatusChangeToTrue(int id)
        {
            using var context = new BurgerHubContext();
            var value = context.Notifications.Find(id);
            value.Status = true;
            context.SaveChanges();
        }
    }
}
