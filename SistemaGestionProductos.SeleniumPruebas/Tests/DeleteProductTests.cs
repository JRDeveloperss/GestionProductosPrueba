using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SistemaGestionProductos.SeleniumPruebas.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionProductos.SeleniumPruebas.Tests
{
    public class DeleteProductTests : TestBase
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
        public void PrepararEliminacion()
        {
            wait = new WebDriverWait(
                Driver,
                TimeSpan.FromSeconds(10)
            );

            IniciarSesion();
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

        private IWebElement BuscarFilaProducto(
            string nombreProducto)
        {
            Driver.Navigate().GoToUrl(UrlLista);

            wait.Until(d =>
                d.FindElements(
                    By.CssSelector("table tbody tr")
                ).Count > 0
            );

            IReadOnlyCollection<IWebElement> filas =
                Driver.FindElements(
                    By.CssSelector("table tbody tr")
                );

            IWebElement? filaProducto = filas.FirstOrDefault(
                fila => fila.Text.Contains(nombreProducto)
            );

            Assert.That(
                filaProducto,
                Is.Not.Null,
                $"No se encontró el producto {nombreProducto}."
            );

            return filaProducto!;
        }

        private void AbrirEliminacion(
            string nombreProducto)
        {
            IWebElement filaProducto =
                BuscarFilaProducto(nombreProducto);

            IWebElement enlaceEliminar =
                filaProducto.FindElement(
                    By.LinkText("Eliminar")
                );

            enlaceEliminar.Click();

            wait.Until(d =>
                d.FindElement(
                    By.Id("btnConfirmarEliminar")
                ).Displayed
            );
        }

        private bool ProductoApareceEnLista(
            string nombreProducto)
        {
            Driver.Navigate().GoToUrl(UrlLista);

            wait.Until(d =>
                d.FindElement(By.TagName("body")).Displayed
            );

            string contenidoPagina =
                Driver.FindElement(By.TagName("body")).Text;

            return contenidoPagina.Contains(nombreProducto);
        }

        [Test]
        public void EliminarProducto_Confirmar_DebeDesaparecerDeLaLista()
        {
            string nombreProducto =
                $"Producto Eliminar {DateTime.Now:HHmmssfff}";

            CrearProducto(
                nombreProducto,
                "Producto creado para prueba de eliminación.",
                "400",
                "8"
            );

            AbrirEliminacion(nombreProducto);

            Driver.FindElement(
                By.Id("btnConfirmarEliminar")
            ).Click();

            wait.Until(d =>
                d.Url.Contains(
                    "/Productos/ListaProductosIndex"
                )
            );

            bool productoExiste =
                ProductoApareceEnLista(nombreProducto);

            Assert.That(
                productoExiste,
                Is.False,
                "El producto eliminado no debe aparecer en la lista."
            );
        }

        [Test]
        public void EliminarProducto_Cancelar_DebePermanecerEnLaLista()
        {
            string nombreProducto =
                $"Producto Cancelar {DateTime.Now:HHmmssfff}";

            CrearProducto(
                nombreProducto,
                "Producto creado para probar cancelación.",
                "250",
                "4"
            );

            AbrirEliminacion(nombreProducto);

            Driver.FindElement(
                By.Id("btnCancelarEliminar")
            ).Click();

            wait.Until(d =>
                d.Url.Contains(
                    "/Productos/ListaProductosIndex"
                )
            );

            bool productoExiste =
                ProductoApareceEnLista(nombreProducto);

            Assert.That(
                productoExiste,
                Is.True,
                "El producto debe permanecer después de cancelar."
            );
        }

        [Test]
        public void EliminarProducto_IdInexistente_DebeMostrarNotFound()
        {
            const int idInexistente = 999999999;

            Driver.Navigate().GoToUrl(
                $"{UrlBase}/Productos/Eliminar/{idInexistente}"
            );

            wait.Until(d =>
                d.FindElement(By.TagName("body")).Displayed
            );

            Assert.That(
                Driver.PageSource,
                Does.Contain("404").Or.Contain("Not Found"),
                "El sistema debe responder de forma controlada ante un ID inexistente."
            );
        }
    }
}
