using Eag.BurgerHub.BusinessLayer.Abstract;
using Eag.BurgerHub.DataAccesLayer.Abstract;
using Eag.BurgerHub.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eag.BurgerHub.BusinessLayer.Concrete
{
    public class OrderDetailManager : IOrderDetailService
    {
        private readonly IOrderDetailDal _orderDetailManager;

        public OrderDetailManager(IOrderDetailDal orderDetailManager)
        {
            _orderDetailManager = orderDetailManager;
        }

        public void TAdd(OrderDetail entity)
        {
            _orderDetailManager.Add(entity);
        }

        public void TDelete(OrderDetail entity)
        {
            _orderDetailManager.Delete(entity);
        }

        public List<OrderDetail> TGetAll()
        {
            return _orderDetailManager.GetAll();
        }

        public OrderDetail TGetById(int id)
        {
            return _orderDetailManager.GetById(id);
        }

        public void TUpdate(OrderDetail entity)
        {
            _orderDetailManager.Update(entity);
        }
    }
}
