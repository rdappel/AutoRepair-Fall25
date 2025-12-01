namespace RDA.AutoRepair.BL.Test
{
    [TestClass]
    public class CustomerTest
    {
        [TestMethod]
        public void DefaultConstructorTest()
        {
            Customer customer = new Customer();
            Assert.IsNull(customer);
        }
    }
}