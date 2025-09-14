namespace UltEvents.CustomUtilities
{
    public static class MathOperationsProvider
    {
        #region Add
        public static int Add(int value1, int value2) => value1 + value2;
        public static int Add(int value1, int value2, int value3) => value1 + value2 + value3;
        public static int Add(int value1, int value2, int value3, int value4) => value1 + value2 + value3 + value4;
        public static float Add(float value1, float value2) => value1 + value2;
        public static float Add(float value1, float value2, float value3) => value1 + value2 + value3;
        public static float Add(float value1, float value2, float value3, float value4) => value1 + value2 + value3 + value4;
        #endregion
        #region Substruct
        public static int Substract(int value1, int value2) => value1 - value2;
        public static int Substract(int value1, int value2, int value3) => value1 - value2 - value3;
        public static int Substract(int value1, int value2, int value3, int value4) => value1 - value2 - value3 - value4;
        public static float Substract(float value1, float value2) => value1 - value2;
        public static float Substract(float value1, float value2, float value3) => value1 - value2 - value3;
        public static float Substract(float value1, float value2, float value3, float value4) => value1 - value2 - value3 - value4;
        #endregion
        #region Multiply
        public static int Multiply(int value1, int value2) => value1 * value2;
        public static int Multiply(int value1, int value2, int value3) => value1 * value2 * value3;
        public static int Multiply(int value1, int value2, int value3, int value4) => value1 * value2 * value3 * value4;
        public static float Multiply(float value1, float value2) => value1 * value2;
        public static float Multiply(float value1, float value2, float value3) => value1 * value2 * value3;
        public static float Multiply(float value1, float value2, float value3, float value4) => value1 * value2 * value3 * value4;
        #endregion
        #region Divide
        public static int Divide(int value1, int value2) => value1 / value2;
        public static int Divide(int value1, int value2, int value3) => value1 / value2 / value3;
        public static int Divide(int value1, int value2, int value3, int value4) => value1 / value2 / value3 / value4;
        public static float Divide(float value1, float value2) => value1 / value2;
        public static float Divide(float value1, float value2, float value3) => value1 / value2 / value3;
        public static float Divide(float value1, float value2, float value3, float value4) => value1 / value2 / value3 / value4;
        #endregion
    }
}