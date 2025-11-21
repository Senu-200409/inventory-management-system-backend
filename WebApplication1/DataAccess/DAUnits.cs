using biZTrack.Static;
using InventoryPro.Models;
using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using InventoryPro.Database_Layer;
using InventoryPro.Interfaces;

namespace InventoryPro.DataAccess
{
    public class DAUnits : IUnits
    {
        private readonly string ProcedureName = "InventoryUnits";

        public Response GetAllUnits(UnitsRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "1";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<UnitsModel> UnitList = new List<UnitsModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        UnitsModel Unit = new UnitsModel
                        {

                            UnitID = row["UnitID"].ToString(),
                            UnitName = row["UnitName"].ToString(),
                            Status = row["Status"].ToString(),


                        };
                        UnitList.Add(Unit);
                    }

                    result.StatusCode = 200;
                    result.ResultSet = UnitList;
                }
                else
                {
                    LogHandler.WriteToLog(res.ExceptionMessage, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }

                return result;
            }
        }



        public Response GetUnitsByUnitId(UnitsRequestAPI requestAPI)
        {

            Response result = new Response();
            requestAPI.ActionType = "2";

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);
                if (res.ResultStatusCode == "1")
                {
                    List<UnitsModel> UnitList = new List<UnitsModel>();
                    foreach (DataRow row in res.ResultDataTable.Rows)
                    {
                        UnitsModel Unit = new UnitsModel
                        {
                            UnitID = row["UnitID"].ToString(),
                            UnitName = row["UnitName"].ToString(),
                            Status = row["Status"].ToString(),
                        };
                        UnitList.Add(Unit);
                    }
                    result.StatusCode = 200;
                    result.ResultSet = UnitList;
                }
                else
                {
                    LogHandler.WriteToLog(res.ExceptionMessage, System.Reflection.MethodBase.GetCurrentMethod().Name);
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
                return result;
            }
        }



        public Response AddUnitsDetails(UnitsRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "3"; // Example ActionType for adding a category

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                if (res.ResultStatusCode == "1")
                {
                    result.StatusCode = 200;
                    result.Result = "Unit added successfully!";
                }
                else
                {
                    result.StatusCode = 500;
                    result.Result = res.ExceptionMessage;
                }
            }
            return result;
        }



        public Response PutUnitsDetails(UnitsRequestAPI requestAPI)
        {
            Response result = new Response();
            requestAPI.ActionType = "4"; // Update

            using (var dbConnect = new DBconnect())
            {
                ProcedureDBModel res = dbConnect.ProcedureRead(requestAPI, ProcedureName);

                result.StatusCode = res.ResultStatusCode == "1" ? 200 : 400;
                result.Result = res.Result;
            }

            return result;
        }
    }
}