using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{

        public class Partner
        {
            public int Partner_ID { get; set; }
            public string PartnerName { get; set; }
            public string LegalAdress { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public int Rating { get; set; }
            public float Discount { get; set; }
            public int ProductRealized { get; set; }
        }

        public class WorkPosition
        {
            public int WorkPositionID { get; set; }
            public string WorkPositionName { get; set; }
            public decimal Salary { get; set; }
        }

        public class Employee
        {
            public int Employee_ID { get; set; }
            public string FullName { get; set; }
            public DateTime BirthDate { get; set; }
            public string PassportSeries { get; set; }
            public string PassportNumber { get; set; }
            public DateTime PassportIssueDate { get; set; }
            public string BankAccount { get; set; }
            public bool HaveFamily { get; set; }
            public string WorkPosition { get; set; }
            public string Password { get; set; }
        }

        public class Supplier
        {
            public int Supplier_ID { get; set; }
            public string SupplierName { get; set; }
            public string INN { get; set; }
        }

        public class Material
        {
            public int Material_ID { get; set; }
            public string MaterialType { get; set; }
            public string MaterialName { get; set; }
            public string SupplierName { get; set; }
            public int AmountInPackage { get; set; }
            public string MaterialDescription { get; set; }
            public decimal Price { get; set; }
            public string Unit { get; set; }
            public int MinAmount { get; set; }
            public int Amount { get; set; }
        }

        public class Product
        {
            public int Product_ID { get; set; }
            public string ProductType { get; set; }
            public string ProductName { get; set; }
            public string ProductDescription { get; set; }
            public decimal MinimalPrice { get; set; }
            public float PackageHeight { get; set; }
            public float PackageWidth { get; set; }
            public float PackageLength { get; set; }
            public float WeightNoPackage { get; set; }
            public float WeightWithPackage { get; set; }
            public string Standart { get; set; }
            public decimal SelfValue { get; set; }
            public TimeSpan ProductionTime { get; set; }
            public int PeopleAmount { get; set; }
        }

        public class Supply
        {
            public int Supply_ID { get; set; }
            public string SupplierName { get; set; }
            public int RecieverID { get; set; }
        }

        public class Request
        {
            public int Request_ID { get; set; }
            public int Partner_ID { get; set; }
            public DateTime RequestDate { get; set; }
            public DateTime Deadline { get; set; }
            public string RequestStatus { get; set; }
            public int ManagerID { get; set; }
            public decimal Price { get; set; }
        }
        public class ProductForRequest
        {
            public int Request_ID { get; set; }
            public int Product_ID { get; set; }
            public int ProductAmount { get; set; }
        }

        public class ProductMaterial
        {
            public int Product_ID { get; set; }
            public int Material_ID { get; set; }
            public int MaterialAmount { get; set; }
        }

        public class DeliveredMaterial
        {
            public int Material_ID { get; set; }
            public int Supply_ID { get; set; }
            public int MaterialAmount { get; set; }
        }
    public class SalesHistory
    {
        public int Request_ID { get; set; }
        public string PartnerName { get; set; }
        public string ProductName { get; set; }
        public int ProductAmount { get; set; }
        public DateTime RequestDate { get; set; }
        public decimal Price { get; set; } // Из таблицы Requests
        public string RequestStatus { get; set; }
    }

}
