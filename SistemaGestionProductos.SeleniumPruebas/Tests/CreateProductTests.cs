using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SistemaGestionProductos.SeleniumPruebas.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionProductos.SeleniumPruebas.Tests
{
    public class CreateProductTests : TestBase
    {
        private WebDriverWait wait = null!;

        private const string UrlBase =
            "https://localhost:7025";

        private const string UrlLogin =
            UrlBase + "/Account/Login";

        private const string UrlCreate =
            UrlBase + "/Productos/Create";

        [SetUp]
        public void PrepararCreate()
        {
            wait = new WebDriverWait(
                Driver,
                TimeSpan.FromSeconds(10)
            );

            IniciarSesion();

            Driver.Navigate().GoToUrl(UrlCreate);

            wait.Until(d =>
                d.FindElement(By.Id("Nombre")).Displayed
            );
        }

        private void IniciarSesion()
        {
            Driver.Navigate().GoToUrl(UrlLogin);

            wait.Until(d =>
                d.FindElement(By.Id("Correo")).Displayed
            );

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
        }

        [Test]
        public void CrearProducto_DatosValidos_DebeMostrarMensajeExitoso()
        {
            string nombreProducto =
                $"Teclado Selenium {DateTime.Now:HHmmss}";

            Driver.FindElement(By.Id("Nombre"))
                  .SendKeys(nombreProducto);

            Driver.FindElement(By.Id("Descripcion"))
                  .SendKeys("Producto creado mediante Selenium.");

            Driver.FindElement(By.Id("Precio"))
                  .SendKeys("1500");

            Driver.FindElement(By.Id("Cantidad"))
                  .SendKeys("10");

            Driver.FindElement(By.Id("btnCrearProducto")).Click();

            IWebElement mensaje = wait.Until(d =>
                d.FindElement(By.CssSelector(".alert-success"))
            );

            Assert.That(
                mensaje.Text,
                Does.Contain("Producto creado correctamente"),
                "Debe mostrarse el mensaje de creación exitosa."
            );
        }

        [Test]
        public void CrearProducto_SinNombre_DebeMostrarValidacion()
        {
            Driver.FindElement(By.Id("Descripcion"))
                  .SendKeys("Producto sin nombre.");

            Driver.FindElement(By.Id("Precio"))
                  .SendKeys("500");

            Driver.FindElement(By.Id("Cantidad"))
                  .SendKeys("5");

            Driver.FindElement(By.Id("btnCrearProducto")).Click();

            IWebElement mensajeNombre = wait.Until(d =>
                d.FindElement(
                    By.CssSelector("[data-valmsg-for='Nombre']")
                )
            );

            Assert.That(
                mensajeNombre.Text,
                Is.Not.Empty,
                "Debe mostrarse una validación para el nombre."
            );
        }

        [Test]
        public void CrearProducto_CantidadMaxima_DebeCrearseCorrectamente()
        {
            string nombreProducto =
                $"Producto Limite {DateTime.Now:HHmmss}";

            Driver.FindElement(By.Id("Nombre"))
                  .SendKeys(nombreProducto);

            Driver.FindElement(By.Id("Descripcion"))
                  .SendKeys("Prueba de cantidad máxima.");

            Driver.FindElement(By.Id("Precio"))
                  .SendKeys("100");

            Driver.FindElement(By.Id("Cantidad"))
                  .SendKeys("999999");

            Driver.FindElement(By.Id("btnCrearProducto")).Click();

            IWebElement mensaje = wait.Until(d =>
                d.FindElement(By.CssSelector(".alert-success"))
            );

            Assert.That(
                mensaje.Text,
                Does.Contain("Producto creado correctamente"),
                "Debe permitirse crear un producto con la cantidad máxima."
            );
        }
    }
}
