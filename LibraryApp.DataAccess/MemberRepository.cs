using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class MemberRepository : IBaseRepository<Member>
    {
        public List<Member> GetAll()
        {
            var list = new List<Member>();
            string sql = "SELECT MemberId, FullName, Email, Phone FROM Members ORDER BY FullName";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Member
                        {
                            MemberId = Convert.ToInt32(r["MemberId"]),
                            FullName = r["FullName"].ToString(),
                            Email = r["Email"].ToString(),
                            Phone = r["Phone"] == DBNull.Value ? "" : r["Phone"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public Member GetById(int id)
        {
            string sql = "SELECT MemberId, FullName, Email, Phone FROM Members WHERE MemberId = @id";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Member
                        {
                            MemberId = Convert.ToInt32(r["MemberId"]),
                            FullName = r["FullName"].ToString(),
                            Email = r["Email"].ToString(),
                            Phone = r["Phone"] == DBNull.Value ? "" : r["Phone"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Member entity)
        {
            string sql = "INSERT INTO Members (FullName, Email, Phone) VALUES (@name, @email, @phone)";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", entity.FullName);
                cmd.Parameters.AddWithValue("@email", entity.Email);
                cmd.Parameters.AddWithValue("@phone", (object)entity.Phone ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Member entity)
        {
            string sql = "UPDATE Members SET FullName = @name, Email = @email, Phone = @phone WHERE MemberId = @id";
            using (var conn = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", entity.MemberId);
                cmd.Parameters.AddWithValue("@name", entity.FullName);
                cmd.Parameters.AddWithValue("@email", entity.Email);
                cmd.Parameters.AddWithValue("@phone", (object)entity.Phone ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string sql = "DELETE FROM Members WHERE MemberId = @id";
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
