using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace AgendaFacil.Tests;

public abstract class PruebaBase
{
    protected IWebDriver driver = null!;
    protected WebDriverWait espera = null!;

    // La app debe estar corriendo en esta dirección
    protected const string UrlBase = "https://localhost:7137";

    [SetUp]
    public void Iniciar()
    {
        var opciones = new ChromeOptions();
        opciones.AddArgument("--ignore-certificate-errors");
        opciones.AddArgument("--start-maximized");
        driver = new ChromeDriver(opciones);
        espera = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    [TearDown]
    public void Cerrar()
    {
        driver.Quit();
        driver.Dispose();
    }

    protected void Ir(string ruta) => driver.Navigate().GoToUrl(UrlBase + ruta);

    protected void Escribir(string id, string texto)
    {
        var campo = driver.FindElement(By.Id(id));
        campo.Clear();
        campo.SendKeys(texto);
    }

    protected void Clic(string id) => driver.FindElement(By.Id(id)).Click();

    protected string Texto(string id) => driver.FindElement(By.Id(id)).Text;

    protected bool Visible(string id)
    {
        var lista = driver.FindElements(By.Id(id));
        return lista.Count > 0 && lista[0].Displayed;
    }

    protected bool Existe(string id) => driver.FindElements(By.Id(id)).Count > 0;

    // Inicia sesión y espera a que termine o sale del login, o aparece el mensaje de error
    protected void IniciarSesion(string usuario = "admin", string clave = "Admin123*")
    {
        Ir("/Account/Login");
        Escribir("usuario", usuario);
        Escribir("clave", clave);
        Clic("btnIngresar");

        espera.Until(d => !d.Url.Contains("/Account/Login") || Existe("mensajeError"));
    }

    // Datos únicos para que la prueba no choque con datos existentes
    protected static string Sufijo() => DateTime.Now.ToString("HHmmssfff");

    protected static string TelefonoUnico()
        => "809" + Random.Shared.Next(1000000, 9999999);
}