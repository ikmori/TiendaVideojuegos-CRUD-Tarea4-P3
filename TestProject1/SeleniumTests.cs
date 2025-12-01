using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers; 
using System;
using System.IO;


namespace TiendaJuegos.Tests
{
    [TestFixture]
    public class SeleniumTests
    {
        private IWebDriver driver;
        private ExtentReports extent;
        private ExtentTest test;
        private string baseUrl = "https://localhost:7215";
        private string usuario = "elliamprueba@email.com";
        private string password = "fZvKXUJ!4sdRTkY";

        [OneTimeSetUp]
        public void SetupReporting()
        {
            string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "Reportes");
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);

            var htmlReporter = new ExtentSparkReporter(Path.Combine(path, "ReportePruebas.html"));
            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);
        }

        [SetUp]
        public void Setup()
        {
            driver = new EdgeDriver();
            driver.Manage().Window.Maximize();
            test = extent.CreateTest(TestContext.CurrentContext.Test.Name);
        }

        [TearDown]
        public void Teardown()
        {
            try
            {
                // tomar captura de pantalla si el driver sigue vivo
                if (driver != null)
                {
                    string screenshotPath = TomarCaptura(driver, TestContext.CurrentContext.Test.Name);
                    test.AddScreenCaptureFromPath(screenshotPath);
                }

                // registrar resultado en el reporte
                var status = TestContext.CurrentContext.Result.Outcome.Status;
                if (status == NUnit.Framework.Interfaces.TestStatus.Failed)
                    test.Fail("Test Fallido: " + TestContext.CurrentContext.Result.Message);
                else
                    test.Pass("Test Exitoso");
            }
            finally
            {
                if (driver != null)
                {
                    driver.Quit();
                    driver.Dispose();
                    driver = null;
                }
            }
        }

        [OneTimeTearDown]
        public void EndReporting()
        {
            
            extent.Flush();
        }


        [Test] // HU 01: Login (Camino Feliz)
        public void Test_Login_Exitoso()
        {
            driver.Navigate().GoToUrl(baseUrl + "/Identity/Account/Login");

            driver.FindElement(By.Id("Input_Email")).SendKeys(usuario);
            driver.FindElement(By.Id("Input_Password")).SendKeys(password);
            driver.FindElement(By.Id("login-submit")).Click();

            
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            bool loginExitoso = wait.Until(d => d.PageSource.Contains("Logout") || d.PageSource.Contains("Hello"));

            Assert.IsTrue(loginExitoso, "El login falló o no redirigió correctamente.");
            test.Log(Status.Info, "Login realizado correctamente.");
        }

        [Test] // HU 02: Crear Videojuego (Camino Feliz)
        public void Test_Crear_Videojuego()
        {
            LoginPrevio(); 
            driver.Navigate().GoToUrl(baseUrl + "/Videojuegoes/Create");

            driver.FindElement(By.Id("Nombre")).SendKeys("Super Mario Test");
            driver.FindElement(By.Id("Genero")).SendKeys("Plataformas");
            driver.FindElement(By.Id("Precio")).SendKeys("50");
            driver.FindElement(By.Id("Calificacion")).SendKeys("10");

            driver.FindElement(By.CssSelector("input[type='submit']")).Click();

            
            Assert.IsTrue(driver.PageSource.Contains("Super Mario Test"), "El juego no aparece en la lista.");
            test.Log(Status.Info, "Juego creado y verificado en la tabla.");
        }

        [Test] // HU 03: Validación de precios (prueba de limites / negativa)
        public void Test_Validacion_Precio_Limite()
        {
            LoginPrevio();
            driver.Navigate().GoToUrl(baseUrl + "/Videojuegoes/Create");

            driver.FindElement(By.Id("Nombre")).SendKeys("Juego Caro");
            driver.FindElement(By.Id("Genero")).SendKeys("RPG");
            driver.FindElement(By.Id("Precio")).SendKeys("500"); // Limite excedido ya que el maxiomo es 200
            driver.FindElement(By.Id("Calificacion")).SendKeys("5");

            driver.FindElement(By.CssSelector("input[type='submit']")).Click();

            
            bool errorVisible = driver.PageSource.Contains("El precio debe estar entre 1 y 200");
            Assert.IsTrue(errorVisible, "No se mostró el error de validación de precio.");
            test.Log(Status.Info, "El sistema bloqueó correctamente el precio fuera de rango.");
        }

        [Test] // HU 04: Editar Videojuego (CRUD)
        public void Test_Editar_Videojuego()
        {
            LoginPrevio();
            driver.Navigate().GoToUrl(baseUrl + "/Videojuegoes");

            var btnEdit = driver.FindElement(By.LinkText("Edit"));
            btnEdit.Click();

            var campoNombre = driver.FindElement(By.Id("Nombre"));
            campoNombre.Clear();
            campoNombre.SendKeys("Nombre Editado");

            driver.FindElement(By.CssSelector("input[type='submit']")).Click();

            Assert.IsTrue(driver.PageSource.Contains("Nombre Editado"), "El nombre no se actualizó.");
            test.Log(Status.Info, "Edición completada con éxito.");
        }

        [Test] // HU 05: Eliminar Videojuego (CRUD)
        public void Test_Eliminar_Videojuego()
        {
            LoginPrevio();
            driver.Navigate().GoToUrl(baseUrl + "/Videojuegoes");

       
            driver.FindElement(By.LinkText("Delete")).Click();

 
            driver.FindElement(By.CssSelector("input[type='submit']")).Click();


            Assert.IsTrue(driver.Url.Contains("/Videojuegoes"), "No se redirigió al index tras eliminar.");
            test.Log(Status.Info, "Eliminación ejecutada.");
        }


        //
        private void LoginPrevio()
        {
            driver.Navigate().GoToUrl(baseUrl + "/Identity/Account/Login");
            driver.FindElement(By.Id("Input_Email")).SendKeys(usuario);
            driver.FindElement(By.Id("Input_Password")).SendKeys(password);
            driver.FindElement(By.Id("login-submit")).Click();
        }

        private string TomarCaptura(IWebDriver driver, string nombreTest)
        {
            ITakesScreenshot ts = (ITakesScreenshot)driver;
            Screenshot screenshot = ts.GetScreenshot();
            string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "Reportes", "Screenshots");
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);

            string finalPath = Path.Combine(path, nombreTest + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png");
            screenshot.SaveAsFile(finalPath);
            return finalPath;
        }
    }
}