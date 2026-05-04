namespace Dsw2026Ej8
{
    public class Sale
    {
        public decimal Importe { get; set; }

      
        public virtual decimal CalculateTotal()
        {
            return Importe;
        }
    }
}
