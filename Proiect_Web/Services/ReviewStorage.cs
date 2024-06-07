using System.Collections.Generic;
using YourNamespace.Models;

public static class ReviewStorage
{
    private static List<Review> _reviews = new List<Review>();

    public static void AddReview(Review review)
    {
        _reviews.Add(review);
    }

    public static List<Review> GetReviewsForProduct(int productId)
    {
        return _reviews.FindAll(r => r.ProductId == productId);
    }
}
