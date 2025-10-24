using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace ClassLibrary1
{
    public class PartnerCard
    {
        public Panel CardPanel { get; private set; }
        private Partner partnerData;
        private bool isSelected = false;

        // Событие при выборе карточки
        public event Action<Partner> OnPartnerSelected;

        public PartnerCard(Partner partnerData)
        {
            this.partnerData = partnerData;
            CreateCard();
            SetupHoverEffects();
        }

        private void CreateCard()
        {
            CardPanel = new Panel();
            CardPanel.Size = new Size(250, 120);
            CardPanel.BorderStyle = BorderStyle.FixedSingle;
            CardPanel.BackColor = Color.White;
            CardPanel.Padding = new Padding(8);
            CardPanel.Margin = new Padding(5);
            CardPanel.Cursor = Cursors.Hand;

            // Верхняя строка: Тип | Наименование партнера
            var headerPanel = new Panel();
            headerPanel.Size = new Size(230, 20);
            headerPanel.Location = new Point(5, 5);

            var typeLabel = new Label();
            typeLabel.Text = "Тип |";
            typeLabel.Location = new Point(0, 0);
            typeLabel.Font = new Font("Arial", 9, FontStyle.Bold);
            typeLabel.AutoSize = true;
            typeLabel.ForeColor = Color.Gray;

            var nameLabel = new Label();
            nameLabel.Text = partnerData.PartnerName;
            nameLabel.Location = new Point(35, 0);
            nameLabel.Font = new Font("Arial", 9, FontStyle.Bold);
            nameLabel.AutoSize = true;

            headerPanel.Controls.Add(typeLabel);
            headerPanel.Controls.Add(nameLabel);

            // Директор (используем LegalAdress как должность)
            var directorLabel = new Label();
            directorLabel.Text = partnerData.LegalAdress; // Используем это поле для должности
            directorLabel.Location = new Point(5, 30);
            directorLabel.Size = new Size(230, 15);
            directorLabel.Font = new Font("Arial", 9);

            // Телефон
            var phoneLabel = new Label();
            phoneLabel.Text = partnerData.Phone ?? "+7 ___ ___ __ __";
            phoneLabel.Location = new Point(5, 50);
            phoneLabel.Size = new Size(230, 15);
            phoneLabel.Font = new Font("Arial", 9);

            // Рейтинг
            var ratingLabel = new Label();
            ratingLabel.Text = $"Рейтинг: {partnerData.Rating}";
            ratingLabel.Location = new Point(5, 70);
            ratingLabel.Size = new Size(230, 15);
            ratingLabel.Font = new Font("Arial", 9, FontStyle.Bold);

            // Добавляем все элементы на основную панель
            CardPanel.Controls.Add(headerPanel);
            CardPanel.Controls.Add(directorLabel);
            CardPanel.Controls.Add(phoneLabel);
            CardPanel.Controls.Add(ratingLabel);

            var discountLabel = new Label();
            discountLabel.Text = $"{partnerData.Discount}%";
            discountLabel.Location = new Point(60, 10);
            discountLabel.AutoSize = true;
            discountLabel.Font = new Font("Arial", 9, FontStyle.Bold);
           

            // Обработчик клика по карточке
            CardPanel.Click += (s, e) => SelectCard();

            // Обработчики кликов для всех дочерних элементов
            foreach (Control control in GetAllControls(CardPanel))
            {
                control.Click += (s, e) => SelectCard();
                control.Cursor = Cursors.Hand;
            }
        }

        private void SetupHoverEffects()
        {
            CardPanel.MouseEnter += (s, e) =>
            {
                if (!isSelected)
                    CardPanel.BackColor = ColorTranslator.FromHtml("#67BA80"); // Светло-синий при наведении
            };

            CardPanel.MouseLeave += (s, e) =>
            {
                if (!isSelected)
                    CardPanel.BackColor = Color.White;
            };

            // Применяем эффекты наведения ко всем дочерним элементам
            foreach (Control control in GetAllControls(CardPanel))
            {
                control.MouseEnter += (s, e) =>
                {
                    if (!isSelected)
                        CardPanel.BackColor = Color.FromArgb(240, 240, 255);
                };

                control.MouseLeave += (s, e) =>
                {
                    if (!isSelected)
                    {
                        // Проверяем, находится ли мышь еще на карточке
                        Point clientPos = CardPanel.PointToClient(Cursor.Position);
                        if (!CardPanel.ClientRectangle.Contains(clientPos))
                            CardPanel.BackColor = Color.White;
                    }
                };
            }
        }


        public void SelectCard()
        {
            isSelected = true;
            CardPanel.BackColor = Color.FromArgb(200, 230, 255); // Синий для выбранной
            CardPanel.BorderStyle = BorderStyle.Fixed3D;

            OnPartnerSelected?.Invoke(partnerData);
        }

        public void DeselectCard()
        {
            isSelected = false;
            CardPanel.BackColor = Color.White;
            CardPanel.BorderStyle = BorderStyle.FixedSingle;
        }

        // Вспомогательный метод для получения всех дочерних контролов
        private List<Control> GetAllControls(Control container)
        {
            var controls = new List<Control>();
            foreach (Control control in container.Controls)
            {
                controls.Add(control);
                controls.AddRange(GetAllControls(control));
            }
            return controls;
        }
    }
}
