using System.ComponentModel.DataAnnotations;

namespace practica.parcial1.Models
{
    public class MisionViewModel
    {
        [Required(ErrorMessage = "El nombre del superhéroe es obligatorio")]
        [StringLength(40, ErrorMessage = "El nombre no puede superar los 40 caracteres")]
        public string NombreSuperheroe { get; set; }

        [Required(ErrorMessage = "Debe ingresar la cantidad de villanos derrotados")]
        [Range(1, 499, ErrorMessage = "La cantidad de villanos debe estar entre 1 y 499")]
        public int CantidadVillanosDerrotados { get; set; }

        [Required(ErrorMessage = "Debe ingresar la cantidad de horas de misión")]
        [Range(1, 71, ErrorMessage = "Las horas de misión deben estar entre 1 y 71")]
        public int HorasMision { get; set; }

        public MisionViewModel(){

            }
        public MisionViewModel(string NombreSuperheroe, int CantidadVillanosDerrotados, int HorasMision)
        {
            this.NombreSuperheroe = NombreSuperheroe;
            this.CantidadVillanosDerrotados = CantidadVillanosDerrotados;
            this.HorasMision = HorasMision;
        }
    }
}
