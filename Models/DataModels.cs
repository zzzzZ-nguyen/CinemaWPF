using System.Collections.Generic;

namespace Cinema.Models
{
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
        public string InfoDisplay { get; set; }  // Text phụ 
    }

    //Model Ghế
    public class Seat
    {
        public string SeatName { get; set; }
        public bool IsBooked { get; set; }
    }

    // Model Vé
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

    // Kho Dữ liệu dùng chung
    public static class UserData
    {
        public static List<Ticket> MyTickets = new List<Ticket>();
        public static List<Movie> AllMovies = new List<Movie>();
    }
}