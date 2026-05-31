using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceSystem.DAL
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        /*------------------------------------------------------------------*/
        protected readonly AppDbContext _context;

        public GenericRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        /*------------------------------------------------------------------*/
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }
        /*------------------------------------------------------------------*/

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }
        /*------------------------------------------------------------------*/
        public void Insert(T entity)
        {
            _context.Add(entity);
        }
        /*------------------------------------------------------------------*/

        public void Delete(T entity)
        {
            _context.Remove(entity);
        }
        /*------------------------------------------------------------------*/



    }
}
