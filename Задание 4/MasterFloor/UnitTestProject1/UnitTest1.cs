using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data.SqlClient;
using ClassLibrary1;
namespace UnitTestProject1
{
    [TestClass]
    public class DatabaseConnectionTests
    {
        public const string constr = "Data Source=ADCLG1;Initial Catalog=MasterFloorGorinov;Integrated Security=True;Encrypt=False";
        
        [TestMethod]
        public void GetAllEmployees()
        {

            EmployeeSQLCommands emMan = new EmployeeSQLCommands(constr);

            int countEmpl = emMan.GetAll().Count;

            Assert.AreEqual(3, countEmpl);
        }
        [TestMethod]
        public void DeletePartnerTest()
        {
            PartnerSQLCommands pMan = new PartnerSQLCommands(constr);
            int countPartners = pMan.GetAll().Count;
            if (countPartners > 0)
            {
                Partner p = pMan.GetById(1);
                string query = $"INSERT INTO PARTNERS VALUES ({p.Partner_ID},{p.PartnerName},{p.LegalAdress},{p.Email},{p.Phone},{p.Rating},{p.Discount},{p.ProductRealized})";

                pMan.DeleteById(1);

                Assert.AreEqual(countPartners - 1, pMan.GetAll().Count);
                SqlConnection connection = new SqlConnection(constr);
                connection.Open();
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                connection.Close();
            }

        }
    }
}
