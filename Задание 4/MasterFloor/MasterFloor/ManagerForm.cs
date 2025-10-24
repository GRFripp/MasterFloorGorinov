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
    public partial class ManagerForm : Form
    {

        const string constr = "Data Source=ADCLG1;Initial Catalog=MasterFloorGorinov;Integrated Security=True;Encrypt=False";
        private FlowLayoutPanel cardsPanel;
        private Panel detailsPanel;
        private Panel headerPanel;
        private List<PartnerCard> partnerCards = new List<PartnerCard>();
        private PartnerSQLCommands partnerRepo;

        // Элементы для детальной информации
        private TextBox txtPartnerName;
        private TextBox txtLegalAddress;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private NumericUpDown numRating;
        private NumericUpDown numDiscount;
        private Label lblProductRealized;
        private Button btnSave;
        private Button btnDelete;

        private Partner currentPartner;
        private Button btnSalesHistory;
        private Button btnBackToLogin;
        private Button btnAddPartner;

        public ManagerForm()
        {
            InitializeComponent();
            partnerRepo = new PartnerSQLCommands(constr);
            SetupUI();
            LoadPartnerCards();
        }


        private void SetupUI()
        {
            this.Size = new Size(800, 600);
            this.Text = "Управление партнерами";

            btnBackToLogin = new Button();
            btnBackToLogin.Text = "← Выйти";
            btnBackToLogin.Size = new Size(80, 30);
            btnBackToLogin.Location = new Point(10, 10);
            btnBackToLogin.BackColor = Color.LightCoral;
            btnBackToLogin.Click += btnBackToLogin_Click;

            btnAddPartner = new Button();
            btnAddPartner.Text = "➕ Добавить партнера";
            btnAddPartner.Size = new Size(150, 30);
            btnAddPartner.Location = new Point(100, 10);
            btnAddPartner.BackColor = Color.LightGreen;
            btnAddPartner.Click += btnAddPartner_Click;

            headerPanel = new Panel();
            headerPanel.Size = new Size(980, 50);
            headerPanel.Location = new Point(10, 10);
            headerPanel.BorderStyle = BorderStyle.FixedSingle;
            headerPanel.BackColor = Color.LightGray;

            btnSalesHistory = new Button();
            btnSalesHistory.Text = "История реализации";
            btnSalesHistory.Size = new Size(180, 30);
            btnSalesHistory.Location = new Point(300, 10); // Расположена в headerPanel
            btnSalesHistory.BackColor = ColorTranslator.FromHtml("#67BA80"); // Фиолетовый
            btnSalesHistory.ForeColor = Color.White;
            btnSalesHistory.Click += btnSalesHistory_Click; // Обработчик клика

            headerPanel.Controls.AddRange(new Control[] {
            btnBackToLogin, btnAddPartner
        });
            headerPanel.Controls.Add(btnSalesHistory);
            // Панель для карточек (слева)
            cardsPanel = new FlowLayoutPanel();
            cardsPanel.Size = new Size(350, 520);
            cardsPanel.Location = new Point(10, 70);
            cardsPanel.AutoScroll = true; 
            cardsPanel.FlowDirection = FlowDirection.TopDown;
            cardsPanel.WrapContents = false;
            cardsPanel.BorderStyle = BorderStyle.FixedSingle;
            cardsPanel.BackColor = Color.White;

            cardsPanel.AutoScrollMargin = new Size(0, 10);
            cardsPanel.VerticalScroll.Visible = true;

            // Панель деталей (справа)
            detailsPanel = new Panel();
            
            detailsPanel.Size = new Size(600, 550);
            detailsPanel.Location = new Point(370, 60);
            detailsPanel.BorderStyle = BorderStyle.FixedSingle;
            detailsPanel.BackColor = Color.White;

            SetupDetailsPanel();

            this.Controls.AddRange(new Control[] {
            headerPanel, cardsPanel, detailsPanel
        });
        }
        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            if (currentPartner == null)
            {
                MessageBox.Show("Выберите партнера для просмотра истории реализации!", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Открываем форму истории реализации
            using (var salesHistoryForm = new SalesHistoryForm(currentPartner))
            {
                salesHistoryForm.ShowDialog();
            }
        }
        private void SetupDetailsPanel()
        {
            var labelY = 20;
            var controlY = 45;
            var spacing = 45;

            // Название партнера
            var lblName = new Label { Text = "Название партнера:", Location = new Point(20, labelY), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtPartnerName = new TextBox { Location = new Point(20, controlY), Size = new Size(300, 25), Font = new Font("Segoe UI", 10) };

            // Юридический адрес
            var lblAddress = new Label { Text = "Юридический адрес:", Location = new Point(20, labelY + spacing), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtLegalAddress = new TextBox { Location = new Point(20, controlY + spacing), Size = new Size(300, 25), Font = new Font("Segoe UI", 10) };

            // Email
            var lblEmail = new Label { Text = "Email:", Location = new Point(20, labelY + spacing * 2), AutoSize = true , Font = new Font("Segoe UI", 10) };
            txtEmail = new TextBox { Location = new Point(20, controlY + spacing * 2), Size = new Size(300, 25), Font = new Font("Segoe UI", 10) };

            // Телефон
            var lblPhone = new Label { Text = "Телефон:", Location = new Point(20, labelY + spacing * 3), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtPhone = new TextBox { Location = new Point(20, controlY + spacing * 3), Size = new Size(300, 25), Font = new Font("Segoe UI", 10) };

            // Рейтинг
            var lblRating = new Label { Text = "Рейтинг:", Location = new Point(20, labelY + spacing * 4), AutoSize = true, Font = new Font("Segoe UI", 10) };
            numRating = new NumericUpDown { Location = new Point(20, controlY + spacing * 4), Size = new Size(80, 25), Minimum = 0, Maximum = 100000000 };

            // Скидка
            var lblDiscount = new Label { Text = "Скидка (%):", Location = new Point(120, labelY + spacing * 4), AutoSize = true, Font = new Font("Segoe UI", 10) };
            numDiscount = new NumericUpDown { Location = new Point(120, controlY + spacing * 4), Size = new Size(80, 25), Minimum = 0, Maximum = 100, Font = new Font("Segoe UI", 10) };

            // Реализовано продуктов
            var lblProducts = new Label { Text = "Реализовано продуктов:", Location = new Point(20, labelY + spacing * 5), AutoSize = true, Font = new Font("Segoe UI", 10) };
            lblProductRealized = new Label { Text = "0", Location = new Point(20, controlY + spacing * 5), AutoSize = true, Font = new Font("Segoe UI", 10) };

            // Кнопки
            btnSave = new Button { Text = "Сохранить изменения", Font = new Font("Segoe UI", 10), Location = new Point(20, controlY + spacing * 6), Size = new Size(150, 35), BackColor = ColorTranslator.FromHtml("#67BA80") };
            btnSave.Click += btnSave_Click;

            btnDelete = new Button { Text = "Удалить партнера", Font = new Font("Segoe UI", 10),Location = new Point(180, controlY + spacing * 6), Size = new Size(150, 35), BackColor = ColorTranslator.FromHtml("#67BA80") };
            btnDelete.Click += btnDelete_Click;

            // Добавляем все элементы на панель деталей
            detailsPanel.Controls.AddRange(new Control[] {
            lblName, txtPartnerName,
            lblAddress, txtLegalAddress,
            lblEmail, txtEmail,
            lblPhone, txtPhone,
            lblRating, numRating,
            lblDiscount, numDiscount,
            lblProducts, lblProductRealized,
            btnSave, btnDelete
        });

            // Изначально скрываем панель деталей
            detailsPanel.Visible = false;
        }

        private void LoadPartnerCards()
        {
            cardsPanel.Controls.Clear();
            partnerCards.Clear();

            var partners = partnerRepo.GetAll(); //Модуль 1

            foreach (var partner in partners)
            {
                var card = new PartnerCard(partner);
                card.OnPartnerSelected += Card_OnPartnerSelected;

                partnerCards.Add(card);
                cardsPanel.Controls.Add(card.CardPanel);
            }
        }

        private void Card_OnPartnerSelected(Partner partner)
        {
            // Сбрасываем выделение у всех карточек
            foreach (var card in partnerCards)
            {
                card.DeselectCard();
            }

            // Устанавливаем данные в панель деталей
            currentPartner = partner;
            ShowPartnerDetails(partner);
        }

        private void ShowPartnerDetails(Partner partner)
        {
            detailsPanel.Visible = true;

            txtPartnerName.Text = partner.PartnerName;
            txtLegalAddress.Text = partner.LegalAdress;
            txtEmail.Text = partner.Email ?? "";
            txtPhone.Text = partner.Phone ?? "";
            numRating.Value = partner.Rating;
            numDiscount.Value = (decimal)partner.Discount;
            lblProductRealized.Text = partner.ProductRealized.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentPartner == null) return;

            try
            {
                // Обновляем данные партнера
                currentPartner.PartnerName = txtPartnerName.Text;
                currentPartner.LegalAdress = txtLegalAddress.Text;
                currentPartner.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text;
                currentPartner.Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text;
                currentPartner.Rating = (int)numRating.Value;
                currentPartner.Discount = (float)numDiscount.Value;

                bool success = partnerRepo.Update(currentPartner);

                if (success)
                {
                    MessageBox.Show("Данные сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPartnerCards(); // Обновляем карточки
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentPartner == null) return;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить партнера '{currentPartner.PartnerName}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = partnerRepo.DeleteById(currentPartner.Partner_ID);
                    if (success)
                    {
                        MessageBox.Show("Партнер удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        detailsPanel.Visible = false;
                        LoadPartnerCards();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Вы уверены, что хотите выйти в окно авторизации?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Закрываем текущую форму и открываем форму авторизации
                this.Hide();
                var loginForm = new AutorizeForm();
                loginForm.Closed += (s, args) => this.Close();
                loginForm.Show();
            }
        }
        private void btnAddPartner_Click(object sender, EventArgs e)
        {
            // Открываем форму создания партнера
            using (var createPartnerForm = new CreatePartnerForm())
            {
                if (createPartnerForm.ShowDialog() == DialogResult.OK)
                {
                    // После успешного создания обновляем список карточек
                    LoadPartnerCards();
                    MessageBox.Show("Партнер успешно добавлен!", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }

}
