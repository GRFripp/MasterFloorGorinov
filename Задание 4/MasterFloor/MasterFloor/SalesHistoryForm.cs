using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MasterFloor
{
    public partial class SalesHistoryForm : Form
    {
        const string constr = "Data Source=ADCLG1;Initial Catalog=MasterFloorGorinov;Integrated Security=True;Encrypt=False";
        private Partner currentPartner;
        private SalesHistoryRepository salesRepo;
        private DataGridView dataGridViewSales;
        private Label lblPartnerInfo;
        private Label lblTotalStats;
        private Button btnBack;
        private Panel headerPanel;

        public SalesHistoryForm(Partner partner)
        {
            InitializeComponent();
            currentPartner = partner;
            salesRepo = new SalesHistoryRepository(constr);
            SetupUI();
            LoadSalesHistory();
        }

        private void SetupUI()
        {
            this.Size = new Size(1000, 600);
            this.Text = $"История реализации - {currentPartner.PartnerName}";
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ColorTranslator.FromHtml("#F4E8D3");

            // Верхняя панель
            headerPanel = new Panel();
            headerPanel.Size = new Size(980, 80);
            headerPanel.Location = new Point(10, 10);
            headerPanel.BackColor = ColorTranslator.FromHtml("#67BA80");
            headerPanel.ForeColor = Color.White;
            

            // Информация о партнере
            lblPartnerInfo = new Label();
            lblPartnerInfo.Text = $"История реализации: {currentPartner.PartnerName}";
            lblPartnerInfo.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblPartnerInfo.ForeColor = Color.White;
            lblPartnerInfo.Location = new Point(20, 15);
            lblPartnerInfo.AutoSize = true;

            // Статистика
            lblTotalStats = new Label();
            lblTotalStats.Font = new Font("Segoe UI", 10);
            lblTotalStats.ForeColor = Color.White;
            lblTotalStats.Location = new Point(20, 45);
            lblTotalStats.AutoSize = true;

            // Кнопка возврата
            btnBack = new Button();
            btnBack.Text = "← Назад к партнерам";
            btnBack.Size = new Size(150, 35);
            btnBack.Location = new Point(800, 20);
            btnBack.BackColor = ColorTranslator.FromHtml("#E74C3C");
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Click += btnBack_Click;

            headerPanel.Controls.AddRange(new Control[] {
            lblPartnerInfo, lblTotalStats, btnBack
        });

            // Таблица истории продаж
            dataGridViewSales = new DataGridView();
            dataGridViewSales.Size = new Size(980, 470);
            dataGridViewSales.Location = new Point(10, 100);
            dataGridViewSales.BackgroundColor = Color.White;
            dataGridViewSales.BorderStyle = BorderStyle.FixedSingle;
            dataGridViewSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSales.ReadOnly = true;
            dataGridViewSales.RowHeadersVisible = false;
            dataGridViewSales.AllowUserToAddRows = false;

            // Настраиваем колонки
            dataGridViewSales.Columns.Add("RequestDate", "Дата заявки");
            dataGridViewSales.Columns.Add("ProductName", "Наименование продукции");
            dataGridViewSales.Columns.Add("ProductAmount", "Количество");
            dataGridViewSales.Columns.Add("Price", "Сумма");
            dataGridViewSales.Columns.Add("RequestStatus", "Статус");
            dataGridViewSales.Columns.Add("Request_ID", "№ Заявки");

            // Форматирование колонок
            dataGridViewSales.Columns["RequestDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dataGridViewSales.Columns["Price"].DefaultCellStyle.Format = "C2";
            dataGridViewSales.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewSales.Columns["ProductAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewSales.Columns["Request_ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Ширина колонок
            dataGridViewSales.Columns["RequestDate"].Width = 100;
            dataGridViewSales.Columns["ProductAmount"].Width = 80;
            dataGridViewSales.Columns["Price"].Width = 100;
            dataGridViewSales.Columns["RequestStatus"].Width = 100;
            dataGridViewSales.Columns["Request_ID"].Width = 80;

            this.Controls.AddRange(new Control[] { headerPanel, dataGridViewSales });
        }

        private void LoadSalesHistory()
        {
            dataGridViewSales.Rows.Clear();

            var salesHistory = salesRepo.GetSalesHistoryByPartner(currentPartner.Partner_ID);
            var stats = salesRepo.GetPartnerStats(currentPartner.Partner_ID);

            // Заполняем таблицу
            foreach (var sale in salesHistory)
            {
                dataGridViewSales.Rows.Add(
                    sale.RequestDate,
                    sale.ProductName,
                    sale.ProductAmount,
                    sale.Price,
                    sale.RequestStatus,
                    sale.Request_ID
                );
            }

            // Обновляем статистику
            lblTotalStats.Text = $"Всего заявок: {stats.TotalRequests} | " +
                               $"Товаров: {stats.TotalProducts} | " +
                               $"Общая сумма: {stats.TotalRevenue:C2}";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
