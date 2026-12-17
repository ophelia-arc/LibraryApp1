using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class LoanService
    {
        private readonly IBaseRepository<Loan> _repo = new LoanRepository();

        public List<Loan> GetAll() => _repo.GetAll();
        public Loan GetById(int id) => _repo.GetById(id);

        public void Add(Loan l)
        {
            if (l.BookId <= 0 || l.MemberId <= 0)
                throw new ArgumentException("Kitab və üzv seçilməlidir.");
            _repo.Add(l);
        }

        public void Update(Loan l)
        {
            if (l.LoanId <= 0)
                throw new ArgumentException("Düzgün icarə qeydi seçin.");
            _repo.Update(l);
        }

        public void Delete(int id) => _repo.Delete(id);
    }
}
