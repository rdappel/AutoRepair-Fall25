
namespace RDA.AutoRepair.BL.Test
{
    [TestClass]
    public class CarTest
    {
        [TestMethod]
        public void DefaultConstructorTest()
        {
            Car car = new Car();
            Assert.IsNotNull(car);
        }

        [TestMethod]
        public void MakeModelYearConstructorTest()
        {
            Car car = new Car("Ford", "Mustang", 2000);
            Assert.IsNotNull(car);
        }
    }
}
