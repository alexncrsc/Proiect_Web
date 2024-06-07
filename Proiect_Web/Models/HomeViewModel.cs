using System.Collections.Generic;
using YourNamespace.Models;

namespace Proiect_Web.Models
{
    public class HomeViewModel
    {
        public List<Product> TopSellingProducts { get; set; }
        public List<Product> RecentlyViewedProducts { get; set; }
    }
}
