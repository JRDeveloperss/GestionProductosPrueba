using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SistemaGestionProductos.SeleniumPruebas.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionProductos.SeleniumPruebas.Tests
{
    public class UpdateProductTests : TestBase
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
        public void PrepararEdicion()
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

        private IWebElement BuscarFilaProducto(string nombreProducto)
        {
            Driver.Navigate().GoToUrl(UrlLista);

            wait.Until(d =>
                d.FindElements(By.CssSelector("table tbody tr"))
                 .Count > 0
            );

            IReadOnlyCollection<IWebElement> filas =
                Driver.FindElements(
                    By.CssSelector("table tbody tr")
                );

            IWebElement? filaProducto = filas.FirstOrDefault(fila =>
                fila.Text.Contains(nombreProducto)
            );

            Assert.That(
                filaProducto,
                Is.Not.Null,
                $"No se encontró el producto {nombreProducto} en la lista."
            );

            return filaProducto!;
        }

        private void AbrirEdicion(string nombreProducto)
        {
            IWebElement filaProducto =
                BuscarFilaProducto(nombreProducto);

            IWebElement enlaceEditar =
                filaProducto.FindElement(
                    By.LinkText("Editar")
                );

            enlaceEditar.Click();

            wait.Until(d =>
                d.FindElement(By.Id("Nombre")).Displayed
            );
        }

        private void LimpiarYEscribir(
            string idCampo,
            string valor)
        {
            IWebElement campo =
                Driver.FindElement(By.Id(idCampo));

            campo.Clear();
            campo.SendKeys(valor);
        }

        [Test]
        public void EditarProducto_DatosValidos_DebeActualizarProducto()
        {
            string nombreOriginal =
                $"Producto Editar {DateTime.Now:HHmmssfff}";

            string nombreActualizado =
                $"Producto Actualizado {DateTime.Now:HHmmssfff}";

            CrearProducto(
                nombreOriginal,
                "Producto creado para prueba de edición.",
                "500",
                "10"
            );

            AbrirEdicion(nombreOriginal);

            LimpiarYEscribir("Nombre", nombreActualizado);

            LimpiarYEscribir(
                "Descripcion",
                "Descripción modificada mediante Selenium."
            );

            LimpiarYEscribir("Precio", "750");
            LimpiarYEscribir("Cantidad", "20");

            Driver.FindElement(By.Id("btnGuardarCambios"))
                  .Click();

            wait.Until(d =>
                d.Url.Contains(
                    "/Productos/ListaProductosIndex"
                )
            );

            IWebElement filaActualizada =
                BuscarFilaProducto(nombreActualizado);

            Assert.Multiple(() =>
            {
                Assert.That(
                    filaActualizada.Text,
                    Does.Contain(nombreActualizado),
                    "Debe aparecer el nombre actualizado."
                );

                Assert.That(
                    filaActualizada.Text,
                    Does.Contain("20"),
                    "Debe aparecer la cantidad actualizada."
                );

                Assert.That(
                    filaActualizada.Text,
                    Does.Not.Contain(nombreOriginal),
                    "No debe mantenerse el nombre anterior."
                );
            });
        }

        [Test]
        public void EditarProducto_SinNombre_DebeMostrarValidacion()
        {
            string nombreOriginal =
                $"Producto Negativo {DateTime.Now:HHmmssfff}";

            CrearProducto(
                nombreOriginal,
                "Producto para validación negativa.",
                "300",
                "5"
            );

            AbrirEdicion(nombreOriginal);

            IWebElement campoNombre =
                Driver.FindElement(By.Id("Nombre"));

            campoNombre.Clear();

            Driver.FindElement(By.Id("btnGuardarCambios"))
                  .Click();

            IWebElement mensajeNombre = wait.Until(d =>
                d.FindElement(
                    By.CssSelector(
                        "[data-valmsg-for='Nombre']"
                    )
                )
            );

            Assert.That(
                mensajeNombre.Text,
                Is.Not.Empty,
                "Debe mostrarse una validación cuando el nombre está vacío."
            );
        }

        [Test]
        public void EditarProducto_CantidadMaxima_DebeActualizarCorrectamente()
        {
            string nombreProducto =
                $"Producto Limite Editar {DateTime.Now:HHmmssfff}";

            CrearProducto(
                nombreProducto,
                "Producto para prueba de cantidad máxima.",
                "100",
                "1"
            );

            AbrirEdicion(nombreProducto);

            LimpiarYEscribir("Cantidad", "999999");

            Driver.FindElement(By.Id("btnGuardarCambios"))
                  .Click();

            wait.Until(d =>
                d.Url.Contains(
                    "/Productos/ListaProductosIndex"
                )
            );

            IWebElement filaActualizada =
                BuscarFilaProducto(nombreProducto);

            Assert.That(
                filaActualizada.Text,
                Does.Contain("999999"),
                "Debe mostrarse la cantidad máxima después de actualizar."
            );
        }
    }
}
