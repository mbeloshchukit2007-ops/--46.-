using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using PostService.WinClient.Clients;
using PostService.WinClient.Dtos;

namespace PostService.WinClient.Forms
{
    public partial class ShipmentsForm : Form
    {
        private readonly MailApiClient _api = new();
        private List<ShipmentDto> _shipments = new();

        public ShipmentsForm()
        {
            InitializeComponent();
        }

        // ── Завантаження форми ──────────────────────────────────────
        private async void ShipmentsForm_Load(object sender, EventArgs e)
        {
            txtApiUrl.Text = _api.ServerAddress;
            await RefreshGridAsync();
        }

        // ── Оновлення таблиці з сервера ─────────────────────────────
        private async Task RefreshGridAsync()
        {
            try
            {
                lblInfo.Text = "Завантаження даних…";
                lblInfo.ForeColor = Color.DimGray;
                btnReload.Enabled = false;

                _api.ServerAddress = txtApiUrl.Text.Trim();
                var data = await _api.FetchAllShipmentsAsync();
                _shipments = data.ToList();

                dgvShipments.DataSource = null;
                dgvShipments.DataSource = _shipments;

                lblTotal.Text = $"Записів: {_shipments.Count}";
                lblInfo.Text = "Дані отримано";
                lblInfo.ForeColor = Color.ForestGreen;
            }
            catch (HttpRequestException ex) when (ex.StatusCode is null)
            {
                // Сервер не відповідає або відсутній зв'язок → пропонуємо повторити
                lblInfo.Text = "Немає зв'язку";
                lblInfo.ForeColor = Color.Crimson;

                if (MessageBox.Show(
                        "Сервер поштового сервісу не відповідає.\nСпробувати ще раз?",
                        "Немає зв'язку з сервером",
                        MessageBoxButtons.RetryCancel,
                        MessageBoxIcon.Warning) == DialogResult.Retry)
                {
                    await RefreshGridAsync();
                }
            }
            // Інші винятки (500, JsonException тощо) не ловимо —
            // вони потрапляють у глобальний обробник Program.OnCriticalException
            finally
            {
                btnReload.Enabled = true;
            }
        }

        // ── Отримати виділений рядок ────────────────────────────────
        private ShipmentDto? SelectedShipment()
        {
            if (dgvShipments.SelectedRows.Count == 0) return null;
            return dgvShipments.SelectedRows[0].DataBoundItem as ShipmentDto;
        }

        // ── Кнопка «Додати» ─────────────────────────────────────────
        private async void btnCreate_Click(object sender, EventArgs e)
        {
            using var dialog = new ShipmentEditForm(_api);
            if (dialog.ShowDialog(this) == DialogResult.OK)
                await RefreshGridAsync();
        }

        // ── Кнопка «Редагувати» ─────────────────────────────────────
        private async void btnModify_Click(object sender, EventArgs e)
        {
            var item = SelectedShipment();
            if (item == null)
            {
                MessageBox.Show("Оберіть відправлення зі списку.",
                    "Нічого не вибрано", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new ShipmentEditForm(_api, item);
            if (dialog.ShowDialog(this) == DialogResult.OK)
                await RefreshGridAsync();
        }

        // ── Кнопка «Видалити» ───────────────────────────────────────
        private async void btnRemove_Click(object sender, EventArgs e)
        {
            var item = SelectedShipment();
            if (item == null)
            {
                MessageBox.Show("Оберіть відправлення для видалення.",
                    "Нічого не вибрано", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    $"Видалити відправлення №{item.Id} «{item.Description}»\nвід {item.SenderName} → {item.RecipientName}?",
                    "Підтвердження",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                btnRemove.Enabled = false;
                lblInfo.Text = $"Видалення #{item.Id}…";

                await _api.RemoveShipmentAsync(item.Id);

                MessageBox.Show("Відправлення видалено.", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await RefreshGridAsync();
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                // Запис уже видалений — просто оновлюємо список
                MessageBox.Show(
                    "Це відправлення вже було видалено раніше.\nСписок буде оновлено.",
                    "Запис не знайдено (404)",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await RefreshGridAsync();
            }
            catch (HttpRequestException ex) when (ex.StatusCode is null)
            {
                if (MessageBox.Show(
                        "Зв'язок із сервером втрачено.\nПовторити спробу видалення?",
                        "Немає зв'язку",
                        MessageBoxButtons.RetryCancel,
                        MessageBoxIcon.Warning) == DialogResult.Retry)
                {
                    btnRemove_Click(sender, e);
                }
            }
            finally
            {
                btnRemove.Enabled = true;
            }
        }

        // ── Кнопка «Оновити» ────────────────────────────────────────
        private async void btnReload_Click(object sender, EventArgs e)
            => await RefreshGridAsync();

        // ── Подвійний клік — відкрити редагування ────────────────────
        private void dgvShipments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnModify_Click(sender, e);
        }
    }
}
