
namespace RDA.AutoRepair.BL
{
    public class Car : Vehicle, ICleanable
    {
        // field
        private int year = 2000;

        // properties
        public int ID { get; set; }

        /// <summary>
        /// The year the car was manufactured
        /// </summary>
        /// <exception cref="InvalidYearException">Invalid Year</exception>
        public int Year
        {
            get { return year; }
            set
            {
                if (value < 1910)
                {
                    // error
                    throw new InvalidYearException(value);
                }
                else year = value;
            }
        }


        public CleaningType CleaningType { get; set; }

        public bool IsClean { get; set; } = false;

        public Car() { }

        public Car(string make, string model, int year)
        {
            Make = make;
            Model = model;
            Year = year;
        }

        public override string ToString()
        {
            return $"{Year} {Make} {Model}";
        }

        public void Clean()
        {
            IsClean = true;
        }
    }
}
