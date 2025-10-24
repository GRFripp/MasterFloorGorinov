using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace ClassLibrary1.Tests
{
    [TestClass]
    public class DatabaseConnectionTests
    {
        public const string constr = "Data Source=ADCLG1;Initial Catalog=MasterFloorGorinov;Integrated Security=True;Encrypt=False";

        /*Позитивное тестирование*/
        [TestMethod]
        public void GetAllEmployees()
        {

            EmployeeSQLCommands emMan = new EmployeeSQLCommands(constr);

            int countEmpl = emMan.GetAll().Count;

            Assert.AreEqual(3, countEmpl);
        }
        [TestMethod]
        public void GetPartnerTest()
        {
            PartnerSQLCommands pMan = new PartnerSQLCommands(constr);
                Partner p = pMan.GetById(1);
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            string query = $"Select partnerName from PARTNERS where PARTNER_ID=@Id";
            SqlCommand getOneCommand = new SqlCommand(query, con);
            getOneCommand.Parameters.AddWithValue("@Id", 1);
            var reader = getOneCommand.ExecuteScalar();
            con.Close();
            Assert.AreEqual(reader,p.PartnerName);
        }
        [TestMethod]
        public void UpdateTest()
        {
            PartnerSQLCommands pMan = new PartnerSQLCommands(constr);
            Partner p = pMan.GetById(1);
            string oldPhone = p.Phone;
            p.Phone = "89111257530";
            pMan.Update(p);
            p = pMan.GetById(1);
            Assert.AreNotEqual(oldPhone, p.Phone);
            p.Phone = oldPhone;
            pMan.Update(p);
            Assert.AreEqual(oldPhone, p.Phone);
        }



        /*Негативное тестирование*/
        [TestMethod]
        public void CheckWorkerExist()
        {
            EmployeeSQLCommands eMan = new EmployeeSQLCommands(constr);

            Assert.IsFalse(eMan.EmployeeExist("Зубенко Михаил Петрович"));
        }
        [TestMethod]
        public void CreatePartnerWithNullName()
        {
            PartnerSQLCommands pMan = new PartnerSQLCommands(constr);
            Partner P = pMan.GetById(1);
            P.PartnerName = null;
            Assert.ThrowsException<Exception>(() => pMan.Create(P));
        }
        [TestMethod]
        public void DeleteById_IntegrationTest_WithInvalidParameters()
        {
            // Arrange
            var repository = new PartnerSQLCommands(constr);

            // Попытка удалить запись, на которую есть ссылки из других таблиц
            // (если в БД есть foreign key constraints)
            int idWithReferences = 1; // ID, на который ссылаются другие таблицы

            // Act & Assert
            // Может выбросить исключение из-за violation of FOREIGN KEY constraint
            Assert.ThrowsException<SqlException>(() => repository.DeleteById(idWithReferences));
        }
    }
}