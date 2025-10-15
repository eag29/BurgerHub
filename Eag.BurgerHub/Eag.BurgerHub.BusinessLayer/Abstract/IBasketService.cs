using Eag.BurgerHub.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eag.BurgerHub.BusinessLayer.Abstract
{
    public interface IBasketService:IGenericService<Basket>
    {
        List<Basket> TGetBasketByMenuTableNumber(int id);
        void TDeleteBasketByMenuTableId(int menuTableId);
        decimal TTotalPriceBasketByMenuTableId(int menuTableId);
    }
}
