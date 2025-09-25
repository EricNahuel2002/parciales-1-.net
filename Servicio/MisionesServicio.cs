using Entidad;



namespace Servicio;
public interface IMisionesServicio
{
    Mision RegistrarMision(Mision mision);
}
public class MisionesServicio : IMisionesServicio
{
    public static List<Mision> Misiones;
    public MisionesServicio()
    {
        Misiones = new List<Mision>();
    }

    public Mision RegistrarMision(Mision mision)
    {
        mision.Id = this.GenerarId();
        mision.IndiceEficiencia = this.CalcularIndiceEficiencia(mision);
        Misiones.Add(mision);
        return mision;
    }

    private double CalcularIndiceEficiencia(Mision mision)
    {
        return (mision.CantidadVillanosDerrotados * 100) / mision.HorasMision;
    }

    private int GenerarId()
    {
        return Misiones.Count + 1;
    }

    public static List<Mision> ObtenerMisionesOrdenadas()
    {
        return Misiones.OrderBy(m => m.Id).ToList();
    }
}
