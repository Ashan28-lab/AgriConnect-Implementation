
namespace AgriConnect.Client.Models
{
    public class FarmerRecommendationsPageViewModel
    {
        public string FarmerId { get; set; } = string.Empty;

        public List<FarmerRecommendationItemViewModel> Recommendations
            { get; set; } = new List<FarmerRecommendationItemViewModel>();
    }

    public class FarmerRecommendationItemViewModel
    {
        public Guid Id { get; set; }

        public Guid OfficerId { get; set; }

        public Guid FarmerId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public bool IsPublished { get; set; }

        public DateTime CreatedAtUtc { get; set; }
    }
}
