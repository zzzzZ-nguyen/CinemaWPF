using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Cinema.Models
{
    public static class DatabaseHelper
    {
        // ĐÃ ĐỔI TÊN DATABASE THÀNH CineWorldDB
        public static string connectionString = @"Server=.; Database=CineWorldDB; Integrated Security=True; TrustServerCertificate=True;";

        public static List<Movie> GetAllMovies()
        {
            List<Movie> movies = new List<Movie>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Movies";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            movies.Add(new Movie
                            {
                                Title = reader["Title"].ToString(),
                                Genre = reader["Genre"].ToString(),
                                Status = reader["Status"].ToString(),
                                Actor = reader["Actor"].ToString(),
                                Duration = reader["Duration"] != DBNull.Value ? Convert.ToInt32(reader["Duration"]) : 0,
                                Rating = reader["Rating"] != DBNull.Value ? Convert.ToDouble(reader["Rating"]) : 0,
                                Poster = reader["Poster"].ToString(),
                                ImageUrl = reader["ImageUrl"].ToString(),
                                InfoDisplay = reader["InfoDisplay"].ToString()
                            });
                        }
                    }
                }
            }

            return movies;
        }

        // BỔ SUNG 1: Hàm lấy toàn bộ vé từ SQL
        public static List<Ticket> GetAllTickets()
        {
            List<Ticket> tickets = new List<Ticket>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Tickets";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                tickets.Add(new Ticket
                                {
                                    BookingID = reader["BookingID"].ToString(),
                                    MovieTitle = reader["MovieTitle"].ToString(),
                                    TheaterName = reader["TheaterName"].ToString(),
                                    ShowTime = reader["ShowTime"].ToString(),
                                    Date = reader["BookDate"].ToString(),
                                    Seats = reader["Seats"].ToString(),
                                    TotalPrice = reader["TotalPrice"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch { }
            return tickets;
        }

        // BỔ SUNG 2: Hàm lưu vé mới vào SQL (Đã bao gồm hiển thị lỗi)
        public static void AddTicket(Ticket t)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Tickets (BookingID, MovieTitle, TheaterName, ShowTime, BookDate, Seats, TotalPrice) " +
                                 "VALUES (@id, @title, @theater, @time, @date, @seats, @price)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", t.BookingID);
                        cmd.Parameters.AddWithValue("@title", t.MovieTitle ?? "");
                        cmd.Parameters.AddWithValue("@theater", t.TheaterName ?? "");
                        cmd.Parameters.AddWithValue("@time", t.ShowTime ?? "");
                        cmd.Parameters.AddWithValue("@date", t.Date ?? "");
                        cmd.Parameters.AddWithValue("@seats", t.Seats ?? "");
                        cmd.Parameters.AddWithValue("@price", t.TotalPrice ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // THÊM DÒNG NÀY ĐỂ XEM LỖI LÀ GÌ NẾU LƯU THẤT BẠI
                System.Windows.MessageBox.Show("Lỗi khi lưu vé vào CSDL: " + ex.Message);
            }
        }

        // BỔ SUNG 3: Hàm xóa vé khỏi SQL
        public static void DeleteTicket(string bookingId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Tickets WHERE BookingID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", bookingId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }
    }
}