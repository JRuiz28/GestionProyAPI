using GestionProyAPI.DataSets.DataSetGestionProyTableAdapters;
using GestionProyAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GestionProyAPI.Services
{
    public class StateServices
    {
        // Declare Adapter.
        private StateTableAdapter stateAdapter;

        public StateServices()
        {
            stateAdapter = new StateTableAdapter();
        }

        public List<StateModel> GetStates()
        {
            var data = stateAdapter.GetData();

            List<StateModel> States = new List<StateModel>();

            foreach (var state in data)
            {
                States.Add(new StateModel
                {
                    ID = state.pk_id,
                    Name = state.name,
                    Entity = state.entity,
                });
            }

            return States;
        }

        public int? GetIdByNameAndEntity(string name, string entity)
        {
            var states = stateAdapter.GetIDbyNameAndEntity("Cerrado", "Proyecto");

            if (states.Count == 0)
            {
                return null;
            }

            var state = states[0];

            return state.pk_id;
        }

        public List<StateModel> GetByEntity(string entity)
        {
            var states = stateAdapter.GetDataByEntity(entity);

            if (states.Count == 0)
            {
                return null;
            }

            List<StateModel> States = new List<StateModel>();

            foreach (var state in states)
            {
                States.Add(new StateModel
                {
                    ID = state.pk_id,
                    Name = state.name,
                    Entity = state.entity,
                });
            }

            return States;
        }

        public string GetStateID(int ID)
        {
            var states = stateAdapter.GetDataByID(ID);

            if (states.Count == 0)
            {
                return null;
            }

            var state = states[0];

            return state.name;
        }
    }
}