using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.ComponentModel;

namespace ClassLibrary1
{
    public class CommonSQLCommands<T> where T : class, new()
    {
        public readonly string conString;
        public readonly string tableName;

        public CommonSQLCommands(string cString, string tableName)
        {
            this.conString = cString;
            this.tableName = tableName;
        }

        public string GetIdName()
        {
            string idName;
            switch(tableName) 
            {
                case ("PARTNERS"):
                    idName = "Partner_ID";
                    break;
                case ("REQUESTS"):
                    idName = "Request_ID";
                    break;
                case ("SUPPLIERS"):
                    idName = "Supplier_ID";
                    break;
                case ("SUPPLIES"):
                    idName = "Supply_ID";
                    break;
                case ("PRODUCTS"):
                    idName = "Product_ID";
                    break;
                case ("MATERIALS"):
                    idName = "Material_ID";
                    break;
                case ("EMPLOYEES"):
                    idName = "Employee_ID";
                    break;
                case ("WORKPOSITIONS"):
                    idName = "WorkPosition_ID";
                    break;
                default:
                    idName = tableName+"_ID";
                    break;
            }
            ;
            return idName;
        }
        public TEntity Mapper<TEntity>(SqlDataReader reader) where TEntity: new()
        {
            var entity = new TEntity(); 
            var properties = typeof(TEntity).GetProperties();

            foreach (var property in properties)
            {
                try
                {
                    if (reader[property.Name] != DBNull.Value)
                    {
                        property.SetValue(entity, reader[property.Name]);
                    }
                }
                catch (Exception ex) { 
                    Console.WriteLine($"Ошибка маппинга {property.Name}:{ex.Message}! СТОП! НОЛЬ! НОЛЬ! НОЛЬ!");
                }
            }
            return entity;
        }
        /*Удалить*/
        public bool DeleteById(int id)
        {
            string sqlQuery = $"DELETE FROM {tableName} WHERE {GetIdName()}=@Id";
            bool strTouched;
            SqlConnection con = new SqlConnection(conString);
            con.Open();
            SqlCommand deleteCommand = new SqlCommand(sqlQuery, con);
            deleteCommand.Parameters.AddWithValue("@Id", id);
            
            if (deleteCommand.ExecuteNonQuery() > 0) strTouched = true;
            else strTouched = false;
            
            con.Close();
            return strTouched;
        }

        /*Выбрать все записи*/
        public List<T> GetAll()
        {
            List<T> list = new List<T>();
            string sqlQuery = $"SELECT * FROM {tableName}";
            SqlConnection con = new SqlConnection(conString) ;
            con.Open();
            SqlCommand selectCommand= new SqlCommand(sqlQuery, con);
            SqlDataReader reader = selectCommand.ExecuteReader();
            while (reader.Read()) 
            {
                list.Add(Mapper<T>(reader));
            }
            con.Close();
            return list;
        }
        public T GetById(int id)
        {

            string sqlQuery = $"Select * from {tableName} where {GetIdName()}=@Id";
            SqlConnection con = new SqlConnection( conString) ;
            con.Open();
            SqlCommand getOneCommand = new SqlCommand(sqlQuery, con);
            getOneCommand.Parameters.AddWithValue("@Id", id);
            var reader = getOneCommand.ExecuteReader();
            if (reader.Read())
            {
                var t = Mapper<T>(reader);
                con.Close();
                return t;
            }
            
            else return null;
        }


    }
    public class EmployeeSQLCommands : CommonSQLCommands<Employee>
    {
        public EmployeeSQLCommands(string cString):base(cString, "EMPLOYEES")
        {
        }
        public string GetWorkPosition(string login)
        {
            string sqlQuery = $"Select WorkPositionName from {tableName} inner join WORKPOSITIONS on EMPLOYEES.workPosition = WORKPOSITIONS.WorkPositionName where fullName=@Id";
            string value;
            SqlConnection con = new SqlConnection(conString);
            con.Open();
            SqlCommand getOneCommand = new SqlCommand(sqlQuery, con);
            getOneCommand.Parameters.AddWithValue("@Id", login);
            value = (string)getOneCommand.ExecuteScalar();
            con.Close();
            return value;
        }
        public bool EmployeeExist(string login)
        {
            bool exist;
            string sqlQuery = "SELECT CASE WHEN EXISTS (SELECT 1 FROM EMPLOYEES WHERE fullName = @EmployeeId) THEN 1 ELSE 0 END"; 
            SqlConnection con = new SqlConnection(conString);
            con.Open();
            SqlCommand getOneCommand = new SqlCommand( sqlQuery, con);
            getOneCommand.Parameters.AddWithValue("@EmployeeID", login);
            if ((int)getOneCommand.ExecuteScalar() == 1) exist = true;
            else exist =false;
            con.Close();
            return exist;
        }
        public bool CheckPassword(string login, string password)
        {
            bool exist;
            string sqlQuery = "SELECT CASE WHEN EXISTS (SELECT password FROM EMPLOYEES WHERE password = @Password and fullName=@Login) THEN 1 ELSE 0 END";
            SqlConnection con = new SqlConnection(conString);
            con.Open();
            SqlCommand getOneCommand = new SqlCommand(sqlQuery, con);
            getOneCommand.Parameters.AddWithValue("@Password", password);
            getOneCommand.Parameters.AddWithValue("@Login", login);
            if ((int)getOneCommand.ExecuteScalar() == 1) exist = true;
            else exist = false;
            con.Close();
            return exist;
        }
    }
    public class PartnerSQLCommands : CommonSQLCommands<Partner>
    {
        public PartnerSQLCommands(string cString) : base(cString, "PARTNERS")
        {
        }

        private int ExecuteNonQuery(string sql, SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(conString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
        public bool Update(Partner partner)
        {
            string sql = @"
            UPDATE Partners 
            SET 
                partnerName = @PartnerName,
                legalAdress = @LegalAdress,
                email = @Email,
                phone = @Phone,
                rating = @Rating,
                discount = @Discount,
                productRealized = @ProductRealized
            WHERE Partner_ID = @Partner_ID";

            try
            {
                using (var connection = new SqlConnection(conString))
                using (var command = new SqlCommand(sql, connection))
                {
                    // Автоматически рассчитываем скидку на основе количества продукции
                    float calculatedDiscount = CalculateDiscount(partner.ProductRealized);

                    command.Parameters.AddWithValue("@PartnerName", partner.PartnerName);
                    command.Parameters.AddWithValue("@LegalAdress", partner.LegalAdress);
                    command.Parameters.AddWithValue("@Email", (object)partner.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Phone", (object)partner.Phone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Rating", partner.Rating); // Любое значение
                    command.Parameters.AddWithValue("@Discount", calculatedDiscount); // Автоматический расчет
                    command.Parameters.AddWithValue("@ProductRealized", partner.ProductRealized);
                    command.Parameters.AddWithValue("@Partner_ID", partner.Partner_ID);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении партнера: {ex.Message}", ex);
            }
        }
        private float CalculateDiscount(int productRealized)
        {
            if (productRealized < 10000)
            {
                return 0.0f;      // до 10000 – 0%
            }
            else if (productRealized < 50000)
            {
                return 5.0f;      // от 10000 до 50000 – 5%
            }
            else if (productRealized < 300000)
            {
                return 10.0f;     // от 50000 до 300000 – 10%
            }
            else
            {
                return 15.0f;     // более 300000 – 15%
            }
        }
        public bool UpdateProductRealized(int partnerId, int newProductRealized)
        {
            string sql = @"
            UPDATE Partners 
            SET 
                productRealized = @ProductRealized,
                discount = @Discount
            WHERE Partner_ID = @Partner_ID";

            try
            {
                using (var connection = new SqlConnection(conString))
                using (var command = new SqlCommand(sql, connection))
                {
                    // Автоматически рассчитываем новую скидку
                    float newDiscount = CalculateDiscount(newProductRealized);

                    command.Parameters.AddWithValue("@ProductRealized", newProductRealized);
                    command.Parameters.AddWithValue("@Discount", newDiscount);
                    command.Parameters.AddWithValue("@Partner_ID", partnerId);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении количества продукции: {ex.Message}", ex);
            }
        }
        public bool AddProductRealized(int partnerId, int additionalProducts)
        {
            // Сначала получаем текущее количество
            var partner = GetById(partnerId);
            if (partner == null) return false;

            int newTotal = partner.ProductRealized + additionalProducts;
            return UpdateProductRealized(partnerId, newTotal);
        }
        public bool Create(Partner partner)
        {
            string sql = @"
            INSERT INTO Partners (
                Partner_ID, partnerName, legalAdress, email, phone, 
                rating, discount, productRealized
            ) VALUES (
                @Partner_ID, @PartnerName, @LegalAdress, @Email, @Phone,
                @Rating, @Discount, @ProductRealized
            )";

            try
            {
                using (var connection = new SqlConnection(conString))
                using (var command = new SqlCommand(sql, connection))
                {
                    float calculatedDiscount = CalculateDiscount(partner.ProductRealized);

                    command.Parameters.AddWithValue("@Partner_ID", partner.Partner_ID);
                    command.Parameters.AddWithValue("@PartnerName", partner.PartnerName);
                    command.Parameters.AddWithValue("@LegalAdress", partner.LegalAdress);
                    command.Parameters.AddWithValue("@Email", (object)partner.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Phone", (object)partner.Phone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Rating", partner.Rating);
                    command.Parameters.AddWithValue("@Discount", calculatedDiscount);
                    command.Parameters.AddWithValue("@ProductRealized", partner.ProductRealized);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при создании партнера: {ex.Message}", ex);
            }
        }
    }
    public class SalesHistoryRepository
    {
        private readonly string _connectionString;

        public SalesHistoryRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Получить историю реализации для конкретного партнера
        public List<SalesHistory> GetSalesHistoryByPartner(int partnerId)
        {
            var history = new List<SalesHistory>();
            string sql = @"
            SELECT 
                r.Request_ID,
                p.PartnerName,
                prod.ProductName,
                pr.productAmount,
                r.requestDate,
                r.price,
                r.requestStatus
            FROM REQUESTS r
            INNER JOIN PARTNERS p ON r.Partner_ID = p.Partner_ID
            INNER JOIN PRODUCTSFORREQUESTS pr ON r.Request_ID = pr.Request_ID
            INNER JOIN PRODUCTS prod ON pr.Product_ID = prod.Product_ID
            WHERE r.Partner_ID = @PartnerId
            ORDER BY r.requestDate DESC";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@PartnerId", partnerId);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        history.Add(new SalesHistory
                        {
                            Request_ID = (int)reader["Request_ID"],
                            PartnerName = (string)reader["PartnerName"],
                            ProductName = (string)reader["ProductName"],
                            ProductAmount = (int)reader["productAmount"],
                            RequestDate = (DateTime)reader["requestDate"],
                            Price = (decimal)reader["price"],
                            RequestStatus = (string)reader["requestStatus"]
                        });
                    }
                }
            }
            return history;
        }

        // Получить общую статистику по партнеру
        public (int TotalRequests, int TotalProducts, decimal TotalRevenue) GetPartnerStats(int partnerId)
        {
            string sql = @"
            SELECT 
                COUNT(DISTINCT r.Request_ID) as TotalRequests,
                SUM(pr.productAmount) as TotalProducts,
                SUM(r.price) as TotalRevenue
            FROM REQUESTS r
            JOIN PRODUCTSFORREQUESTS pr ON r.Request_ID = pr.Request_ID
            WHERE r.Partner_ID = @PartnerId AND r.requestStatus = 'Completed'";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@PartnerId", partnerId);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int totalRequests = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                        int totalProducts = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                        decimal totalRevenue = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2);
                        return (totalRequests, totalProducts, totalRevenue);
                    }
                }
            }
            return (0, 0, 0);
        }

        // Получить все продукты для выпадающего списка
        public List<Product> GetAvailableProducts()
        {
            var products = new List<Product>();
            string sql = "SELECT Product_ID, ProductName, MinimalPrice FROM PRODUCTS";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            Product_ID = (int)(int)reader["Product_ID"],
                            ProductName = (string)reader["ProductName"],
                            MinimalPrice = (decimal)reader["MinimalPrice"]
                        });
                    }
                }
            }
            return products;
        }
    }
}
