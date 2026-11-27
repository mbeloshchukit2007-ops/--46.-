using System;
using System.Collections.Generic;

namespace PostService.WinClient.Exceptions
{
    /// <summary>
    /// DTO для десеріалізації тіла відповіді 400 Bad Request.
    /// </summary>
    public class ServerValidationError
    {
        public Dictionary<string, string[]> Errors { get; set; } = new();
    }

    /// <summary>
    /// Виняток, що передає перелік помилок валідації від сервера
    /// до інтерфейсу користувача (код 400).
    /// </summary>
    public class ShipmentValidationException : Exception
    {
        /// <summary>Словник: назва поля → масив повідомлень про помилки.</summary>
        public Dictionary<string, string[]> FieldErrors { get; }

        public ShipmentValidationException(Dictionary<string, string[]> fieldErrors)
            : base("Сервер повідомив про помилки введених даних.")
        {
            FieldErrors = fieldErrors ?? new Dictionary<string, string[]>();
        }
    }
}
