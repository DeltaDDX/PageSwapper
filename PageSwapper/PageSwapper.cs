using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PageSwapper
{

    public partial class PageSwapper : Form
    {

        static int[] _exampleFrames = { 1, 2, 3, 2, 1, 5, 2, 1, 6, 2, 5, 6, 3, 1, 3, 6, 1, 2, 4, 3 };
        private const int cacheSize = 3;

        private int usageTime = 0;
        struct CacheSlot
        {
            public int index;
            public int frame;
            public int lastUsed;
        }

        private CacheSlot[] currentCache = new CacheSlot[cacheSize];

        public PageSwapper()
        {
            InitializeComponent();
        }

        

        private bool CheckDuplicate(int frame)
        { 
            for (int i = 0; i < cacheSize; i++) 
            { 
                if (frame == currentCache[i].frame)
                {
                    currentCache[i].lastUsed = usageTime;
                    return true;
                }
            }
            return false;
        }

        #region Ejection Algorithms

        private void FIFO_Ejection()
        {

        }
        private void LRU_Ejection()
        {

        }
        private void LFU_Ejection()
        {

        }
        private void Optimal_Ejection()
        {

        }

        private void InsertNewPage()
        {

        }

        #endregion

        //Bad practice but helps to specify it is for the data grid view.
        public void PageDataSet(int page, int cache1, int cache2, int cache3, bool faultBool, int faultCount)
        {
            pageDataView.Rows.Add(page, cache1, cache2, cache3, faultBool, faultCount);
        }

        private void pageExecuteButton_Click(object sender, EventArgs e)
        {
            
            Array.Clear(currentCache, 0, currentCache.Length); //Clears current cache
            usageTime = 0;
            pageDataView.Rows.Clear();


            //Converts page input string into usable int array
            string input = pageInputTextBox.Text;
            int[] framesArray = input 
                .Split(new[] {','}, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.Parse(s.Trim()))
                .ToArray();


            if (radioBtnFIFO.Checked)
            {
                foreach (int num in framesArray)
                {
                    if (!CheckDuplicate(currentCache[num].frame))
                    {
                        FIFO_Ejection();

                    }
                    

                    PageDataSet();
                }
            }

            else if (radioBtnLRU.Checked)
            {

            }

            else if (radioBtnLFU.Checked)
            {

            }

            else if (radioBtnOptimal.Checked)
            {

            }

        }
    }
}
