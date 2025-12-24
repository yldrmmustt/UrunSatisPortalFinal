using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using UrunSatisPortal.Data;

namespace UrunSatisPortal.Repositories
{
    // Repository sınıfı, IRepository arayüzünü uygular.
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        internal DbSet<T> dbSet;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
            this.dbSet = _context.Set<T>();
        }

        public void Add(T entity)
        {
            dbSet.Add(entity);
        }

        public void Delete(int id)
        {
            T entityToRemove = dbSet.Find(id);
            if (entityToRemove != null)
            {
                dbSet.Remove(entityToRemove);
            }
        }

        // 👇 KRİTİK GÜNCELLEME BURADA YAPILDI
        // includeProperties parametresi ile ilişkili tabloları (örn: Category) çekebiliyoruz.
        public IEnumerable<T> GetAll(string? includeProperties = null)
        {
            IQueryable<T> query = dbSet;

            // Eğer parametre olarak "Category" geldiyse, sorguya dahil et.
            if (!string.IsNullOrEmpty(includeProperties))
            {
                // Virgülle ayrılmış birden fazla tablo varsa hepsini ekle (örn: "Category,Brand")
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }

            return query.ToList();
        }

        // Dönüş tipi IEnumerable olarak güncellendi
        public IEnumerable<T> GetAll(Expression<Func<T, bool>> filter)
        {
            return dbSet.Where(filter).ToList();
        }

        public T GetById(int id)
        {
            return dbSet.Find(id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(T entity)
        {
            dbSet.Update(entity);
        }
    }
}