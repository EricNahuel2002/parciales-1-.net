namespace Entidad
{
    public class Mision
    {
        public int Id { get; set; }
        public string NombreSuperheroe { get; set; }

        public int CantidadVillanosDerrotados { get; set; }

        public int HorasMision { get; set; }

        public double IndiceEficiencia { get; set; }

        public Mision(string NombreSuperheroe, int CantidadVillanosDerrotados, int HorasMision)
        {
            this.NombreSuperheroe = NombreSuperheroe;
            this.CantidadVillanosDerrotados = CantidadVillanosDerrotados;
            this.HorasMision = HorasMision;
        }
    }
}
