using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Collections;
using System.Text.RegularExpressions;
using System.Configuration;

namespace Gazette_Folder_Processor
{
    public partial class Form1 : Form
    {
        private string destinationFolder, sourceFolder;
        private qpFramework.Alex_Framework.getCurrentDirectoryName gcdn = new qpFramework.Alex_Framework.getCurrentDirectoryName();
        private qpFramework.Alex_Framework.ValidatePath vp = new qpFramework.Alex_Framework.ValidatePath();
        private ArrayList files;
        private bool overwrite = false, noOverwrite = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            sourceFolder = "";
            fbdh.ShowDialog();

            sourceFolder = fbdh.SelectedPath;
            this.listBox1.Items.Clear();
            this.listBox1.Items.Add(gcdn.getCurrentDirName(sourceFolder));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            destinationFolder = "";
            string rootFolder = ConfigurationManager.AppSettings["RootPath"]; 
            fdd.SelectedPath = rootFolder;
            fdd.ShowDialog();

            destinationFolder = fdd.SelectedPath;

            this.listBox2.Items.Clear();
            if (destinationFolder != rootFolder)
            {
                this.listBox2.Items.Add(gcdn.getCurrentDirName(destinationFolder));
                if (destinationFolder[destinationFolder.Length - 1] != Path.DirectorySeparatorChar)
                {
                    destinationFolder += Path.DirectorySeparatorChar;
                }
            }
            else
            {
                destinationFolder = "";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (destinationFolder == "" | sourceFolder == "" | destinationFolder == null | sourceFolder == null)
            {
                MessageBox.Show("Please choose the required directories first!", "Error!");
            }
            else
            {
                noOverwrite = false; 
                overwrite = false;
                files = new ArrayList();
                getFiles(sourceFolder);
                processFiles();
                if (!noOverwrite)
                {
                    MessageBox.Show("Done");
                }
            }
        }

        private void processFiles()
        {
            //bool ag = false, al = false, comm = false, cs = false, em = false, env = false, fin = false, forest = false, legass = false, misc = false, tour = false, trans = false;

            int unknownFins = 1;
            string lastLead = "";
            int preceedingNum = 0;
            foreach (string element in files)
            {
                if (!noOverwrite)
                {
                    if (Path.GetFileNameWithoutExtension(element) != "zzztop")
                    {
                        string theTitle;
                        string fileName = Path.GetFileNameWithoutExtension(element);
                        string fileExt = Path.GetExtension(element);
                        int breakPoint = 0;
                        bool found = false;
                        bool standardForm = true;
                        while (!found)
                        {
                            try
                            {
                                if ((Convert.ToInt32(fileName[breakPoint]) < 58) && (Convert.ToInt32(fileName[breakPoint]) > 47))
                                {
                                    found = true;
                                }
                                else
                                {
                                    breakPoint++;
                                }
                            }
                            catch (IndexOutOfRangeException ioorex)
                            {
                                standardForm = false;
                            }
                        }
                        string lead;
                        if (standardForm)
                        {
                            lead = fileName.Substring(0, breakPoint);
                        }
                        else
                        {
                            lead = fileName;
                        }
                        lead = lead.ToLower();

                        StreamReader SR = new StreamReader(element);
                        string text = SR.ReadToEnd();
                        SR.Close();
                        SR = null;

                        Regex titleRegex = new Regex("<h4>(.+?)</h4>", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace);
                        Match titleMatch = titleRegex.Match(text);

                        if (titleMatch.Success)
                        {
                            theTitle = titleMatch.Result("$1");
                            theTitle = theTitle.Replace("<br>", " ");
                            theTitle = theTitle.Replace("<i>", "");
                            theTitle = theTitle.Replace("</i>", "");
                            theTitle = theTitle.Replace("<em>", "");
                            theTitle = theTitle.Replace("</em>", "");
                            theTitle = theTitle.Replace(":", "");
                            theTitle = theTitle.Replace("  ", " ");
                            if (theTitle.Substring(0, 1) == " ")
                            {
                                theTitle = theTitle.Substring(1, theTitle.Length -1);
                            }
                            theTitle = theTitle.ToLowerInvariant().Replace("\r\n", "").Trim();
                            int newChar = Convert.ToInt32(theTitle[0]) - 32;
                            string myTempHolder = "";
                            for (int e = 0; e < theTitle.Length; e++)
                            {
                                if (e == 0)
                                {
                                    myTempHolder += Convert.ToChar(newChar);
                                }
                                else
                                {
                                    myTempHolder += theTitle[e];
                                }
                            }
                            theTitle = myTempHolder;
                        }
                        else
                        {
                            //MessageBox.Show("finfin -- " + element);
                            theTitle = unknownFins + "01_Notice";
                            unknownFins++;
                        }
                        //MessageBox.Show("Lead = " + lead);
                        //MessageBox.Show("PrevLead = " + lastLead);
                        if (lead != lastLead)
                        {
                            preceedingNum = 1;
                        }
                        else
                        {
                            preceedingNum++;
                        }
                        lastLead = lead;
                        string preceedingString = "";
                        if (preceedingNum < 10)
                        {
                            preceedingString = "0" + preceedingNum.ToString() + "_";
                        }
                        else
                        {
                            preceedingString = preceedingNum.ToString() + "_";
                        }
                        string tsl = "", fdp = "", ogc = "";
                        try
                        {
                            tsl = theTitle.Substring(0, 19);
                            ogc = theTitle.Substring(0, 22);
                            fdp = theTitle.Substring(0, 23);
                        }
                        catch (ArgumentOutOfRangeException aoorex)
                        { }

                        

                        if (tsl == "Timber sale licence")
                        {
                            theTitle = "Calling for tenders";
                        }
                        else if (fdp == "Forest development plan")
                        {
                            theTitle = "Forest development plan";
                        }
                        else if (theTitle == "Forest stewardship plan")
                        {
                            theTitle = "Forest Stewardship Plan";
                        }
                        else if (theTitle == "Restoration application")
                        {
                            theTitle = "Restoration applications";
                        }
                        else if (ogc == "Oil and gas commission")
                        {
                            theTitle = "Oil and Gas Commission";
                        }
                        else if (theTitle == "Notice to creditors and others")
                        {
                            theTitle = "Creditors of estates, notices to";
                        }
                        else if (theTitle == "Notice to creditors and others ")
                        {
                            theTitle = "Creditors of estates, notices to";
                        }
                        else if (theTitle == "Land disposition")
                        {
                            theTitle = "Dispositions of land";
                        }
                        else if (theTitle == "Pipeline application")
                        {
                            theTitle = "Pipeline applications";
                        }
                        else if (theTitle == "Filing report")
                        {
                            theTitle = "Filing reports programs, etc";
                        }
                        else if (theTitle == "Classification of arterial highway")
                        {
                            theTitle = "Classification of highways";
                        }
                        else if (theTitle == "Provisional certificate of title")
                        {
                            theTitle = "Provisional certificates of title";
                        }
                        string subDest = "";


                        if (lead == "prem")
                        {
                            subDest = destinationFolder + "00_Office of the Premier";
                            subDest = vp.valPath(subDest);

                            if (!Directory.Exists(subDest))
                            {
                                Directory.CreateDirectory(subDest);
                            }
                        }
                       //else if (lead == "aest")
                       // {
                       //     subDest = destinationFolder + "11_Ministry of Advanced Education, Skills and Training";
                       //     subDest = vp.valPath(subDest);

                       //     if (!Directory.Exists(subDest))
                       //     {
                       //         Directory.CreateDirectory(subDest);
                       //     }
                       // }
                        else if (lead == "agri")
                        {
                            subDest = destinationFolder + "11_Ministry of Agriculture";
                            subDest = vp.valPath(subDest);

                            if (!Directory.Exists(subDest))
                            {
                                Directory.CreateDirectory(subDest);
                            }
                        }
                        //else if (lead == "af")
                        //{
                        //  subDest = destinationFolder + "11_Ministry of Agriculture and Food";
                        //  subDest = vp.valPath(subDest);

                        //  if (!Directory.Exists(subDest))
                        //  {
                        //    Directory.CreateDirectory(subDest);
                        //  }
                        //}
                        else if (lead == "ag")
                        {
                            subDest = destinationFolder + "12_Ministry of Attorney General";
                            subDest = vp.valPath(subDest);

                            if (!Directory.Exists(subDest))
                            {
                                Directory.CreateDirectory(subDest);
                            }
                        }
                        else if (lead == "cfd")
                        {
                            subDest = destinationFolder + "13_Ministry of Children and Family Development";
                            subDest = vp.valPath(subDest);

                            if (!Directory.Exists(subDest))
                            {
                                Directory.CreateDirectory(subDest);
                            }
                        }
                        else if (lead == "citz")
                        {
                            subDest = destinationFolder + "14_Ministry of Citizens' Services and Technology";
                            subDest = vp.valPath(subDest);

                            if (!Directory.Exists(subDest))
                            {
                                Directory.CreateDirectory(subDest);
                            }

                            String cpDir = subDest + "01_Companies (public)";
                            if (!Directory.Exists(cpDir))
                            {
                              Directory.CreateDirectory(cpDir);
                            }

                            //String pDir = subDest + "02_Partnerships";
                            //if (!Directory.Exists(pDir))
                            //{
                            //  Directory.CreateDirectory(pDir);
                            //}

                            //String sDir = subDest + "03_Services";
                            //if (!Directory.Exists(sDir))
                            //{
                            //  Directory.CreateDirectory(sDir);
                            //}

                            String socDir = subDest + "02_Societies";
                            if (!Directory.Exists(socDir))
                            {
                              Directory.CreateDirectory(socDir);
                            }
                        }
                        else if (lead == "econ")
                        {
                          subDest = destinationFolder + "15_Ministry of Economic Development and Tourism";
                          subDest = vp.valPath(subDest);

                          if (!Directory.Exists(subDest))
                          {
                            Directory.CreateDirectory(subDest);
                          }
                        }
                        else if (lead == "ecc")
                        {
                          subDest = destinationFolder + "16_Ministry of Education and Child Care";
                          subDest = vp.valPath(subDest);

                          if (!Directory.Exists(subDest))
                          {
                            Directory.CreateDirectory(subDest);
                          }
                        }

                        else if (lead == "empr")
                        {
                          subDest = destinationFolder + "17_Ministry of Energy, Mines and Petroleum Resources";
                          subDest = vp.valPath(subDest);

                          if (!Directory.Exists(subDest))
                          {
                            Directory.CreateDirectory(subDest);
                          }
                        }
                        else if (lead == "env")
                        {
                          subDest = destinationFolder + "18_Ministry of Environment";
                          subDest = vp.valPath(subDest);

                          if (!Directory.Exists(subDest))
                          {
                            Directory.CreateDirectory(subDest);
                          }
                        }
            //else if (lead == "emcr")
            //            {
            //              subDest = destinationFolder + "16_Ministry of Emergency Management and Climate Readiness";
            //              subDest = vp.valPath(subDest);

            //              if (!Directory.Exists(subDest))
            //              {
            //                Directory.CreateDirectory(subDest);
            //              }
            //            }
            //            else if (lead == "ecs")
            //            {
            //              subDest = destinationFolder + "17_Ministry of Energy and Climate Solutions";
            //              subDest = vp.valPath(subDest);

            //              if (!Directory.Exists(subDest))
            //              {
            //                Directory.CreateDirectory(subDest);
            //              }
            //            }
                        //else if (lead == "ep")
                        //{
                        //  subDest = destinationFolder + "18_Ministry of Environment and Parks";
                        //  subDest = vp.valPath(subDest);

                        //  if (!Directory.Exists(subDest))
                        //  {
                        //    Directory.CreateDirectory(subDest);
                        //  }
                        //}
                        else if (lead == "fin")
                        {
                            //subDest = destinationFolder + "19_Ministry of Finance and Deputy Premier";
                            subDest = destinationFolder + "19_Ministry of Finance";
                            subDest = vp.valPath(subDest);

                            if (!Directory.Exists(subDest))
                            {
                                Directory.CreateDirectory(subDest);
                            }
                        }
                        //else if (lead == "flnr")
                        //{
                        //    subDest = destinationFolder + "20_Ministry of Forests, Lands, Natural Resource Operations and Rural Development";
                        //    subDest = vp.valPath(subDest);

                        //    if (!Directory.Exists(subDest))
                        //    {
                        //        Directory.CreateDirectory(subDest);
                        //    }
                        //}
                        else if (lead == "for")
                        {
                            subDest = destinationFolder + "20_Ministry of Forests";
                            subDest = vp.valPath(subDest);

                            if (!Directory.Exists(subDest))
                            {
                                Directory.CreateDirectory(subDest);
                            }
                        }
                        else if (lead == "hlth")
                        {
                            subDest = destinationFolder + "21_Ministry of Health";
                            subDest = vp.valPath(subDest);

                            if (!Directory.Exists(subDest))
                            {
                                Directory.CreateDirectory(subDest);
                            }
                        }
                        //else if (lead == "hma")
                        //{
                        //    subDest = destinationFolder + "22_Ministry of Housing and Municipal Affairs";
                        //    subDest = vp.valPath(subDest);

                        //    if (!Directory.Exists(subDest))
                        //    {
                        //        Directory.CreateDirectory(subDest);
                        //    }
                        //}
                        else if (lead == "irr")
                        {
                            subDest = destinationFolder + "22_Ministry of Indigenous Relations and Reconciliation";
                            subDest = vp.valPath(subDest);

                            if (!Directory.Exists(subDest))
                            {
                                Directory.CreateDirectory(subDest);
                            }

                            String cpDir = subDest + "01_Declaration Act Secretariat";
                            if (!Directory.Exists(cpDir))
                            {
                              Directory.CreateDirectory(cpDir);
                            }
                        }
                        else if (lead == "locl")
                        {
                          subDest = destinationFolder + "23_Ministry of Local Government, Housing, Sport and Culture";
                          subDest = vp.valPath(subDest);

                          if (!Directory.Exists(subDest))
                          {
                            Directory.CreateDirectory(subDest);
                          }

                        }
                        else if (lead == "psel")
                        {
                          subDest = destinationFolder + "24_Ministry of Post-Secondary Education and Labour";
                          subDest = vp.valPath(subDest);

                          if (!Directory.Exists(subDest))
                          {
                            Directory.CreateDirectory(subDest);
                          }
                        }
            //else if (lead == "inf")
            //{
            //    subDest = destinationFolder + "24_Ministry of Infrastructure";
            //    subDest = vp.valPath(subDest);

            //    if (!Directory.Exists(subDest))
            //    {
            //        Directory.CreateDirectory(subDest);
            //    }

            //}
            //else if (lead == "jtt")
            //{
            //    subDest = destinationFolder + "23_Ministry of Jobs, Trade and Technology";
            //    subDest = vp.valPath(subDest);

            //    if (!Directory.Exists(subDest))
            //    {
            //        Directory.CreateDirectory(subDest);
            //    }

            //}
            //else if (lead == "jedi")
            //            {
            //                subDest = destinationFolder + "25_Ministry of Jobs, Economic Development and Innovation";
            //                subDest = vp.valPath(subDest);

            //                if (!Directory.Exists(subDest))
            //                {
            //                    Directory.CreateDirectory(subDest);
            //                }

            //            }
            //else if (lead == "lbr")
            //{
            //    subDest = destinationFolder + "26_Ministry of Labour";
            //    subDest = vp.valPath(subDest);

            //    if (!Directory.Exists(subDest))
            //    {
            //        Directory.CreateDirectory(subDest);
            //    }
            //}
            //else if (lead == "mh")
            //{
            //    subDest = destinationFolder + "25_Ministry of Mental Health and Addictions";
            //    subDest = vp.valPath(subDest);

            //    if (!Directory.Exists(subDest))
            //    {
            //        Directory.CreateDirectory(subDest);
            //    }
            //}
            //else if (lead == "mcm")
            //            {
            //                subDest = destinationFolder + "27_Ministry of Mining and Critical Minerals";
            //                subDest = vp.valPath(subDest);

            //                if (!Directory.Exists(subDest))
            //                {
            //                    Directory.CreateDirectory(subDest);
            //                }
            //            }
                        //else if (lead == "mah")
                        //{
                        //    subDest = destinationFolder + "26_Ministry of Municipal Affairs and Housing";
                        //    subDest = vp.valPath(subDest);

                        //    if (!Directory.Exists(subDest))
                        //    {
                        //        Directory.CreateDirectory(subDest);
                        //    }
                        //}
                        //else if (lead == "psfs")
                        //{
                        //    subDest = destinationFolder + "28_Ministry of Post-Secondary Education and Future Skills";
                        //    subDest = vp.valPath(subDest);

                        //    if (!Directory.Exists(subDest))
                        //    {
                        //        Directory.CreateDirectory(subDest);
                        //    }
                        //}
                        else if (lead == "pssg")
                        {
                            subDest = destinationFolder + "25_Ministry of Public Safety and Solicitor General";
                            subDest = vp.valPath(subDest);

                            if (!Directory.Exists(subDest))
                            {
                                Directory.CreateDirectory(subDest);
                            }
                        }
                        else if (lead == "sdev")
                        {
                          subDest = destinationFolder + "26_Ministry of Social Development";
                          subDest = vp.valPath(subDest);

                          if (!Directory.Exists(subDest))
                          {
                            Directory.CreateDirectory(subDest);
                          }
                        }
                        else if (lead == "moti")
                        {
                          subDest = destinationFolder + "27_Ministry of Transportation and Infrastructure";
                          subDest = vp.valPath(subDest);

                          if (!Directory.Exists(subDest))
                          {
                            Directory.CreateDirectory(subDest);
                          }
                        }
            //else if (lead == "sdpr")
            //{
            //    subDest = destinationFolder + "30_Ministry of Social Development and Poverty Reduction";
            //    subDest = vp.valPath(subDest);

            //    if (!Directory.Exists(subDest))
            //    {
            //        Directory.CreateDirectory(subDest);
            //    }
            //}
            //else if (lead == "tac")
            //{
            //    subDest = destinationFolder + "29_Ministry of Tourism, Arts and Culture";
            //    subDest = vp.valPath(subDest);

            //    if (!Directory.Exists(subDest))
            //    {
            //        Directory.CreateDirectory(subDest);
            //    }
            //}
            //else if (lead == "tacs")
            //            {
            //                subDest = destinationFolder + "31_Ministry of Tourism, Arts, Culture and Sport";
            //                subDest = vp.valPath(subDest);

            //                if (!Directory.Exists(subDest))
            //                {
            //                    Directory.CreateDirectory(subDest);
            //                }
            //            }
            //else if (lead == "tran")
            //{
            //    subDest = destinationFolder + "30_Ministry of Transportation and Infrastructure";
            //    subDest = vp.valPath(subDest);

            //    if (!Directory.Exists(subDest))
            //    {
            //        Directory.CreateDirectory(subDest);
            //    }
            //}
            //else if (lead == "tt")
            //{
            //    subDest = destinationFolder + "32_Ministry of Transportation and Transit";
            //    subDest = vp.valPath(subDest);

            //    if (!Directory.Exists(subDest))
            //    {
            //        Directory.CreateDirectory(subDest);
            //    }
            //}         
            //else if (lead == "wlrs")
            //{
            //    subDest = destinationFolder + "33_Ministry of Water, Land and Resource Stewardship";
            //    subDest = vp.valPath(subDest);

            //    if (!Directory.Exists(subDest))
            //    {
            //        Directory.CreateDirectory(subDest);
            //    }
            //}
                      else if (lead == "wlro")
                      {
                        subDest = destinationFolder + "28_Ministry of Water, Land and Natural Resource Operations";
                        subDest = vp.valPath(subDest);

                        if (!Directory.Exists(subDest))
                        {
                          Directory.CreateDirectory(subDest);
                        }
                      }

                        else if (lead == "elec")
                       {
                           subDest = destinationFolder + "29_Elections BC";
                           subDest = vp.valPath(subDest);

                           if (!Directory.Exists(subDest))
                           {
                               Directory.CreateDirectory(subDest);
                           }
                       }
                       else if (lead == "leg")
                       {
                           subDest = destinationFolder + "30_Legislative Assembly";
                           subDest = vp.valPath(subDest);

                           if (!Directory.Exists(subDest))
                           {
                               Directory.CreateDirectory(subDest);
                           }
                       }
                       else if (lead == "misc")
                       {
                           subDest = destinationFolder + "31_Miscellaneous";
                           subDest = vp.valPath(subDest);

                           if (!Directory.Exists(subDest))
                           {
                               Directory.CreateDirectory(subDest);
                           }
                       }
                       
                        
                        try
                        {
                            if (overwrite)
                            {
                                File.Copy(element, subDest + preceedingString + theTitle + fileExt, true);
                            }
                            else
                            {
                                string pPath = subDest + preceedingString + theTitle.Trim() + fileExt;
                                File.Copy(element, subDest + preceedingString + theTitle.Trim() + fileExt);
                            }
                        }
                        catch (IOException ioex) 
                        {
                            if (MessageBox.Show("It appears that the files you are trying to write are already present.  Would you like to overwrite these files?", "Error", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {
                                overwrite = true;
                                File.Copy(element, subDest + preceedingString + theTitle + fileExt, true);
                            }
                            else
                            {
                                noOverwrite = true;
                            }
                        }
                    }
                }
            }
        }

        private void getFiles(string myFolder)
        {
            string[] myFiles = Directory.GetFileSystemEntries(myFolder);

            foreach (string element in myFiles)
            {
                if (Directory.Exists(element))
                {
                    getFiles(element);
                }
                else
                {
                    files.Add(element);
                }
            }
        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}