namespace Dsw2026Ej8
{
    public class WholesaleSale : Sale
    {
        public override decimal CalculateTotal()
        {
            return Importe * 0.9m; 
        }
    }
}