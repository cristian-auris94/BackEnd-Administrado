namespace DICAPI.Servicios.Domain.Entities
{
    public class DetalleDeuda
    {
        public decimal Importe { get; init; }
        public decimal Saldo { get; init; }
        public long IdAdministrado { get; init; } // bigint -> long
        public int IdNave { get; init; }
        public long IdDetalleDeuda { get; init; } // bigint -> long
    }
}