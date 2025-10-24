using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class MaterialCalculator
    {
        // Словари для хранения коэффициентов типов продукции и процентов брака материалов
        private Dictionary<int, double> productTypeCoefficients;
        private Dictionary<int, double> materialDefectPercentages;

        public MaterialCalculator()
        {
            InitializeCoefficients();
        }

        /// <summary>
        /// Рассчитывает количество материала, необходимого для производства продукции
        /// </summary>
        /// <param name="productTypeId">Идентификатор типа продукции</param>
        /// <param name="materialTypeId">Идентификатор типа материала</param>
        /// <param name="productQuantity">Количество получаемой продукции</param>
        /// <param name="productParam1">Первый параметр продукции (вещественный, положительный)</param>
        /// <param name="productParam2">Второй параметр продукции (вещественный, положительный)</param>
        /// <returns>Количество необходимого материала с учетом брака или -1 при ошибке</returns>
        public int CalculateRequiredMaterial(int productTypeId, int materialTypeId,
                                           int productQuantity, double productParam1,
                                           double productParam2)
        {

            if (!IsValidInput(productTypeId, materialTypeId, productQuantity, productParam1, productParam2))
            {
                return -1;
            }

            try
            {

                if (!productTypeCoefficients.TryGetValue(productTypeId, out double productCoefficient))
                {
                    return -1; // Несуществующий тип продукции
                }

                if (!materialDefectPercentages.TryGetValue(materialTypeId, out double defectPercentage))
                {
                    return -1; // Несуществующий тип материала
                }

                // Рассчитываем количество материала на одну единицу продукции
                double materialPerUnit = productParam1 * productParam2 * productCoefficient;

                // Рассчитываем общее количество материала без учета брака
                double totalMaterialNeeded = materialPerUnit * productQuantity;

                // Увеличиваем количество материала с учетом процента брака
                double materialWithDefect = totalMaterialNeeded * (1 + defectPercentage / 100);

                // Округляем до целого числа в большую сторону (так как материал нельзя купить дробно)
                int requiredMaterial = (int)Math.Ceiling(materialWithDefect);

                return requiredMaterial;
            }
            catch (Exception)
            {
                return -1; // Любая ошибка расчета
            }
        }


        private bool IsValidInput(int productTypeId, int materialTypeId, int productQuantity,
                                 double productParam1, double productParam2)
        {
            // Проверка идентификаторов
            if (productTypeId <= 0 || materialTypeId <= 0)
                return false;

            // Проверка количества продукции
            if (productQuantity <= 0)
                return false;

            // Проверка параметров продукции (должны быть положительными)
            if (productParam1 <= 0 || productParam2 <= 0)
                return false;

            // Проверка на допустимые числовые значения
            if (double.IsNaN(productParam1) || double.IsInfinity(productParam1) ||
                double.IsNaN(productParam2) || double.IsInfinity(productParam2))
                return false;

            return true;
        }

        private void InitializeCoefficients()
        {
            // Инициализация коэффициентов типов продукции
            productTypeCoefficients = new Dictionary<int, double>
        {
            { 1, 1.2 },   // Тип продукции 1
            { 2, 1.5 },   // Тип продукции 2
            { 3, 0.8 },   // Тип продукции 3
            { 4, 1.1 },   // Тип продукции 4
            { 5, 1.3 }    // Тип продукции 5
        };

            // Инициализация процентов брака материалов
            materialDefectPercentages = new Dictionary<int, double>
        {
            { 1, 5.0 },   // Материал типа 1 - 5% брака
            { 2, 3.0 },   // Материал типа 2 - 3% брака
            { 3, 7.0 },   // Материал типа 3 - 7% брака
            { 4, 2.0 },   // Материал типа 4 - 2% брака
            { 5, 10.0 }   // Материал типа 5 - 10% брака
        };
        }


        public void AddProductType(int productTypeId, double coefficient)
        {
            if (productTypeId > 0 && coefficient > 0)
            {
                productTypeCoefficients[productTypeId] = coefficient;
            }
        }

        /// <summary>
        /// Метод для добавления нового типа материала (для расширения функциональности)
        /// </summary>
        public void AddMaterialType(int materialTypeId, double defectPercentage)
        {
            if (materialTypeId > 0 && defectPercentage >= 0)
            {
                materialDefectPercentages[materialTypeId] = defectPercentage;
            }
        }

        /// <summary>
        /// Метод для получения всех зарегистрированных типов продукции
        /// </summary>
        public Dictionary<int, double> GetProductTypes()
        {
            return new Dictionary<int, double>(productTypeCoefficients);
        }

        /// <summary>
        /// Метод для получения всех зарегистрированных типов материалов
        /// </summary>
        public Dictionary<int, double> GetMaterialTypes()
        {
            return new Dictionary<int, double>(materialDefectPercentages);
        }
    }
}
