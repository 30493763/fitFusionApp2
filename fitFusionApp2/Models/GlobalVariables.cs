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

        public static int minAge = 16; public static int maxAge = 100;
    }
}
