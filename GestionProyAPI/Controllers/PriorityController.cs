using GestionProyAPI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace GestionProyAPI.Controllers
{
    [RoutePrefix("api/priority")]
    public class PriorityController : ApiController
    {
        private PriorityServices priorityService = new PriorityServices();

        [Route("all")]
        [HttpGet]
        public IHttpActionResult GetPriorities()
        {
            var priorities = priorityService.GetPriorities();

            return Ok(priorities);
        }

        [Route("{id:int}")]
        [HttpGet]
        public IHttpActionResult GetPriotityID(int id)
        {
            string priority = priorityService.GetPriotityID(id);

            return Ok(priority);
        }
    }
}
