using GestionProyAPI.Models;
using GestionProyAPI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;


namespace GestionProyAPI.Controllers
{
    [RoutePrefix("api/states")]
    public class StatesController : ApiController
    {
        private StateServices stateService = new StateServices();

        [Route("all")]
        [HttpGet]
        public IHttpActionResult GetStates()
        {
            var states = stateService.GetStates();

            return Ok(states);
        }

        [Route("{id:int}")]
        [HttpGet]
        public IHttpActionResult GetStateID(int id)
        {
            string state = stateService.GetStateID(id);

            return Ok(state);
        }

        [Route("project")]
        [HttpGet]
        public IHttpActionResult GetStatesProject()
        {
            var states = stateService.GetByEntity("Proyecto");

            return Ok(states);
        }

        [Route("task")]
        [HttpGet]
        public IHttpActionResult GetStatesTask()
        {
            var states = stateService.GetByEntity("Tarea");

            return Ok(states);
        }
    }
}
