using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class BookService
    {
        private readonly IBaseRepository<Book> _repo = new BookRepository();

        public List<Book> GetAll() => _repo.GetAll();
        public Book GetById(int id) => _repo.GetById(id);

        public void Add(Book b)
        {
            if (string.IsNullOrWhiteSpace(b.Title))
                throw new ArgumentException("Kitabın adı boş ola bilməz.");
            if (b.AuthorId <= 0)
                throw new ArgumentException("Müəllif seçilməlidir.");
            _repo.Add(b);
        }

        public void Update(Book b)
        {
            if (b.BookId <= 0 || string.IsNullOrWhiteSpace(b.Title))
                throw new ArgumentException("Düzgün kitab məlumatı daxil edin.");
            _repo.Update(b);
        }

        public void Delete(int id) => _repo.Delete(id);
    }
}
