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

    // Para campos de hora o fecha: asigna el valor con JavaScript
    protected void PonerValor(string id, string valor)
    {
        var campo = driver.FindElement(By.Id(id));
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "arguments[0].value = arguments[1];", campo, valor);
    }

    // Llena el horario de todos los días que tengan campos inicio_N y fin_N
    protected void LlenarHorario(string inicio, string fin)
    {
        for (int dia = 0; dia <= 7; dia++)
        {
            if (Existe("inicio_" + dia) && Existe("fin_" + dia))
            {
                PonerValor("inicio_" + dia, inicio);
                PonerValor("fin_" + dia, fin);
            }
        }
    }

    protected void Clic(string id) => driver.FindElement(By.Id(id)).Click();

    // Hace scroll hasta el elemento y lo presiona (evita clics tapados por otros elementos)
    protected void ClicJS(IWebElement elemento)
    {
        var js = (IJavaScriptExecutor)driver;
        js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", elemento);
        js.ExecuteScript("arguments[0].click();", elemento);
    }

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