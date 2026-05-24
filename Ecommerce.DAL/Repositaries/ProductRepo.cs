using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.Repositaries
{
    public class ProductRepo : GenericRepo<Product>,IProductRepo
    {
        public ProductRepo(AppDbContext context):base(context)
        {
            
        }
        }
    }

