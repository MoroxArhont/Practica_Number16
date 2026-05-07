using System;

namespace FileManager
{
    // Вариант 9 — Класс, описывающий файл на диске
    public class FileRecord
    {
        // Закрытые поля
        private string fileName;
        private long sizeInBits;
        private string attributes;
        private DateTime createdAt;

        // Конструктор
        public FileRecord(string fileName, long sizeInBits, string attributes, DateTime createdAt)
        {
            this.fileName = fileName;
            this.sizeInBits = sizeInBits;
            this.attributes = attributes;
            this.createdAt = createdAt;
        }

        // Свойства (публичные)
        public string FileName
        {
            get => fileName;
            set => fileName = value;
        }

        public long SizeInBits
        {
            get => sizeInBits;
            set => sizeInBits = value;
        }

        public string Attributes
        {
            get => attributes;
            set => attributes = value;
        }

        public DateTime CreatedAt
        {
            get => createdAt;
            set => createdAt = value;
        }

        // Публичный метод: размер в байтах
        public double GetSizeInBytes() => sizeInBits / 8.0;

        // Публичный метод: размер в килобайтах
        public double GetSizeInKilobytes() => GetSizeInBytes() / 1024.0;

        // Публичный метод: размер в мегабайтах
        public double GetSizeInMegabytes() => GetSizeInKilobytes() / 1024.0;

        // Публичный метод: вывод всех данных
        public string GetInfo()
        {
            return $"Имя файла:       {fileName}\n" +
                   $"Размер (бит):    {sizeInBits}\n" +
                   $"Размер (байт):   {GetSizeInBytes():F2}\n" +
                   $"Размер (КБ):     {GetSizeInKilobytes():F4}\n" +
                   $"Размер (МБ):     {GetSizeInMegabytes():F6}\n" +
                   $"Атрибуты:        {attributes}\n" +
                   $"Дата создания:   {createdAt:dd.MM.yyyy HH:mm:ss}";
        }
    }
}
