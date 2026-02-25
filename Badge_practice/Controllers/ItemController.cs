using Badge_practice.Interface;
using Badge_practice.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Badge_practice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly IpersonService _personService;

        public ItemController(IpersonService service)
        {
            _personService = service;
            
        }

        [HttpGet("Getpersondetails")]
        public ActionResult Get()
        {
            var ok=_personService.GetAll();
            return Ok(ok);
                


        }

        [HttpPost]

        public ActionResult post(Person newperson)
        {
            _personService.AddPerson(newperson);
            return Ok();

        }

        [HttpPut("{id}")]
        public ActionResult update(int id, Person up)
        {
            _personService.updatePerson(id, up);
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult delete(int id)
        {
           _personService.Delete(id);
            return Ok();
        }
        [HttpGet("id")]
        public ActionResult Get(int id)
        {
            var ok=_personService.Get(id);
            if (ok == null)
                return NotFound("not found");
            return Ok(ok);
        }
    }
}
