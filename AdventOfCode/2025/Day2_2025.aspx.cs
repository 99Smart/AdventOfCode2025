using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AdventOfCode
{
    public partial class Day2_2025 : System.Web.UI.Page
    {
        Int64 totalInvalidIDs = 0;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);

            // Each range is separated by a comma.
            String[] idRanges = contents[0].Split(',');

            foreach (String idRange in idRanges)
            {
                // The range start and end values are separated by a dash.
                String[] rangeValues = idRange.Split('-');
                Int64 startValue = Int64.Parse(rangeValues[0]);
                Int64 endValue = Int64.Parse(rangeValues[1]);

                // Go through each range and check for invalid values.
                for (Int64 i = startValue; i <= endValue; i++)
                {
                    if (!isValid(i.ToString(), cbAnyRepetition.Checked))
                    {
                        totalInvalidIDs += i;
                    }
                }
            }

            lblResult.Text = "The total of the invalid ID's is " + totalInvalidIDs;
        }

        private Boolean isValid(String id, Boolean anyRepetition)
        {
            if (!anyRepetition)
            {
                // For even numbers, check if they are repeated sequences.
                if (id.Length % 2 == 0)
                {
                    String idString = id.ToString();

                    String firstHalf = idString.Substring(0, idString.Length / 2);
                    String secondHalf = idString.Substring(idString.Length / 2);

                    // If the ID is made up of one sequence repeated twice, it's invalid.
                    if (firstHalf == secondHalf)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    // If it's an uneven number, it has to be valid because it's not a repeated sequence.
                    return true;
                }
            }
            else
            {
                // Find common denominators
                List<int> commonDenominators= new List<int>();

                for (int i = 1; i < id.Length; i++)
                {
                    if (id.Length % i == 0)
                    {
                        commonDenominators.Add(i);
                    }
                }

                // Check for any repeated sequences in the ID.
                foreach (int num in commonDenominators)
                {
                    String sequence = id.Substring(0, num);
                    int multiplier = id.Length / num;
                    String multipliedSequence = "";

                    for (int i = 1; i <= multiplier; i++)
                    {
                        multipliedSequence += sequence;
                    }

                    if (multipliedSequence == id)
                    {
                        return false;
                    }
                }

                return true;
            }
        }
    }
}