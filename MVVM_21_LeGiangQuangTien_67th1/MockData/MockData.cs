using MVVM_21_LeGiangQuangTien_67th1.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_21_LeGiangQuangTien_67th1.MockData
{
    public static class MockData
    {

        static ObservableCollection<StripModel> MockData_Strips =
           new ObservableCollection<StripModel> {
               new StripModel("Tầng 1","CSA1",5.3,"DL+LL","Min",50,0.3),
               new StripModel("Tầng 1","CSA2",5.6,"DL+LL","Max",55,0.3),
           };

    }
}
