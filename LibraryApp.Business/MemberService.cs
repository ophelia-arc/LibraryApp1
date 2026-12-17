using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class MemberService
    {
        private readonly IBaseRepository<Member> _repo = new MemberRepository();

        public List<Member> GetAll() => _repo.GetAll();
        public Member GetById(int id) => _repo.GetById(id);

        public void Add(Member m)
        {
            if (string.IsNullOrWhiteSpace(m.FullName) || string.IsNullOrWhiteSpace(m.Email))
                throw new ArgumentException("Ad və Email mütləq doldurulmalıdır.");
            _repo.Add(m);
        }

        public void Update(Member m)
        {
            if (m.MemberId <= 0 || string.IsNullOrWhiteSpace(m.FullName) || string.IsNullOrWhiteSpace(m.Email))
                throw new ArgumentException("Düzgün üzv məlumatı daxil edin.");
            _repo.Update(m);
        }

        public void Delete(int id) => _repo.Delete(id);
    }
}
