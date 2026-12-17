using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class AuthorService
    {
        private readonly IBaseRepository<Author> _repo = new AuthorRepository();

        public List<Author> GetAll() => _repo.GetAll();
        public Author GetById(int id) => _repo.GetById(id);

        public void Add(Author a)
        {
            if (string.IsNullOrWhiteSpace(a.FullName))
                throw new ArgumentException("Müəllifin adı boş ola bilməz.");
            _repo.Add(a);
        }

        public void Update(Author a)
        {
            if (a.AuthorId <= 0 || string.IsNullOrWhiteSpace(a.FullName))
                throw new ArgumentException("Düzgün müəllif məlumatı daxil edin.");
            _repo.Update(a);
        }

        public void Delete(int id) => _repo.Delete(id);
    }
}
