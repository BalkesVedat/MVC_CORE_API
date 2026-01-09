using API_Client.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace API_Client.Controllers
{
    public class UrunlerController : Controller
    {
        public async Task<IActionResult> Index()
        {
            HttpClient client = new HttpClient();
            // client.BaseAddress = new Uri("https://localhost:7018/NorthWindAPI");

            //  HttpContent content = await

            HttpResponseMessage msg = await client.GetAsync("https://localhost:7018/NorthWindAPI");

            string data = "";

            if (msg != null && msg.StatusCode == System.Net.HttpStatusCode.OK) { 
            
                HttpContent content = msg.Content;

                data = await content.ReadAsStringAsync();
            }

            List<Urunler>? liste = JsonConvert.DeserializeObject<List<Urunler>>(data);

            return View(liste);
        }
    }
}
