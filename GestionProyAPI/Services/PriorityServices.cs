using GestionProyAPI.DataSets.DataSetGestionProyTableAdapters;
using GestionProyAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GestionProyAPI.Services
{
    public class PriorityServices
    {
        // Declare Adapter.
        private PriorityTableAdapter priorityAdapter;

        public PriorityServices()
        {
            priorityAdapter = new PriorityTableAdapter();
        }


        public List<PriorityModel> GetPriorities()
        {
            var data = priorityAdapter.GetData();

            List<PriorityModel> priorities = new List<PriorityModel>();

            foreach (var priority in data)
            {
                priorities.Add(new PriorityModel
                {
                    ID = priority.pk_id,
                    Name = priority.name
                });
            }

            return priorities;
        }

        public string GetPriotityID(int ID)
        {
            var priotities = priorityAdapter.GetDataByID(ID);

            if (priotities.Count == 0)
            {
                return null;
            }

            var priotiry = priotities[0];

            return priotiry.name;
        }
    }
}