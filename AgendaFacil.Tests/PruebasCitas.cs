using NUnit.Framework;
using OpenQA.Selenium;

namespace AgendaFacil.Tests;

[TestFixture]
public class PruebasCitas : PruebaCitasBase
{
    // HU-05: consultar horarios disponibles
    [Test]
    public void HU05_ConsultarDisponibilidad_RespetaLaDuracionDelServicio()
    {
        IniciarSesion();
        string servicio = CrearServicioUI(60);
        string estilista = CrearEstilistaUI();

        ConsultarDisponibilidad(servicio, estilista, FechaCita);

        Assert.That(Existe("horario_0900"), Is.True, "09:00 debe estar libre");
        Assert.That(Existe("horario_1600"), Is.True, "16:00 aún cabe (termina 17:00)");
        Assert.That(Existe("horario_1630"), Is.False, "16:30 no cabe en un servicio de 60 min");
    }

    // HU-06: agendar una cita
    [Test]
    public void HU06_AgendarCita_AparecEnLaListaDeCitas()
    {
        IniciarSesion();
        string servicio = CrearServicioUI();
        string estilista = CrearEstilistaUI();
        string cliente = CrearClienteUI();

        Agendar(servicio, estilista, cliente, FechaCita, "0900");

        Assert.That(Visible("mensajeExito"), Is.True, "Debe mostrarse el mensaje de éxito");
        Assert.That(Texto("tablaCitas"), Does.Contain(cliente));
    }

    [Test]
    public void HU06_AgendarSinCliente_NoSeGuarda()
    {
        IniciarSesion();
        string servicio = CrearServicioUI();
        string estilista = CrearEstilistaUI();

        ConsultarDisponibilidad(servicio, estilista, FechaCita);
        Clic("horario_0900");
        espera.Until(d => Existe("ClienteId"));
        Clic("btnConfirmar");

        Thread.Sleep(1000);
        Assert.That(driver.Url, Does.Contain("/Citas/Crear"), "Debe quedarse en el formulario");
    }

    // HU-07: evitar citas duplicadas
    [Test]
    public void HU07_HorarioOcupado_NoApareceEnDisponibilidad()
    {
        IniciarSesion();
        string servicio = CrearServicioUI(60);
        string estilista = CrearEstilistaUI();
        string cliente = CrearClienteUI();

        Agendar(servicio, estilista, cliente, FechaCita, "0900");
        ConsultarDisponibilidad(servicio, estilista, FechaCita);

        Assert.That(Existe("horario_0900"), Is.False, "09:00 ya está ocupado");
        Assert.That(Existe("horario_0930"), Is.False, "09:30 se solapa con la cita");
        Assert.That(Existe("horario_1000"), Is.True, "10:00 debe seguir libre");
    }

    [Test]
    public void HU07_ReservarElMismoHorarioDosVeces_MuestraError()
    {
        IniciarSesion();
        string servicio = CrearServicioUI(60);
        string estilista = CrearEstilistaUI();
        string cliente1 = CrearClienteUI();
        string cliente2 = CrearClienteUI();

        // Se guarda el enlace del horario antes de que alguien lo reserve
        ConsultarDisponibilidad(servicio, estilista, FechaCita);
        string enlace = driver.FindElement(By.Id("horario_0900")).GetAttribute("href")!;

        Agendar(servicio, estilista, cliente1, FechaCita, "0900");

        // Segundo intento con el mismo enlace
        driver.Navigate().GoToUrl(enlace);
        espera.Until(d => Existe("ClienteId"));
        Seleccionar("ClienteId", cliente2);
        Clic("btnConfirmar");

        Thread.Sleep(1000);
        Assert.That(driver.PageSource, Does.Contain("ya no está disponible"));
    }

    // HU-08: cancelar una cita
    [Test]
    public void HU08_CancelarCita_MarcaCanceladaYLiberaElHorario()
    {
        IniciarSesion();
        string servicio = CrearServicioUI(60);
        string estilista = CrearEstilistaUI();
        string cliente = CrearClienteUI();
        Agendar(servicio, estilista, cliente, FechaCita, "0900");

        // Botón Cancelar de la fila de esa cita (su id empieza con btnCancelar_)
        ClicJS(FilaDeCita(cliente).FindElement(By.XPath(".//*[starts-with(@id,'btnCancelar_')]")));

        espera.Until(d => Existe("btnConfirmarCancelar"));
        Assert.That(Visible("mensajeConfirmacion"), Is.True, "Debe pedir confirmación");
        Clic("btnConfirmarCancelar");

        espera.Until(d => !d.Url.Contains("/Cancelar"));
        Assert.That(FilaDeCita(cliente).Text, Does.Contain("Cancelada"));

        ConsultarDisponibilidad(servicio, estilista, FechaCita);
        Assert.That(Existe("horario_0900"), Is.True, "El horario debe quedar libre otra vez");
    }

    // HU-09: ver las citas del día
    [Test]
    public void HU09_AgendaDelDia_MuestraLaCitaAgendada()
    {
        IniciarSesion();
        string servicio = CrearServicioUI();
        string estilista = CrearEstilistaUI();
        string cliente = CrearClienteUI();
        Agendar(servicio, estilista, cliente, FechaCita, "0900");

        Ir("/Agenda?fecha=" + FechaCita.ToString("yyyy-MM-dd"));

        Assert.That(Texto("tablaAgenda"), Does.Contain(cliente));
    }

    [Test]
    public void HU09_AgendaDelDia_SinCitas_MuestraMensaje()
    {
        IniciarSesion();

        Ir("/Agenda?fecha=" + DateTime.Today.AddDays(400).ToString("yyyy-MM-dd"));

        Assert.That(driver.PageSource, Does.Contain("No hay citas"));
    }

    // HU-10: filtrar citas
    [Test]
    public void HU10_FiltrarPorCliente_MuestraSoloSusCitas()
    {
        IniciarSesion();
        string servicio = CrearServicioUI(60);
        string estilista = CrearEstilistaUI();
        string clienteA = CrearClienteUI();
        string clienteB = CrearClienteUI();
        Agendar(servicio, estilista, clienteA, FechaCita, "0900");
        Agendar(servicio, estilista, clienteB, FechaCita, "1100");

        Ir("/Citas");
        Seleccionar("clienteId", clienteA);
        Clic("btnFiltrar");

        espera.Until(d => !Texto("tablaCitas").Contains(clienteB));
        Assert.That(Texto("tablaCitas"), Does.Contain(clienteA));
        Assert.That(Texto("tablaCitas"), Does.Not.Contain(clienteB));

        Clic("btnLimpiar");
        espera.Until(d => Texto("tablaCitas").Contains(clienteB));
        Assert.That(Texto("tablaCitas"), Does.Contain(clienteA));
    }
}