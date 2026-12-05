using NUnit.Framework;
using OpenQA.Selenium;

namespace AgendaFacil.Tests;

[TestFixture]
public class PruebasClientes : PruebaBase
{
    [Test]
    public void HU01_RegistrarCliente_Valido_AparecEnLaLista()
    {
        string nombre = "Cliente Prueba " + Sufijo();

        IniciarSesion();
        Ir("/Clientes/Crear");
        Escribir("Nombre", nombre);
        Escribir("Telefono", TelefonoUnico());
        Escribir("Correo", "prueba" + Sufijo() + "@correo.com");
        Clic("btnGuardar");

        espera.Until(d => d.Url.Contains("/Clientes") && !d.Url.Contains("Crear"));
        Assert.That(Visible("mensajeExito"), Is.True, "Debe mostrarse el mensaje de éxito");
        Assert.That(Texto("tablaClientes"), Does.Contain(nombre));
    }

    [Test]
    public void HU01_RegistrarCliente_SinNombre_NoSeGuarda()
    {
        IniciarSesion();
        Ir("/Clientes/Crear");
        Escribir("Telefono", TelefonoUnico());
        Clic("btnGuardar");

        Thread.Sleep(1000); // da tiempo a que el servidor responda

        Assert.That(driver.Url, Does.Contain("Crear"), "Debe quedarse en el formulario");
    }
}