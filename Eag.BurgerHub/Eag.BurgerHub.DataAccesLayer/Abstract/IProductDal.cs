using Eag.BurgerHub.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eag.BurgerHub.DataAccesLayer.Abstract
{
    public interface IProductDal: IGenericDal<Product>
    {
        List<Product> GetProductsWithCategories();
        List<Product> GetLast9Products();
        public int ProductCount();
        int ProductCountByCategoryNameHamburger();
        int ProductCountByCategoryNameDrink();
        decimal ProductPriceAvg();
        decimal ProductAvgByHamburger();
        decimal ProductPriceBySteakBurger();
        decimal TotalPriceByDrinkCategory();
        decimal TotalPriceBySaladCategory();
        string ProductNameByMaxPrice();
        string ProductNameByMinPrice();
    }
}
