
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {

        /*------------------------------------------------------------------*/
        private readonly AppDbContext _appDbContext;
        /*------------------------------------------------------------------*/

        public IProductRepository ProductRepository { get; }
        public ICategoryRepository CategoryRepository { get; }
        public ICartRepository CartRepository { get; }
        public IOrderRepository OrderRepository { get; }

        /*------------------------------------------------------------------*/
        public UnitOfWork
            (
                IProductRepository productRepository,
                ICategoryRepository categoryRepository,
                IOrderRepository orderRepository,
                ICartRepository cartRepository,
                AppDbContext appDbContext
            )
        {
            _appDbContext = appDbContext;
            ProductRepository = productRepository;
            CategoryRepository = categoryRepository;
            OrderRepository = orderRepository;
            CartRepository = cartRepository;
        }

        /*------------------------------------------------------------------*/

        public async Task saveChangesAsync()
        {
            await _appDbContext.SaveChangesAsync();
        }
    }
}
