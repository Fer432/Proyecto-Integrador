namespace ProyectoIntegrador.Models
{
    public class Transaccion
    {
        public string Tipo { get; set; } = "";
        public decimal Monto { get; set; }
        public decimal SaldoResultante { get; set; }
        public string Referencia { get; set; } = "";
        public DateTime Fecha { get; set; }
    }
}
