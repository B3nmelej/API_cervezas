using System.Diagnostics;
using System.Runtime.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Regular_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class SomeController : ControllerBase
    {
        [HttpGet("Sync")]
        public IActionResult GetSync()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            stopwatch.Start();

            Thread.Sleep(1000);
            Console.WriteLine("Conexion a base de datos Terminada");

            Thread.Sleep(1000);
            Console.WriteLine("Envío de mail terminado");

            System.Console.WriteLine("Todo ha Terminado");

            stopwatch.Stop();

            return Ok();
        }

        [HttpGet("Async")]
        public async Task<IActionResult> GetAsync()
        {
            var task1 = new Task(() =>
            {
                Thread.Sleep(1000);
                System.Console.WriteLine("Conexion a Base de datos Terminada");
            });

            task1.Start();
            System.Console.WriteLine("Hago otra cosa");

            await task1;
            System.Console.WriteLine("Todo ha terminado");
            return Ok();

            //Esto se puede puede simplificar y modernizar  de la siguiente manera:

            /* var taskAsync= await Task.Run(() =>
            {
                Thread.Sleep(1000);
                System.Console.WriteLine("Conexion a base de datos Terminada");
            }); */
        }
    }

    
}