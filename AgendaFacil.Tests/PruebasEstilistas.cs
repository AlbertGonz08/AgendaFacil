using NUnit.Framework;
using OpenQA.Selenium;

namespace AgendaFacil.Tests;

[TestFixture]
public class PruebasEstilistas : PruebaBase
{
    [Test]
    public void HU04_CrearEstilista_ConHorario_AparecEnLaLista()
    {
        string nombre = "Estilista " + Sufijo();

        IniciarSesion();
        Ir("/Estilistas/Crear");
        Escribir("Nombre", nombre);
        LlenarHorario("09:00", "17:00");
        Clic("btnGuardar");

        espera.Until(d => !d.Url.Contains("Crear"));
        Assert.That(Visible("mensajeExito"), Is.True, "Debe mostrarse el mensaje de éxito");
        Assert.That(Texto("tablaEstilistas"), Does.Contain(nombre));
    }

    [Test]
    public void HU04_CrearEstilista_HoraFinAntesDeInicio_NoSeGuarda()
    {
        IniciarSesion();
        Ir("/Estilistas/Crear");
        Escribir("Nombre", "Estilista Malo " + Sufijo());
        LlenarHorario("18:00", "09:00");
        Clic("btnGuardar");

        Thread.Sleep(1000);
        Assert.That(driver.Url, Does.Contain("Crear"), "Debe quedarse en el formulario");
    }
}