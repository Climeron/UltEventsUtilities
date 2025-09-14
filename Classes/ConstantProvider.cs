using System;

namespace UltEvents.CustomUtilities
{
    public static class ConstantProvider
    {
        public static int CreateInt(int value) => value;
        public static int CreateInt(float value) => (int)value;
        public static int CreateInt(double value) => (int)value;
        public static int CreateInt(bool value) => Convert.ToInt32(value);
        public static float CreateFloat(float value) => value;
        public static float CreateFloat(int value) => value;
        public static float CreateFloat(double value) => (float)value;
        public static double CreateDouble(double value) => value;
        public static double CreateDouble(int value) => value;
        public static double CreateDouble(float value) => value;
        public static char CreateChar(string value) => string.IsNullOrEmpty(value) ? '\0' : value[0];
        public static string CreateString(string value) => value;
        public static bool CreateBool(bool value) => value;
        public static bool CreateBool(int value) => value != 0;
        public static object Inverse(object value) => value switch
        {
            object when value is int intValue => -intValue,
            object when value is float floatValue => -floatValue,
            object when value is double doubleValue => -doubleValue,
            object when value is bool boolValue => !boolValue,
            _ => value
        };
    }
}