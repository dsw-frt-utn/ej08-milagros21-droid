namespace Dsw2026Ej8
{
    public class Problema2
    {
        public string CrearResumenVenta(long productCode, string productDescription, int quantity, decimal unitPrice)
        {
            // El total debe ser 0 si la cantidad es menor o igual a 0
            decimal total = quantity <= 0 ? 0 : quantity * unitPrice;

            // Creamos la clase anónima requerida
            var resumen = new
            {
                Code = productCode,
                Description = productDescription,
                Quantity = quantity,
                Total = total
            };

            // Retornamos el formato: Code-Description-Total
            return $"{resumen.Code}-{resumen.Description}-{resumen.Total}";
        }
    }
}