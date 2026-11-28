namespace ClubeBeneficios.Benefits.Domain.Dtos.BenefitOffers
{
    public class BenefitOfferReviewDto
    {
        public string? ReviewStatus { get; set; }
        public string? ReviewPoint { get; set; }
        public string? ReviewRecommendation { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public Guid? ReviewedByUserId { get; set; }
    }
}
