using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NorthwindAPI.Models;


namespace NorthwindAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class NorthWindAPIController : ControllerBase
    { 
        ApidenemeContext DB = new ApidenemeContext();
        
        [HttpGet(Name = "UrunListele")]
        public IList<Urunler> UrunListeleGet()
        {        
            List<Urunler> liste = new List<Urunler>();
            liste = DB.Urunlers.ToList();
            return liste;
        }





    }
}
