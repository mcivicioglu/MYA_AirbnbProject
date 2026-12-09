namespace MYA_AirbnbProject.Dtos.ReviewDtos
{
    public class GetByIdReviewDto
    {
        public string ReviewId { get; set; }

        public string HouseId { get; set; }

        public string AppUserId { get; set; }

        public string Comment { get; set; }

        public int Rating { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; }

    }
}
