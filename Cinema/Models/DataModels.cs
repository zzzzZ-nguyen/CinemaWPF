using System.Collections.Generic;

namespace Cinema.Models
{
    // 1. Model Phim (Bản đầy đủ nhất dùng chung cho toàn hệ thống)
    public class Movie
    {
        public string Title { get; set; }        // Tên phim
        public string Description { get; set; }  // Tóm tắt nội dung
        public string Poster { get; set; }       // Ảnh dọc (Poster)
        public string ImageUrl { get; set; }     // Ảnh ngang (Banner)
        public int Duration { get; set; }        // Thời lượng
        public string Genre { get; set; }        // Thể loại
        public string Actor { get; set; }        // Diễn viên / Đạo diễn
        public string Status { get; set; }       // Trạng thái (Đang chiếu / Sắp chiếu)
        public double Rating { get; set; }       // Điểm đánh giá
        public string InfoDisplay { get; set; }  // Text phụ (VD: "⭐ 9.2" hoặc "Phim Tết")
    }

    // 2. Model Ghế
    public class Seat
    {
        public string SeatName { get; set; }
        public bool IsBooked { get; set; }
    }

    // 3. Model Vé
    public class Ticket
    {
        public string BookingID { get; set; }
        public string MovieTitle { get; set; }
        public string TheaterName { get; set; }
        public string ShowTime { get; set; }
        public string Date { get; set; }
        public string Seats { get; set; }
        public string TotalPrice { get; set; }
    }

    // 4. Kho Dữ liệu dùng chung (Thay thế Database tạm thời)
    public static class UserData
    {
        public static List<Ticket> MyTickets = new List<Ticket>();
        public static List<Movie> AllMovies = new List<Movie>();
    }
}