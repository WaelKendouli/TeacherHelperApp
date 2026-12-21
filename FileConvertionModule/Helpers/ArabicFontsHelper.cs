using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace FileConvertionModule.Helpers
{
    public class ArabicFontsHelper
    {
        public static string NormalizeArabic(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;

            // Remove tatweel
            s = s.Replace("\u0640", "");
            // Remove harakat (diacritics)
            s = s.Replace("\u064B", "").Replace("\u064C", "").Replace("\u064D", "")
                 .Replace("\u064E", "").Replace("\u064F", "").Replace("\u0650", "")
                 .Replace("\u0651", "").Replace("\u0652", "");
            // Collapse whitespace
            s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+", " ");
            return s.Trim();
        }
    }
}
