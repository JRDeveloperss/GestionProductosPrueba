using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionProductos.SeleniumPruebas.Tests
{
    public class BrowserTests
    {
        private IWebDriver driver = null!;

        [SetUp]
        public void PrepararPrueba()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [Test]
        public void AbrirGoogleChrome()
        {
            driver.Navigate().GoToUrl("https://localhost:7025");

            Assert.That(
                driver.Title,
                Is.Not.Empty,
                "La página debería tener un título."
            );
        }

        [TearDown]
        public void FinalizarPrueba()
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}
