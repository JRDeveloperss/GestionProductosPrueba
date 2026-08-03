using AventStack.ExtentReports;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SistemaGestionProductos.SeleniumPruebas.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionProductos.SeleniumPruebas.Base
{
    public abstract class TestBase
    {
        protected IWebDriver Driver = null!;
        protected ExtentTest Test = null!;

        private static ExtentReports Extent = null!;

        [OneTimeSetUp]
        public void ConfigurarReporte()
        {
            Extent = ReportManager.ObtenerInstancia();
        }

        [SetUp]
        public void PrepararPrueba()
        {
            Driver = new ChromeDriver();
            Driver.Manage().Window.Maximize();

            string nombrePrueba =
                TestContext.CurrentContext.Test.Name;

            Test = Extent.CreateTest(nombrePrueba);
        }

        [TearDown]
        public void FinalizarPrueba()
        {
            string nombrePrueba =
                TestContext.CurrentContext.Test.Name;

            TestStatus estado =
                TestContext.CurrentContext.Result.Outcome.Status;

            string? mensajeError =
                TestContext.CurrentContext.Result.Message;

            string rutaCaptura = TomarCaptura(nombrePrueba);

            switch (estado)
            {
                case TestStatus.Passed:
                    Test.Pass("La prueba finalizó correctamente.");
                    break;

                case TestStatus.Failed:
                    Test.Fail(
                        mensajeError ??
                        "La prueba finalizó con error."
                    );
                    break;

                case TestStatus.Skipped:
                    Test.Skip("La prueba fue omitida.");
                    break;

                default:
                    Test.Warning(
                        $"Estado de prueba: {estado}"
                    );
                    break;
            }

            if (File.Exists(rutaCaptura))
            {
                Test.AddScreenCaptureFromPath(
                    rutaCaptura,
                    "Captura del escenario"
                );
            }

            Driver.Quit();
            Driver.Dispose();

            ReportManager.GuardarReporte();
        }

        private string TomarCaptura(string nombrePrueba)
        {
            try
            {
                string nombreSeguro = string.Concat(
                    nombrePrueba.Select(caracter =>
                        Path.GetInvalidFileNameChars()
                            .Contains(caracter)
                            ? '_'
                            : caracter
                    )
                );

                string carpetaProyecto = Path.GetFullPath(
                    Path.Combine(
                        AppContext.BaseDirectory,
                        "..",
                        "..",
                        ".."
                    )
                );

                string carpetaCapturas = Path.Combine(
                    carpetaProyecto,
                    "Screenshots"
                );

                Directory.CreateDirectory(carpetaCapturas);

                string fechaHora =
                    DateTime.Now.ToString("yyyyMMdd_HHmmssfff");

                string nombreArchivo =
                    $"{nombreSeguro}_{fechaHora}.png";

                string rutaCompleta = Path.Combine(
                    carpetaCapturas,
                    nombreArchivo
                );

                Screenshot captura =
                    ((ITakesScreenshot)Driver).GetScreenshot();

                captura.SaveAsFile(rutaCompleta);

                return rutaCompleta;
            }
            catch (Exception excepcion)
            {
                Test.Warning(
                    $"No se pudo generar la captura: {excepcion.Message}"
                );

                return string.Empty;
            }
        }
    }
}
