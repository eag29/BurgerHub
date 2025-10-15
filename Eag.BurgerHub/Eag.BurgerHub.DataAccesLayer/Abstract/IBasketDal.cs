using Eag.BurgerHub.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eag.BurgerHub.DataAccesLayer.Abstract
{
    public interface IBasketDal: IGenericDal<Basket>
    {
        List<Basket> GetBasketByMenuTableNumber(int id);
        void DeleteBasketByMenuTableId(int menuTableId);
        decimal TotalPriceBasketByMenuTableId(int menuTableId);
    }
}
