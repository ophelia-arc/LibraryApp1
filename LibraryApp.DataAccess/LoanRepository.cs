using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class LoanRepository : IBaseRepository<Loan>
    {
        public List<Loan> GetAll()
        {
            var list = new List<Loan>();
            string sql = @"SELECT l.LoanId, l.BookId, b.Title AS BookTitle,
                                  l.MemberId, m.FullName AS MemberName,
                                  l.LoanDate, l.ReturnDate
                           FROM Loans l
                           INNER JOIN Books b ON l.BookId = b.BookId
                           INNER JOIN Members m ON l.MemberId = m.MemberId
                           ORDER BY l.LoanDate DESC";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Loan
                        {
                            LoanId = Convert.ToInt32(r["LoanId"]),
                            BookId = Convert.ToInt32(r["BookId"]),
                            BookTitle = r["BookTitle"].ToString(),
                            MemberId = Convert.ToInt32(r["MemberId"]),
                            MemberName = r["MemberName"].ToString(),
                            LoanDate = Convert.ToDateTime(r["LoanDate"]),
                            ReturnDate = r["ReturnDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["ReturnDate"])
                        });
                    }
                }
            }
            return list;
        }

        public Loan GetById(int id)
        {
            string sql = @"SELECT l.LoanId, l.BookId, b.Title AS BookTitle,
                                  l.MemberId, m.FullName AS MemberName,
                                  l.LoanDate, l.ReturnDate
                           FROM Loans l
                           INNER JOIN Books b ON l.BookId = b.BookId
                           INNER JOIN Members m ON l.MemberId = m.MemberId
                           WHERE l.LoanId = @id";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Loan
                        {
                            LoanId = Convert.ToInt32(r["LoanId"]),
                            BookId = Convert.ToInt32(r["BookId"]),
                            BookTitle = r["BookTitle"].ToString(),
                            MemberId = Convert.ToInt32(r["MemberId"]),
                            MemberName = r["MemberName"].ToString(),
                            LoanDate = Convert.ToDateTime(r["LoanDate"]),
                            ReturnDate = r["ReturnDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["ReturnDate"])
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Loan entity)
        {
            string sql = "INSERT INTO Loans (BookId, MemberId, LoanDate, ReturnDate) VALUES (@bookId, @memberId, @loanDate, @returnDate)";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@bookId", entity.BookId);
                cmd.Parameters.AddWithValue("@memberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@loanDate", entity.LoanDate.Date);
                cmd.Parameters.AddWithValue("@returnDate", (object)entity.ReturnDate ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Loan entity)
        {
            string sql = "UPDATE Loans SET BookId = @bookId, MemberId = @memberId, LoanDate = @loanDate, ReturnDate = @returnDate WHERE LoanId = @id";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", entity.LoanId);
                cmd.Parameters.AddWithValue("@bookId", entity.BookId);
                cmd.Parameters.AddWithValue("@memberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@loanDate", entity.LoanDate.Date);
                cmd.Parameters.AddWithValue("@returnDate", (object)entity.ReturnDate ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string sql = "DELETE FROM Loans WHERE LoanId = @id";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
