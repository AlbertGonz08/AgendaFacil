using OpenQA.Selenium;

namespace AgendaFacil.Tests;

public abstract class PruebaCitasBase : PruebaBase
{
    // Fecha futura para las citas de prueba
    protected static DateTime FechaCita => DateTime.Today.AddDays(3);

    protected void Seleccionar(string id, string texto)
    {
        var lista = driver.FindElement(By.Id(id));
        var opcion = lista.FindElements(By.TagName("option"))
                          .First(o => o.Text.Contains(texto));
        opcion.Click();
    }

    protected string CrearServicioUI(int duracion = 60)
    {
        string nombre = "Servicio " + Sufijo();
        Ir("/Servicios/Crear");
        Escribir("Nombre", nombre);
        Escribir("DuracionMinutos", duracion.ToString());
        Escribir("Precio", "500");
        Clic("btnGuardar");
        espera.Until(d => !d.Url.Contains("Crear"));
        return nombre;
    }

    protected string CrearEstilistaUI()
    {
        string nombre = "Estilista " + Sufijo();
        Ir("/Estilistas/Crear");
        Escribir("Nombre", nombre);
        LlenarHorario("09:00", "17:00");
        Clic("btnGuardar");
        espera.Until(d => !d.Url.Contains("Crear"));
        return nombre;
    }

    protected string CrearClienteUI()
    {
        string nombre = "Cliente " + Sufijo();
        Ir("/Clientes/Crear");
        Escribir("Nombre", nombre);
        Escribir("Telefono", TelefonoUnico());
        Escribir("Correo", "c" + Sufijo() + "@correo.com");
        Clic("btnGuardar");
        espera.Until(d => !d.Url.Contains("Crear"));
        return nombre;
    }

    protected void ConsultarDisponibilidad(string servicio, string estilista, DateTime fecha)
    {
        Ir("/Disponibilidad");
        Seleccionar("servicioId", servicio);
        Seleccionar("estilistaId", estilista);
        PonerValor("fecha", fecha.ToString("yyyy-MM-dd"));
        Clic("btnConsultar");
        espera.Until(d => Existe("listaHorarios") || Existe("mensajeVacio"));
    }

    // hora en formato HHmm, por ejemplo "0900"
    protected void Agendar(string servicio, string estilista, string cliente, DateTime fecha, string hora)
    {
        ConsultarDisponibilidad(servicio, estilista, fecha);
        Clic("horario_" + hora);
        espera.Until(d => Existe("ClienteId"));
        Seleccionar("ClienteId", cliente);
        Clic("btnConfirmar");
        espera.Until(d => !d.Url.Contains("/Citas/Crear"));
    }

    protected IWebElement FilaDeCita(string cliente)
        => driver.FindElement(By.XPath($"//table[@id='tablaCitas']//tr[contains(., '{cliente}')]"));
}