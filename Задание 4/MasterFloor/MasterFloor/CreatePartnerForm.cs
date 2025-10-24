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
    public partial class CreatePartnerForm : Form
    {
        private PartnerSQLCommands partnerRepo;
        const string constr = "Data Source=ADCLG1;Initial Catalog=MasterFloorGorinov;Integrated Security=True;Encrypt=False";
        private TextBox txtPartnerName;
        private TextBox txtLegalAddress;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private NumericUpDown numRating;
        private NumericUpDown numProductRealized;
        private Button btnCreate;
        private Button btnCancel;

        public CreatePartnerForm()
        {
            InitializeComponent();
            partnerRepo = new PartnerSQLCommands(constr);
            SetupForm();
        }

        private void SetupForm()
        {
            this.Size = new Size(400, 350);
            this.Text = "Добавление нового партнера";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var labelY = 20;
            var controlY = 45;
            var spacing = 45;

            // Заголовок
            var lblTitle = new Label
            {
                Text = "Добавление нового партнера",
                Location = new Point(20, 10),
                AutoSize = true,
                Font = new Font("Arial", 12, FontStyle.Bold)
            };

            // Название партнера
            var lblName = new Label { Text = "Название партнера *:", Location = new Point(20, labelY), AutoSize = true };
            txtPartnerName = new TextBox { Location = new Point(20, controlY), Size = new Size(300, 25) };

            // Юридический адрес
            var lblAddress = new Label { Text = "Юридический адрес *:", Location = new Point(20, labelY + spacing), AutoSize = true };
            txtLegalAddress = new TextBox { Location = new Point(20, controlY + spacing), Size = new Size(300, 25) };

            // Email
            var lblEmail = new Label { Text = "Email:", Location = new Point(20, labelY + spacing * 2), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(20, controlY + spacing * 2), Size = new Size(300, 25) };

            // Телефон
            var lblPhone = new Label { Text = "Телефон:", Location = new Point(20, labelY + spacing * 3), AutoSize = true };
            txtPhone = new TextBox { Location = new Point(20, controlY + spacing * 3), Size = new Size(300, 25) };

            // Рейтинг
            var lblRating = new Label { Text = "Рейтинг:", Location = new Point(20, labelY + spacing * 4), AutoSize = true };
            numRating = new NumericUpDown
            {
                Location = new Point(20, controlY + spacing * 4),
                Size = new Size(80, 25),
                Value = 0,
                Minimum = -1000000,
                Maximum = 1000000,
                DecimalPlaces = 0
            };

            // Количество реализованной продукции
            var lblProducts = new Label { Text = "Реализовано продуктов:", Location = new Point(120, labelY + spacing * 4), AutoSize = true };
            numProductRealized = new NumericUpDown
            {
                Location = new Point(120, controlY + spacing * 4),
                Size = new Size(100, 25),
                Value = 0,
                Minimum = 0,
                Maximum = 10000000,
                DecimalPlaces = 0
            };

            // Кнопки
            btnCreate = new Button
            {
                Text = "✅ Создать партнера",
                Location = new Point(20, controlY + spacing * 5),
                Size = new Size(150, 35),
                BackColor = Color.LightGreen
            };
            btnCreate.Click += btnCreate_Click;

            btnCancel = new Button
            {
                Text = "❌ Отмена",
                Location = new Point(180, controlY + spacing * 5),
                Size = new Size(150, 35),
                BackColor = Color.LightCoral
            };
            btnCancel.Click += btnCancel_Click;

            this.Controls.AddRange(new Control[] {
            lblTitle,
            lblName, txtPartnerName,
            lblAddress, txtLegalAddress,
            lblEmail, txtEmail,
            lblPhone, txtPhone,
            lblRating, numRating,
            lblProducts, numProductRealized,
            btnCreate, btnCancel
        });
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (!ValidateData()) return;

            try
            {
                // Получаем следующий доступный ID
                int nextId = GetNextPartnerId();

                var newPartner = new Partner
                {
                    Partner_ID = nextId,
                    PartnerName = txtPartnerName.Text.Trim(),
                    LegalAdress = txtLegalAddress.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                    Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                    Rating = (int)numRating.Value,
                    ProductRealized = (int)numProductRealized.Value
                    // Discount рассчитывается автоматически в репозитории
                };

                bool success = partnerRepo.Create(newPartner);

                if (success)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании партнера: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtPartnerName.Text))
            {
                MessageBox.Show("Введите название партнера!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPartnerName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLegalAddress.Text))
            {
                MessageBox.Show("Введите юридический адрес!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLegalAddress.Focus();
                return false;
            }

            return true;
        }

        private int GetNextPartnerId()
        {
            var partners = partnerRepo.GetAll();
            return partners.Any() ? partners.Max(p => p.Partner_ID) + 1 : 1;
        }
    }
}
