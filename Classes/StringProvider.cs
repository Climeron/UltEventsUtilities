namespace UltEvents.CustomUtilities
{
    public static class StringProvider
    {
        public static string Interpolate2(object str1, string separator, object str2) => $"{str1}{separator}{str2}";
        public static string Interpolate3(object str1, string separator1, object str2, string separator2, object str3) => $"{str1}{separator1}{str2}{separator2}{str3}";
        public static string Interpolate4(object str1, string separator1, object str2, string separator2, object str3, string separator3, object str4) => $"{str1}{separator1}{str2}{separator2}{str3}{separator3}{str4}";
        public static object[] ToCharArray(string str)
        {
            object[] objArray = new object[str.Length];
            for (int i = 0; i < str.Length; i++)
                objArray[i] = str[i];
            return objArray;
        }
    }
}