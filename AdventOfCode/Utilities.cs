using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace AdventOfCode
{
    public static class Utilities
    {
        public static List<String> getFileContents(System.Web.UI.HtmlControls.HtmlInputFile fileInput)
        {
            if (fileInput.PostedFile != null)
            {
                System.IO.DirectoryInfo dirInfo = new System.IO.DirectoryInfo("F:\\dev\\AdventOfCode\\AdventOfCode\\AdventOfCode\\OutputFiles");

                if (!dirInfo.Exists)
                {
                    dirInfo.Create();
                }

                string outputFileName = dirInfo.FullName + "\\" + fileInput.PostedFile.FileName.Replace(".txt", "") + "-" + System.DateTime.Now.Month.ToString() + "-" + System.DateTime.Now.Day.ToString()+ "-"+ System.DateTime.Now.Year.ToString() + "--"+ System.DateTime.Now.Hour.ToString() + System.DateTime.Now.Minute.ToString() + ".txt";

                fileInput.PostedFile.SaveAs(outputFileName);

                using (StreamReader stream = new StreamReader(outputFileName))
                {
                    var contents = new List<string>();

                    while (stream.Peek() > -1)
                    {
                        String line = stream.ReadLine();

                        contents.Add(line);
                    }

                    stream.Close();

                    return contents;
                }
            }

            return null;
        }
    }
}