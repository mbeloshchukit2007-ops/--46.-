using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using PostService.WinClient.Dtos;
using PostService.WinClient.Exceptions;

namespace PostService.WinClient.Clients
{
    /// <summary>
    /// Типізований HTTP-клієнт для REST API поштового сервісу.
    /// Містить централізований обробник статус-кодів <see cref="ThrowOnErrorAsync"/>.
    /// </summary>
    public sealed class MailApiClient : IMailApiClient
    {
        private readonly HttpClient _http;

        public string ServerAddress
        {
            get => _http.BaseAddress?.ToString().TrimEnd('/') ?? "http://localhost:5000";
            set
            {
                if (!string.IsNullOrWhiteSpace(value) &&
                    Uri.TryCreate(value.TrimEnd('/'), UriKind.Absolute, out var parsed))
                {
                    _http.BaseAddress = parsed;
                }
            }
        }

        public MailApiClient(string serverUrl = "http://localhost:5000")
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri(serverUrl),
                Timeout = TimeSpan.FromSeconds(8)
            };
        }

        // ── GET /postings ──────────────────────────────────────────────
        public async Task<ShipmentDto[]> FetchAllShipmentsAsync()
        {
            using var resp = await _http.GetAsync("/postings");
            await ThrowOnErrorAsync(resp);
            return await resp.Content.ReadFromJsonAsync<ShipmentDto[]>()
                   ?? Array.Empty<ShipmentDto>();
        }

        // ── GET /postings/{id} ─────────────────────────────────────────
        public async Task<ShipmentDto> FetchShipmentAsync(int shipmentId)
        {
            using var resp = await _http.GetAsync($"/postings/{shipmentId}");
            await ThrowOnErrorAsync(resp);
            return await resp.Content.ReadFromJsonAsync<ShipmentDto>()
                   ?? throw new InvalidOperationException(
                       "Відповідь сервера не містить даних відправлення.");
        }

        // ── POST /postings ─────────────────────────────────────────────
        public async Task<ShipmentDto> AddShipmentAsync(ShipmentDto dto)
        {
            using var resp = await _http.PostAsJsonAsync("/postings", dto);
            await ThrowOnErrorAsync(resp);
            return await resp.Content.ReadFromJsonAsync<ShipmentDto>()
                   ?? throw new InvalidOperationException(
                       "Порожня відповідь після створення відправлення.");
        }

        // ── PUT /postings/{id} ─────────────────────────────────────────
        public async Task<ShipmentDto> ModifyShipmentAsync(int id, ShipmentDto dto)
        {
            using var resp = await _http.PutAsJsonAsync($"/postings/{id}", dto);
            await ThrowOnErrorAsync(resp);
            return await resp.Content.ReadFromJsonAsync<ShipmentDto>()
                   ?? throw new InvalidOperationException(
                       "Порожня відповідь після оновлення відправлення.");
        }

        // ── DELETE /postings/{id} ──────────────────────────────────────
        public async Task RemoveShipmentAsync(int shipmentId)
        {
            using var resp = await _http.DeleteAsync($"/postings/{shipmentId}");
            await ThrowOnErrorAsync(resp);
        }

        // ── Централізована перевірка відповіді ─────────────────────────
        /// <summary>
        /// Аналізує статус-код відповіді та кидає відповідний виняток:
        ///   • 400 → <see cref="ShipmentValidationException"/> із деталями полів;
        ///   • інші коди → стандартний <see cref="HttpRequestException"/>.
        /// </summary>
        private static async Task ThrowOnErrorAsync(HttpResponseMessage resp)
        {
            if (resp.IsSuccessStatusCode) return;

            if (resp.StatusCode == HttpStatusCode.BadRequest)
            {
                ServerValidationError? body = null;
                try
                {
                    body = await resp.Content
                        .ReadFromJsonAsync<ServerValidationError>();
                }
                catch (JsonException)
                {
                    // Тіло не відповідає очікуваній JSON-схемі
                }

                var fieldErrors = body?.Errors
                    ?? new Dictionary<string, string[]>
                    {
                        ["_global"] = new[] { "Запит містить некоректні дані." }
                    };

                throw new ShipmentValidationException(fieldErrors);
            }

            throw new HttpRequestException(
                $"Серверна помилка: HTTP {(int)resp.StatusCode}.",
                inner: null,
                statusCode: resp.StatusCode);
        }
    }
}
