using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Lessn2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventControllers : ControllerBase
    {
        public static List<Event> events=new List<Event> { new Event { Id=1,Title="Bar Mitzva",Start=new DateTime(),End=new DateTime()} , 
            new Event { Id = 2, Title = "Wedding", Start = new DateTime(), End = new DateTime() } }; 
        // GET: api/<EventControllers>
        [HttpGet]
        public IEnumerable<Event> Get()
        {
            return events;
        }

        // GET api/<EventControllers>/5
        [HttpGet("{id}")]
        public Event Get(int id)
        {
            return events.Find(x=> x.Id == id);
        }

        // POST api/<EventControllers>
        [HttpPost]
        public void Post([FromBody] Event value)
        {
            events.Add(value);
        }

        // PUT api/<EventControllers>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Event value)
        {
            var index =events.FindIndex(x=> x.Id == id);
            events[index].End= value.End;
            events[index].Start= value.Start;
            events[index].Title= value.Title;
        }

        // DELETE api/<EventControllers>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var e=events.Find(x=> x.Id == id);
            events.Remove(e);
        }
    }
}
