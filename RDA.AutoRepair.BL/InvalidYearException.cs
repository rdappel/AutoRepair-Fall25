
namespace RDA.AutoRepair.BL
{
    public class InvalidYearException : Exception
    {
        public int IncorrectYear { get; set; }

        public InvalidYearException()
            : base("Year must be 1910+")
        { }

        public InvalidYearException(int incorrectYear)
            : base("Year must be 1910+")
        {
            IncorrectYear = incorrectYear;
        }   
    }
}
