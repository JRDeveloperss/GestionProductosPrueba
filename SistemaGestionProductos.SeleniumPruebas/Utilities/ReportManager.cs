using System;
using System.Collections.Generic;
using System.Text;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace SistemaGestionProductos.SeleniumPruebas.Utilities
{
    public static class ReportManager
    {
        private static ExtentReports? extent;

        public static ExtentReports ObtenerInstancia()
        {
            if (extent == null)
            {
                string carpetaProyecto = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", "..")
);

                string carpetaReportes = Path.Combine(
                    carpetaProyecto,
                    "Reports"
                );

                Directory.CreateDirectory(carpetaReportes);

                string rutaReporte = Path.Combine(
                    carpetaReportes,
                    "ReporteSelenium.html"
                );

                var reporter = new ExtentSparkReporter(rutaReporte);

                reporter.Config.DocumentTitle =
                    "Reporte de Pruebas Selenium";

                reporter.Config.ReportName =
                    "Sistema de Gestión de Productos";

                extent = new ExtentReports();

                extent.AttachReporter(reporter);

                extent.AddSystemInfo("Proyecto",
                    "Sistema de Gestión de Productos");

                extent.AddSystemInfo("Herramienta",
                    "Selenium WebDriver");

                extent.AddSystemInfo("Framework",
                    "NUnit");

                extent.AddSystemInfo("Navegador",
                    "Google Chrome");
            }

            return extent;
        }

        public static void GuardarReporte()
        {
            extent?.Flush();
        }
    }
}
