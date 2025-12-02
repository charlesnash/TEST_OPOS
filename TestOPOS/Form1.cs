using CheckOutSolution;
using OposPOSPrinter_CCO;

namespace TestOPOS
{
    public partial class Form1 : Form
    {
        List<String> DeviceName;
        private OPOSPOSPrinter posPrinter;
        public Form1()
        {
            InitializeComponent();
            posPrinter = new OPOSPOSPrinter();
            DeviceName = RegistryHelper.GetLDNFromReg();
            connectPrinter();
        }

              
        public long connectPrinter()
        {
            string selectedLogicalName = DeviceName[0].ToString();
            int errCodeopen = posPrinter.Open(selectedLogicalName);

            if (errCodeopen == 106)
            {
                // Already open, safe to continue
                errCodeopen = 0;
            }

            int errCodeclaim = posPrinter.ClaimDevice(0);
            posPrinter.DeviceEnabled = true;
            if (errCodeopen != 0)
            {
               
                MessageBox.Show("Failed : Printer Device Not Connected ",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return errCodeopen; 
            }
            else if (errCodeclaim != 0)
            {
                MessageBox.Show("Failed : Printer Device Not Connected ",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return errCodeclaim; 
            }
            else if (posPrinter.DeviceEnabled == false)
            {
                MessageBox.Show("Failed : Printer Device Not Connected ",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1; 
            }
            else
            {
                //MessageBox.Show("Success 🎉 , Now Print !");
            }

            // Success
            return 0;
        }
       
        private void button1_Click(object sender, EventArgs e)
        {
            int station = 2;
            posPrinter.PrintBitmap(station, "nash.bmp", 225, -2);
            posPrinter.PrintNormal(station, "\x1B|cA\x1B|bCCheck Out Solution\n");//center
            posPrinter.PrintNormal(station, "ESC|cA\x1B|uChttps://nashindia.com/solutions/\n");//center
            posPrinter.PrintNormal(station, "ESC|cA\x1B|iCGo to Contact US..\n");//center
            posPrinter.PrintNormal(station, "\n\n");
            posPrinter.PrintNormal(station, "\n\n");
            posPrinter.PrintNormal(station, "\n\n");

            // Header
            posPrinter.PrintNormal(station, "Product          Weight   Rate    Amount\n\n");
            posPrinter.PrintNormal(station, "----------------------------------------------\n");
        }
    }
}
