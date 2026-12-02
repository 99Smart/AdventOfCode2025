using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Net.Mime.MediaTypeNames;

namespace AdventOfCode
{
    public partial class Day1_2026 : Page
    {
        Hashtable shedContents = new Hashtable();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);
            
            foreach (String content in contents)
            {
                // Get the item number
                int number = int.Parse(content);

                // See if we've already found some for that item index.
                if (shedContents.Contains(number))
                {
                    int currentCount = (int)shedContents[number];
                    currentCount++;

                    // If we've already got some of that type, just increment the count in the list.
                    shedContents[number] = currentCount;
                }    
                else
                {
                    shedContents.Add(number, 1);
                }
            }

            IOrderedEnumerable<DictionaryEntry> shedContentsSorted;

            // Sort them according to which ID's have the most items or which ID's have the least items.
            if (cbLeastCommon.Checked)
            {
                shedContentsSorted = shedContents.Cast<DictionaryEntry>().OrderBy(entry => entry.Value);
            }
            else
            {
                shedContentsSorted = shedContents.Cast<DictionaryEntry>().OrderByDescending(entry => entry.Value);
            }

            int multipliedResult = 1;
            int count = 0;

            // Grab the first three in the list that we've already sorted and multiply those three ID's together.
            foreach (DictionaryEntry item in shedContentsSorted)
            {
                int value = (int)item.Key;

                multipliedResult = multipliedResult * value;

                count++;

                if (count == 3)
                {
                    break;
                }
            }
                
            lblResult.Text = "The current result is " + multipliedResult.ToString();
        }
    }
}