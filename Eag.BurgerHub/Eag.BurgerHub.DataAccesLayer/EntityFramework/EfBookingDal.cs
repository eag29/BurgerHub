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
    public class EfBookingDal : GenericRepository<Booking>, IBookingDal
    {
        public EfBookingDal(BurgerHubContext context) : base(context)
        {
        }

        public void BookingStatusApproved(int id)
        {
            using var context = new BurgerHubContext();
            var values = context.Bookings.Find(id);
            values.Description = "Rezervasyon onaylandı";
            context.SaveChanges();
        }
        public void BookingStatusCanceled(int id)
        {
            using var context = new BurgerHubContext();
            var values = context.Bookings.Find(id);
            values.Description = "Rezervasyon iptal edildi";
            context.SaveChanges();
        }
    }
}
