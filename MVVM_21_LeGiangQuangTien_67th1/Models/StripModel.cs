using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_21_LeGiangQuangTien_67th1.Models
{
    internal class StripModel
    {
        public string Id { get; set; }
        public string Story { get; set; }
        public string Name { get; set; }
        public string Station { get; set; }
        public string OutputCase { get; set; }
        public string Steptype { get; set; }
        public double Moment { get; set; }  //KNm
        public double CutWidth { get; set; } //(m)
        public double Height { get; set; } //Hs
        public double AsRequire { get; set; } //As tt
        public double AsDesign { get; set; } //As tk
        public StripResultModel Result { get; set; }
        public bool Check => AsDesign >= AsRequire;

        //constructor
        public StripModel(string story, string name, double station, string outputcase, string steptype,
            double moment, double cutwidth)
        {
            Story = story;
            Name = name;
            Station = station.ToString("0+00.00");
            OutputCase = outputcase;
            Steptype = steptype;
            Moment = moment;
            CutWidth = cutwidth;

        }

        //Tính toán diện tích cốt thép theo thiết kế As yêu cầu
        public double RequiredAs
        {
            get
            {
                double M = Moment * 1000000; //KNm -> Nmm
                double Rs = 280000000;//N/m2
                double z = 0.9 * Height;
                return M / (Rs * z) * 1e4; //m2 - cm2
            }
        }

    }
}
