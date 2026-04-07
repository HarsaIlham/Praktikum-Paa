using Microsoft.AspNetCore.Mvc;
using PercobaanApi1.Context;
using PercobaanApi1.Models;
namespace PercobaanApi1.Controllers
{
    [Route("api/person")]
    [ApiController]
    public class PersonController : Controller
    {
        private string _constr;

        public PersonController(IConfiguration configuration)
        {
            _constr = configuration.GetConnectionString("koneksi");

        }

        [HttpGet]
        public IActionResult ListPerson()
        {
            PersonContext context = new PersonContext(this._constr);
            List<Person> list = context.ListPerson();
            return Ok(list);
        }

        [HttpPost]
        public IActionResult PostPerson([FromBody] Person person)
        {
            try
            {
                PersonContext context = new PersonContext(this._constr);
                if(context.TambahPerson(person))
                {
                    return Ok($"{person.Nama} berhasil ditambahkan");
                }
                else
                {
                    return BadRequest($"{person.Nama} gagal ditambahkan");
                }
            } catch (Exception ex)
            {
                return StatusCode(500, $"{person.Nama} gagal ditambahkan \n{ex.Message}");
            }
        }

    }
}
