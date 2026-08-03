using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SistemaGestionProductos.SeleniumPruebas.Base;

namespace SistemaGestionProductos.SeleniumPruebas.Tests
{
    public class LoginTests : TestBase
    {
        private WebDriverWait wait = null!;

        private const string UrlBase =
            "https://localhost:7025";

        private const string UrlLogin =
            UrlBase + "/Account/Login";

        [SetUp]
        public void PrepararLogin()
        {
            wait = new WebDriverWait(
                Driver,
                TimeSpan.FromSeconds(10)
            );

            Driver.Navigate().GoToUrl(UrlLogin);

            wait.Until(d =>
                d.FindElement(By.Id("Correo")).Displayed
            );
        }

        [Test]
        public void Login_CredencialesCorrectas_DebeRedirigirAlHome()
        {
            Driver.FindElement(By.Id("Correo"))
                  .SendKeys("admin@productos.com");

            Driver.FindElement(By.Id("Contrasena"))
                  .SendKeys("Admin123*");

            Driver.FindElement(
                By.CssSelector("button[type='submit']")
            ).Click();

            wait.Until(d =>
                d.Url.TrimEnd('/') == UrlBase
            );

            Assert.That(
                Driver.Url.TrimEnd('/'),
                Is.EqualTo(UrlBase),
                "El usuario debería ser redirigido al Home."
            );
        }

        [Test]
        public void Login_ContrasenaIncorrecta_DebeMostrarError()
        {
            Driver.FindElement(By.Id("Correo"))
                  .SendKeys("admin@productos.com");

            Driver.FindElement(By.Id("Contrasena"))
                  .SendKeys("Incorrecta123");

            Driver.FindElement(
                By.CssSelector("button[type='submit']")
            ).Click();

            IWebElement resumenError = wait.Until(d =>
                d.FindElement(
                    By.CssSelector(".validation-summary-errors")
                )
            );

            Assert.That(
                resumenError.Text,
                Does.Contain("incorrectos"),
                "Debe mostrarse un mensaje de credenciales incorrectas."
            );
        }

        [Test]
        public void Login_CamposVacios_DebeMostrarValidaciones()
        {
            Driver.FindElement(
                By.CssSelector("button[type='submit']")
            ).Click();

            IWebElement mensajeCorreo = wait.Until(d =>
                d.FindElement(
                    By.CssSelector("[data-valmsg-for='Correo']")
                )
            );

            IWebElement mensajeContrasena = wait.Until(d =>
                d.FindElement(
                    By.CssSelector("[data-valmsg-for='Contrasena']")
                )
            );

            Assert.Multiple(() =>
            {
                Assert.That(
                    mensajeCorreo.Text,
                    Does.Contain("obligatorio")
                );

                Assert.That(
                    mensajeContrasena.Text,
                    Does.Contain("obligatoria")
                );
            });
        }
    }
}