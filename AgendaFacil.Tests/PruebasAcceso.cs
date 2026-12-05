using NUnit.Framework;
using OpenQA.Selenium;

namespace AgendaFacil.Tests;

[TestFixture]
public class PruebasAcceso : PruebaBase
{
    [Test]
    public void HU02_LoginCorrecto_EntraAlSistema()
    {
        IniciarSesion();

        Assert.That(driver.Url, Does.Not.Contain("/Account/Login"));
        Assert.That(Visible("btnSalir"), Is.True, "Debe verse el botón Salir");
    }

    [Test]
    public void HU02_LoginConClaveIncorrecta_MuestraError()
    {
        IniciarSesion("admin", "ClaveMala123");

        Assert.That(Visible("mensajeError"), Is.True, "Debe mostrarse el mensaje de error");
        Assert.That(driver.Url, Does.Contain("/Account/Login"));
    }

    [Test]
    public void HU02_PaginaProtegida_SinSesion_RedirigeAlLogin()
    {
        Ir("/Clientes");

        Assert.That(driver.Url, Does.Contain("/Account/Login"));
    }

    [Test]
    public void HU02_CerrarSesion_VuelveAlLogin()
    {
        IniciarSesion();

        Clic("btnSalir");
        espera.Until(d => !Existe("btnSalir"));

        Ir("/Clientes");
        Assert.That(driver.Url, Does.Contain("/Account/Login"));
    }
}