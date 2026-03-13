using System;

namespace zd14
{
    public class Book
    {
        public string title = "Неизвестно";
        public int pages;

        // метод для формирования строки с информацией
        public string GetInfo()
        {
            return $"Книга: {title}, страниц: {pages}";
        }
    }
}