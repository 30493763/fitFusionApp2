using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using fitFusionApp2.Models;
using System.Windows.Forms;

namespace fitFusionApp2.Models
{
    public static class GlobalVariables
    {
        public static Dictionary<Button, ColorPair> originalButtonColors { get; set; } = new Dictionary<Button, ColorPair>();

        public static int minAge = 16; 
        public static int maxAge = 100;

        public static decimal costPeak = 40m;
        public static decimal costOffPeak = 25m;
        public static decimal costStudent = 18m;

        public static decimal personalTrainer = 15m;
        public static decimal spa = 20m;
        public static decimal guestAllocation = 10m;
        public static decimal onSiteLocker = 5m;
        public static decimal defaultPerkCost = 10m;
        
        public static decimal directDebitDiscount = 0.9m;


    }
}
