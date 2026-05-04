namespace Dsw2026Ej8
{
    
    public static class StringExtensions
    {
        public static string ToProductCode(this string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return "SIN-CODIGO";

            
            return code.Trim().ToUpper().Replace(" ", "-");
        }
    }
}
