using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace CorpPortal.Utilities
{
    internal class ColorConvert
    {
        public static Color ConvertHexToColor(string hex)
        {
            // Удаляем символ '#', если он есть
            hex = hex.Replace("#", "");

            // Если длина строки не 6 или 8 символов, выбрасываем исключение
            if (hex.Length != 6 && hex.Length != 8)
                throw new ArgumentException("Hex color code must be 6 or 8 characters long.");

            byte a = 255; // Значение по умолчанию для альфа-канала

            // Если длина 8, то берем значение альфа-канала
            if (hex.Length == 8)
            {
                a = Convert.ToByte(hex.Substring(0, 2), 16);
                hex = hex.Substring(2);
            }

            byte r = Convert.ToByte(hex.Substring(0, 2), 16);
            byte g = Convert.ToByte(hex.Substring(2, 2), 16);
            byte b = Convert.ToByte(hex.Substring(4, 2), 16);

            return Color.FromArgb(a, r, g, b);
        }
    }
}
