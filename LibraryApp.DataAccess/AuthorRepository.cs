using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class AuthorRepository : IBaseRepository<Author>
    {
        public List<Author> GetAll()
        {
            var list = new List<Author>();
            string sql = "SELECT AuthorId, FullName, Country FROM Authors ORDER BY FullName";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Author
                        {
                            AuthorId = Convert.ToInt32(r["AuthorId"]),
                            FullName = r["FullName"].ToString(),
                            Country = r["Country"] == DBNull.Value ? "" : r["Country"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public Author GetById(int id)
        {
            string sql = "SELECT AuthorId, FullName, Country FROM Authors WHERE AuthorId = @id";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Author
                        {
                            AuthorId = Convert.ToInt32(r["AuthorId"]),
                            FullName = r["FullName"].ToString(),
                            Country = r["Country"] == DBNull.Value ? "" : r["Country"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Author entity)
        {
            string sql = "INSERT INTO Authors (FullName, Country) VALUES (@name, @country)";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", entity.FullName);
                cmd.Parameters.AddWithValue("@country", (object)entity.Country ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Author entity)
        {
            string sql = "UPDATE Authors SET FullName = @name, Country = @country WHERE AuthorId = @id";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", entity.AuthorId);
                cmd.Parameters.AddWithValue("@name", entity.FullName);
                cmd.Parameters.AddWithValue("@country", (object)entity.Country ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string sql = "DELETE FROM Authors WHERE AuthorId = @id";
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
