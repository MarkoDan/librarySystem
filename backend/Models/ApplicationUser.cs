using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Personal Info

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Gender { get; set; }

        [MaxLength(255)]
        public string Address { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }

        public DateTime DateOfBirth { get; set; }

        [Range(0, 10)]
        public int BorrowLimit { get; set; } = 10;

        // Calculated property so we don't have to store Age in the DB
        public int Age
        {
            get
            {
                var today = DateTime.UtcNow.Date;
                int age = today.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        //Member Info
        [MaxLength(50)]
        public string? LibraryCardNumber { get; set; }
        public DateTime MembershipDate { get; set; } = DateTime.UtcNow;

        [Range(0, 100)]
        public int MemberScore { get; set; } = 100;

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }

        //Relationships
        public ICollection<BorrowedItem> BorrowedItems { get; set; } = new List<BorrowedItem>();
        public ICollection<WishlistItem> Wishlist { get; set; } = new List<WishlistItem>();

        public void DeductScore(LoanStatus reason, int daysOverdue = 0)
        {
            int penalty = 0;

            if (reason == LoanStatus.Overdue)
            {
                //Reduce score by 5  for each day past due
                int dailyPenalty = daysOverdue * 5;

                //Safety cap: max penalty for a single overdue item is 25
                penalty = Math.Min(dailyPenalty, 25);
            }

            else if (reason == LoanStatus.Lost)
                penalty = 15;

            else if (reason == LoanStatus.Damaged)
                penalty = 10;

            MemberScore = Math.Max(0, MemberScore - penalty);
                
        }

    }
}
