using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class BookRepository : IBaseRepository<Book>
    {
        public List<Book> GetAll()
        {
            var list = new List<Book>();
            string sql = @"SELECT b.BookId, b.Title, b.ISBN, b.PublishYear, b.AuthorId, a.FullName AS AuthorName
                           FROM Books b
                           INNER JOIN Authors a ON b.AuthorId = a.AuthorId
                           ORDER BY b.Title";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Book
                        {
                            BookId = Convert.ToInt32(r["BookId"]),
                            Title = r["Title"].ToString(),
                            ISBN = r["ISBN"] == DBNull.Value ? "" : r["ISBN"].ToString(),
                            PublishYear = r["PublishYear"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["PublishYear"]),
                            AuthorId = Convert.ToInt32(r["AuthorId"]),
                            AuthorName = r["AuthorName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public Book GetById(int id)
        {
            string sql = @"SELECT b.BookId, b.Title, b.ISBN, b.PublishYear, b.AuthorId, a.FullName AS AuthorName
                           FROM Books b
                           INNER JOIN Authors a ON b.AuthorId = a.AuthorId
                           WHERE b.BookId = @id";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Book
                        {
                            BookId = Convert.ToInt32(r["BookId"]),
                            Title = r["Title"].ToString(),
                            ISBN = r["ISBN"] == DBNull.Value ? "" : r["ISBN"].ToString(),
                            PublishYear = r["PublishYear"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["PublishYear"]),
                            AuthorId = Convert.ToInt32(r["AuthorId"]),
                            AuthorName = r["AuthorName"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Book entity)
        {
            string sql = "INSERT INTO Books (Title, ISBN, PublishYear, AuthorId) VALUES (@title, @isbn, @year, @authorId)";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@title", entity.Title);
                cmd.Parameters.AddWithValue("@isbn", (object)entity.ISBN ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@year", (object)entity.PublishYear ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@authorId", entity.AuthorId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Book entity)
        {
            string sql = "UPDATE Books SET Title = @title, ISBN = @isbn, PublishYear = @year, AuthorId = @authorId WHERE BookId = @id";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", entity.BookId);
                cmd.Parameters.AddWithValue("@title", entity.Title);
                cmd.Parameters.AddWithValue("@isbn", (object)entity.ISBN ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@year", (object)entity.PublishYear ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@authorId", entity.AuthorId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string sql = "DELETE FROM Books WHERE BookId = @id";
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
