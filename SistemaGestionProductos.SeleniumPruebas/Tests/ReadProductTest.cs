using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SistemaGestionProductos.SeleniumPruebas.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionProductos.SeleniumPruebas.Tests
{
    public class ReadProductTests : TestBase
    {
        private WebDriverWait wait = null!;

        private const string UrlBase =
            "https://localhost:7025";

        private const string UrlLogin =
            UrlBase + "/Account/Login";

        private const string UrlCreate =
            UrlBase + "/Productos/Create";

        private const string UrlLista =
            UrlBase + "/Productos/ListaProductosIndex";

        [SetUp]
        public void PrepararLectura()
        {
            wait = new WebDriverWait(
                Driver,
                TimeSpan.FromSeconds(10)
            );

            IniciarSesion();

            Driver.Navigate().GoToUrl(UrlLista);

            wait.Until(d =>
                d.FindElement(By.TagName("body")).Displayed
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
                By.CssSelector(
                    "form[action*='Login'] button[type='submit']"
                )
            ).Click();

            wait.Until(d =>
                d.Url.TrimEnd('/') == UrlBase
            );
        }

        private void CrearProducto(
            string nombre,
            string descripcion,
            string precio,
            string cantidad)
        {
            Driver.Navigate().GoToUrl(UrlCreate);

            wait.Until(d =>
                d.FindElement(By.Id("Nombre")).Displayed
            );

            Driver.FindElement(By.Id("Nombre"))
                  .SendKeys(nombre);

            Driver.FindElement(By.Id("Descripcion"))
                  .SendKeys(descripcion);

            Driver.FindElement(By.Id("Precio"))
                  .SendKeys(precio);

            Driver.FindElement(By.Id("Cantidad"))
                  .SendKeys(cantidad);

            Driver.FindElement(By.Id("btnCrearProducto"))
                  .Click();

            wait.Until(d =>
                d.FindElement(By.CssSelector(".alert-success"))
                 .Displayed
            );
        }

        [Test]
        public void ListaProductos_ConProductos_DebeMostrarTablaYFilas()
        {
            IWebElement tabla = wait.Until(d =>
                d.FindElement(By.CssSelector("table"))
            );

            IReadOnlyCollection<IWebElement> filas =
                Driver.FindElements(
                    By.CssSelector("table tbody tr")
                );

            Assert.Multiple(() =>
            {
                Assert.That(
                    tabla.Displayed,
                    Is.True,
                    "La tabla de productos debe mostrarse."
                );

                Assert.That(
                    filas.Count,
                    Is.GreaterThan(0),
                    "La tabla debe contener al menos un producto."
                );
            });
        }

        [Test]
        public void ListaProductos_ProductoInexistente_NoDebeAparecer()
        {
            const string productoInexistente =
                "PRODUCTO_QUE_NO_EXISTE_987654321";

            string contenidoPagina =
                Driver.FindElement(By.TagName("body")).Text;

            Assert.That(
                contenidoPagina,
                Does.Not.Contain(productoInexistente),
                "La lista no debe mostrar productos inexistentes."
            );
        }

        [Test]
        public void ListaProductos_CantidadMaxima_DebeMostrarProductoCorrectamente()
        {
            string nombreProducto =
                $"Producto Lectura Limite {DateTime.Now:HHmmss}";

            CrearProducto(
                nombreProducto,
                "Producto creado para comprobar lectura límite.",
                "100",
                "999999"
            );

            Driver.Navigate().GoToUrl(UrlLista);

            wait.Until(d =>
                d.FindElement(By.CssSelector("table tbody tr"))
                 .Displayed
            );

            IReadOnlyCollection<IWebElement> filas =
                Driver.FindElements(
                    By.CssSelector("table tbody tr")
                );

            IWebElement? filaProducto = filas.FirstOrDefault(fila =>
                fila.Text.Contains(nombreProducto) &&
                fila.Text.Contains("999999")
            );

            Assert.That(
                filaProducto,
                Is.Not.Null,
                "Debe aparecer el producto con cantidad máxima 999999."
            );
        }
    }
}
