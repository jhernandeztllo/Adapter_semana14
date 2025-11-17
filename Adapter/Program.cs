using Adapter;

class Program
{
    static void Main()
    {
        IProveedorEnvio proveedor = new UrbanoAdapter();
        var servicio = new SolicitudRecojoService(proveedor);

        servicio.ProcesarSolicitud("Av. Lima 123", "Celulares", 2.5);

        Console.ReadLine();
    }
}
