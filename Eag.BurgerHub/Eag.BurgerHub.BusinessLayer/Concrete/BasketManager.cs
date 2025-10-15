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
    public class BasketManager : IBasketService
    {
        private readonly IBasketDal _basketDal;

        public BasketManager(IBasketDal basketDal)
        {
            _basketDal = basketDal;
        }

        public void TAdd(Basket entity)
        {
            _basketDal.Add(entity);
        }

        public void TDelete(Basket entity)
        {
            _basketDal.Delete(entity);
        }

        public void TDeleteBasketByMenuTableId(int menuTableId)
        {
            _basketDal.DeleteBasketByMenuTableId(menuTableId);
        }

        public List<Basket> TGetAll()
        {
            return _basketDal.GetAll();
        }

        public List<Basket> TGetBasketByMenuTableNumber(int id)
        {
            return _basketDal.GetBasketByMenuTableNumber((int)id);
        }

        public Basket TGetById(int id)
        {
            return _basketDal.GetById((int)id);
        }

        public decimal TTotalPriceBasketByMenuTableId(int menuTableId)
        {
            return _basketDal.TotalPriceBasketByMenuTableId((int)menuTableId);
        }

        public void TUpdate(Basket entity)
        {
            _basketDal.Update(entity);
        }
    }
}
