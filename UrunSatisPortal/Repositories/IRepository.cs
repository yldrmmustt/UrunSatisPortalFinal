using System.Linq.Expressions;

namespace UrunSatisPortal.Repositories
{
    // T: Üzerinde çalışacağımız tablo (Product, Category vs.)
    public interface IRepository<T> where T : class
    {
        // 👇 GÜNCELLENDİ: 
        // 1. includeProperties parametresi eklendi (Kategoriyi getirmek için).
        // 2. Dönüş tipi IEnumerable yapıldı.
        IEnumerable<T> GetAll(string? includeProperties = null);

        // Filtreleyerek getir
        IEnumerable<T> GetAll(Expression<Func<T, bool>> filter);

        // ID'ye göre tek bir kayıt getir
        T GetById(int id);

        // Yeni kayıt ekle
        void Add(T entity);

        // Kaydı güncelle
        void Update(T entity);

        // Kaydı sil
        void Delete(int id);

        // Değişiklikleri veritabanına kaydet
        void Save();
    }
}