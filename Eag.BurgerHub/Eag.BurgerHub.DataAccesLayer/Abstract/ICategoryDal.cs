using Eag.BurgerHub.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eag.BurgerHub.DataAccesLayer.Abstract
{
    public interface ICategoryDal:IGenericDal<Category>
    {
        public int CategoryCount();
        public int ActiveCount();
        public int PassiveCount();
    }
}
