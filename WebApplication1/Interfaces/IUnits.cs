using InventoryPro.Models.RequestApiModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryPro.Models;

namespace InventoryPro.Interfaces
{
    public interface IUnits
    {
        Response AddUnitsDetails(UnitsRequestAPI requestAPI);
        Response GetAllUnits(UnitsRequestAPI requestAPI);
        Response GetUnitsByUnitId(UnitsRequestAPI requestAPI);
        Response PutUnitsDetails(UnitsRequestAPI requestAPI);

        //Response DeleteUnitsDetails(GetUnitsModel addUnits);

    }
}