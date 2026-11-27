using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using PostService.WinClient.Clients;
using PostService.WinClient.Dtos;
using PostService.WinClient.Exceptions;

namespace PostService.WinClient.Forms
{
    public partial class ShipmentEditForm : Form
    {
        private readonly IMailApiClient _api;
        public ShipmentDto CurrentItem { get; }

        public ShipmentEditForm(IMailApiClient api, ShipmentDto? existingItem = null)
        {
            InitializeComponent();
            _api = api ?? new MailApiClient();
            CurrentItem = existingItem ?? new ShipmentDto();

            Text = CurrentItem.Id > 0
                ? $"Редагування №{CurrentItem.Id}"
                : "Створення відправлення";
            lblFormTitle.Text = Text;
        }

        // ── Ініціалізація полів форми ────────────────────────────────
        private void ShipmentEditForm_Load(object sender, EventArgs e)
        {
            cmbType.Items.Clear();
            cmbType.Items.Add("Стандартна");
            cmbType.Items.Add("Експрес-доставка");
            cmbType.SelectedIndex = CurrentItem.DeliveryMode == 1 ? 1 : 0;

            txtSender.Text    = CurrentItem.SenderName;
            txtRecipient.Text = CurrentItem.RecipientName;
            txtDesc.Text      = CurrentItem.Description;
            numWeight.Value   = CurrentItem.WeightKg  > 0 ? CurrentItem.WeightKg  : 0.5m;
            numDepth.Value    = CurrentItem.DepthCm   > 0 ? CurrentItem.DepthCm   : 20.0m;
            numWidth.Value    = CurrentItem.WidthCm   > 0 ? CurrentItem.WidthCm   : 15.0m;
            numHeight.Value   = CurrentItem.HeightCm  > 0 ? CurrentItem.HeightCm  : 10.0m;
            numDeclVal.Value  = CurrentItem.DeclaredValue >= 0 ? CurrentItem.DeclaredValue : 150.0m;
            numCost.Value     = CurrentItem.ShippingCost  >= 0 ? CurrentItem.ShippingCost  : 50.0m;
        }

        // ── Збірка DTO з полів форми ─────────────────────────────────
        private ShipmentDto CollectFormData()
        {
            return new ShipmentDto
            {
                Id            = CurrentItem.Id,
                SenderName    = txtSender.Text.Trim(),
                RecipientName = txtRecipient.Text.Trim(),
                Description   = txtDesc.Text.Trim(),
                DeliveryMode  = cmbType.SelectedIndex,
                WeightKg      = numWeight.Value,
                DepthCm       = numDepth.Value,
                WidthCm       = numWidth.Value,
                HeightCm      = numHeight.Value,
                DeclaredValue = numDeclVal.Value,
                ShippingCost  = numCost.Value
            };
        }

        // ── Кнопка «Зберегти» ────────────────────────────────────────
        private async void btnSave_Click(object sender, EventArgs e)
        {
            var dto = CollectFormData();

            try
            {
                btnSave.Enabled = false;

                if (CurrentItem.Id == 0)
                    await _api.AddShipmentAsync(dto);
                else
                    await _api.ModifyShipmentAsync(CurrentItem.Id, dto);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ShipmentValidationException vex)
            {
                // Код 400 — показуємо список помилок, форма залишається відкритою
                var sb = new StringBuilder();
                foreach (var pair in vex.FieldErrors)
                    foreach (var msg in pair.Value)
                        sb.AppendLine($"• {msg}");

                MessageBox.Show(sb.ToString(),
                    "Виправте введені дані (400)",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                // Код 404 — запис видалено іншим користувачем
                MessageBox.Show(
                    "Це відправлення більше не існує на сервері.",
                    "Запис видалено (404)",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
            }
            catch (HttpRequestException ex) when (ex.StatusCode is null)
            {
                // Сервер зник — пропонуємо повторити
                if (MessageBox.Show(
                        "Немає зв'язку з сервером.\nПовторити збереження?",
                        "Втрачено зв'язок",
                        MessageBoxButtons.RetryCancel,
                        MessageBoxIcon.Warning) == DialogResult.Retry)
                {
                    btnSave_Click(sender, e);
                }
            }
            // 500, JsonException тощо — не перехоплюємо, вони йдуть у глобальний обробник
            finally
            {
                btnSave.Enabled = true;
            }
        }

        // ── Кнопка «Скасувати» ───────────────────────────────────────
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
