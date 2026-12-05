using NUnit.Framework;
using OpenQA.Selenium;

namespace AgendaFacil.Tests;

[TestFixture]
public class PruebasServicios : PruebaBase
{
    private void CrearServicio(string nombre, string duracion, string precio)
    {
        Ir("/Servicios/Crear");
        Escribir("Nombre", nombre);
        Escribir("DuracionMinutos", duracion);
        Escribir("Precio", precio);
        Clic("btnGuardar");
    }

    [Test]
    public void HU03_CrearServicio_Valido_AparecEnLaLista()
    {
        string nombre = "Corte " + Sufijo();

        IniciarSesion();
        CrearServicio(nombre, "60", "500");

        espera.Until(d => !d.Url.Contains("Crear"));
        Assert.That(Visible("mensajeExito"), Is.True, "Debe mostrarse el mensaje de éxito");
        Assert.That(Texto("tablaServicios"), Does.Contain(nombre));
    }

    [Test]
    public void HU03_CrearServicio_DuracionCero_NoSeGuarda()
    {
        IniciarSesion();
        CrearServicio("Servicio Malo " + Sufijo(), "0", "500");

        Thread.Sleep(1000);
        Assert.That(driver.Url, Does.Contain("Crear"), "Debe quedarse en el formulario");
    }

    [Test]
    public void HU03_EditarServicio_CambiaElNombre()
    {
        string nombre = "Tinte " + Sufijo();
        string nuevoNombre = "Tinte Editado " + Sufijo();

        IniciarSesion();
        CrearServicio(nombre, "90", "800");
        espera.Until(d => !d.Url.Contains("Crear"));

        // Busca el enlace Editar de la fila del servicio recién creado
        driver.FindElement(By.XPath(
            $"//table[@id='tablaServicios']//tr[contains(., '{nombre}')]//a[contains(., 'Editar')]")).Click();

        Escribir("Nombre", nuevoNombre);
        Clic("btnGuardar");

        espera.Until(d => !d.Url.Contains("Editar"));
        Assert.That(Texto("tablaServicios"), Does.Contain(nuevoNombre));
    }
}