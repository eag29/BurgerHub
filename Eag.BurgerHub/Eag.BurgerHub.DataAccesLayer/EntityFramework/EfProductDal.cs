using Eag.BurgerHub.DataAccesLayer.Abstract;
using Eag.BurgerHub.DataAccesLayer.Concrete;
using Eag.BurgerHub.DataAccesLayer.Repositories;
using Eag.BurgerHub.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eag.BurgerHub.DataAccesLayer.EntityFramework
{
    public class EfProductDal : GenericRepository<Product>, IProductDal
    {
        public EfProductDal(BurgerHubContext context) : base(context)
        {
        }

        public List<Product> GetLast9Products()
        {
            using var context = new BurgerHubContext();
            return context.Products.Take(9).ToList();
        }
        public List<Product> GetProductsWithCategories()
        {
            using var context = new BurgerHubContext();
            return context.Products.Include(x => x.Category).ToList();
        }
        public int ProductCount()
        {
            using var context = new BurgerHubContext();
            return context.Products.Count();
        }
        public int ProductCountByCategoryNameDrink()
        {
            using var context = new BurgerHubContext();
            return context.Products.Where(x => x.CategoryId == (context.Categories.Where(y => y.Name == "Drink").Select(z => z.Id).FirstOrDefault())).Count();
        }
        public int ProductCountByCategoryNameHamburger()
        {
            using var context = new BurgerHubContext();
            return context.Products.Where(x => x.CategoryId == (context.Categories.Where(y => y.Name == "Hamburger")).Select(z => z.Id).FirstOrDefault()).Count();
        }
        public string ProductNameByMinPrice()
        {
            using var context = new BurgerHubContext();
            return context.Products.Where(x => x.Price == (context.Products.Min(y => y.Price))).Select(z => z.Name).FirstOrDefault();
        }
        public string ProductNameByMaxPrice()
        {
            using var context = new BurgerHubContext();
            return context.Products.Where(x => x.Price == (context.Products.Max(y => y.Price))).Select(z => z.Name).FirstOrDefault();
        }
        public decimal ProductPriceAvg()
        {
            using var context = new BurgerHubContext();
            return context.Products.Average(x => x.Price);
        }
        public decimal ProductAvgByHamburger()
        {
            using var context = new BurgerHubContext();
            return context.Products.Where(x => x.CategoryId == (context.Categories.Where(y => y.Name == "Hamburger").Select(z => z.Id).FirstOrDefault())).Average(t => t.Price);
        }
        public decimal ProductPriceBySteakBurger()
        {
            using var context = new BurgerHubContext();
            return context.Products.Where(x => x.Name == "SteakBurger").Select(y=>y.Price).FirstOrDefault();
        }
        public decimal TotalPriceByDrinkCategory()
        {
            using var context = new BurgerHubContext();
            int id = context.Categories.Where(x => x.Name == "Drink").Select(y => y.Id).FirstOrDefault();
            return context.Products.Where(x => x.CategoryId == id).Sum(y => y.Price);
        }
        public decimal TotalPriceBySaladCategory()
        {
            using var context = new BurgerHubContext();
            int id = context.Categories.Where(x => x.Name == "Salad").Select(y => y.Id).FirstOrDefault();
            return context.Products.Where(x=>x.CategoryId == id).Sum(y => y.Price);
        }
    }
}
