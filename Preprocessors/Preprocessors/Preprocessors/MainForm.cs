using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using MessageBox = System.Windows.Forms.MessageBox;

namespace Preprocessors
{
    public partial class Form1 : Form
    {
        System.Timers.Timer timer;
        int h, m, s, ms;
        public Form1()
        {
            InitializeComponent();
        }
        //------------FOR ENTER BUTTON\

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // If the user pressed the Enter key, trigger the Test button's Click event
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true; // Stop the Enter key from being processed further
                Testbtn1.PerformClick(); // Trigger the Test button's Click event
            }
        }
        //------------FOR ENTER BUTTON


        private void Form1_Load(object sender, EventArgs e)
        {
            timer = new System.Timers.Timer();
            timer.Interval = 1;
            timer.Elapsed += OnTimeEvent;
            UpDownbtn1.MouseWheel += new MouseEventHandler(numericupdown_mousewheel);

            //------------FOR ENTER BUTTON
            this.KeyPreview = true; // Allows the form to capture key events
            this.AcceptButton = null; // Remove any default button
            this.KeyPress += new KeyPressEventHandler(Form1_KeyPress);  // Add event handler
            //------------FOR ENTER BUTTON

        }
        private void numericupdown_mousewheel(object sender, EventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }


        // Restricting Form Close



        // Restricting Form Close

        private void OnTimeEvent(object sender, ElapsedEventArgs e)
        {
            Invoke(new Action(() =>
            {
                ms += 1;
                if (ms == 100)
                {
                    ms = 0;
                    s += 1;
                }

                if (s == 60)
                {
                    s= 0;
                    m += 1;
                }

                if (m == 60)
                {
                    m = 0;
                    h += 1;
                }
                lblstopwatch.Text = String.Format("{0}:{1}:{2}:{3}", h.ToString().ToString().PadLeft(2,'0'),m.ToString().ToString().PadLeft(2,'0') ,s.ToString().PadLeft(2, '0'),ms.ToString().ToString().PadLeft(2,'0'));

            }));
        }

        //declaring variables

        Mat Orgimg =new Mat();
        Mat TempImg = new Mat();
        Mat TempImgCopy = new Mat();
        Mat OtherTempImg = new Mat();
        FileInfo[] Files;
        int click = 1;
        
        


        //declaring variables

        //browse button
        private void Browsebtn_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();                                         //opening file dialogbox
            Orgimg = new Mat(openFileDialog1.FileName); //ImreadModes.Grayscale);   //converting original into grayscale image and loading it to matrix format
            Org_picbox.Image = Orgimg.ToBitmap();                               //loading matrix form img on picture box after converting it to bitmat format
            lblpath.Text = openFileDialog1.FileName;                           //it is to display file path
            MessageBox.Show("IMAGE NOT FOUND!");
            
        }
        //browse button
       

        private void Folderbtn_Click(object sender, EventArgs e)
        {
            DialogResult temp = folderBrowserDialog1.ShowDialog();  //opening folder dialogbox
            if (temp == DialogResult.OK)
            {
                //string path_textbox = folderBrowserDialog1.SelectedPath;  //storing filepath in string format
                //DirectoryInfo imgfolder = new DirectoryInfo(folderBrowserDialog1.SelectedPath); //it is taking folder path
                //Files = imgfolder.GetFiles(); //it is taking file from that foldr path
                //string path = Files[click++].FullName;
                //Orgimg = Cv2.ImRead(path);
                //Orgimg = new Mat(openFileDialog1.FileName, ImreadModes.Grayscale);
                //lblpath.Text = path;
                lblpath.Text=folderBrowserDialog1.SelectedPath;
                DirectoryInfo imgfolder = new DirectoryInfo(folderBrowserDialog1.SelectedPath);
                Files = imgfolder.GetFiles();
            }
        }

        private void Previousbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (click == 0)
                {
                    MessageBox.Show("NO MORE FILES");
                }
                else
                {

                    //string path = Files[--click].FullName;
                    //Text = Path.GetFileName(path);
                    //Orgimg = Cv2.ImRead(path);
                    //Org_picbox.Image = Orgimg.ToBitmap();
                    string path = Files[--click].FullName;
                    Orgimg =Cv2.ImRead(path, ImreadModes.Grayscale);
                    Org_picbox.Image=Orgimg.ToBitmap();
                    lblpath.Text = path;
                    
                }
            }
            catch (Exception)
            {

            }
        }

        private void Nextbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (click == Files.Length)
                {
                   MessageBox.Show("NO MORE IMAGES");
                }
                else
                {

                    //string path = Files[click++].FullName;
                    //Text = Path.GetFileName(path);
                    //Orgimg =Cv2.ImRead(path);
                    //Org_picbox.Image =Orgimg.ToBitmap();
                    string path = Files[click++].FullName;
                    Orgimg = Cv2.ImRead(path, ImreadModes.Grayscale);
                    Org_picbox.Image = Orgimg.ToBitmap();
                    lblpath.Text = path;

                }
            }
            catch (Exception)
            {

            }
        }

        private void Rslt_picbox_Click(object sender, EventArgs e)
        {

        }
        private void Testbtn1_Click(object sender, EventArgs e)
        {
            if(PreprocessorCbox1.Text == "")
            {
               return;

            }
            if (PreprocessorCbox1.Text== "Detail Enhance")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn1.Value, 255, ThresholdTypes.Binary);
                Cv2.DetailEnhance(TempImg, TempImg, sigmaS:10, sigmaR:0.15f);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            
            if (PreprocessorCbox1.Text=="Edge Preserving Filter")
            {
                Orgimg.CopyTo(TempImg); 
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn1.Value, 255, ThresholdTypes.Binary);
                Cv2.EdgePreservingFilter(TempImg, TempImg,EdgePreservingMethods.RecursFilter);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox1.Text == "Threshold")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn1.Value, 255, ThresholdTypes.Binary);
                Rslt_picbox.Image = TempImg.ToBitmap();
                TempImg.CopyTo(TempImgCopy);

            }
            if (PreprocessorCbox1.Text == "Dilate")
            {
                //Orgimg.CopyTo(TempImg); // copy img for openfiledialog
                OpenCvSharp.Size ksize = new OpenCvSharp.Size(3, 3); //object declaration and size of width and height
                Mat element = Cv2.GetStructuringElement(MorphShapes.Rect, ksize);// element shap 
                Cv2.Dilate(TempImg, TempImg, element, iterations: 2);//applied dialte
                Rslt_picbox.Image = TempImg.ToBitmap();//showing bitmap format
            }
            if (PreprocessorCbox1.Text == "Equalize")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.EqualizeHist(TempImg, TempImg);
                Rslt_picbox.Image = TempImg.ToBitmap();

            }
            if (PreprocessorCbox1.Text == "Normalize")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Normalize(TempImg, TempImg, (int)UpDownbtn2.Value, (int)UpDownbtn2.Value, NormTypes.INF);
                Rslt_picbox.Image = TempImg.ToBitmap();

            }
            if (PreprocessorCbox1.Text == "Adaptive Threshold")
            {
                Orgimg.CopyTo(TempImg);
                if (Orgimg.Channels() == 3)
                    Cv2.CvtColor(TempImg, TempImg, ColorConversionCodes.BGR2GRAY);
                Cv2.AdaptiveThreshold(TempImg, TempImg, 255, AdaptiveThresholdTypes.GaussianC, ThresholdTypes.Binary, 5, 0);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox1.Text == "Blur")
            {
               return;
            }
            if (PreprocessorCbox1.Text == "Open")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 0, ThresholdTypes.Binary);
                Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.Open, null);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox1.Text == "Close")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
                Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.Close, null);
                
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox1.Text == "Erode")
            {
                // Orgimg.CopyTo(TempImg);
                OpenCvSharp.Size ksize = new OpenCvSharp.Size(3, 3); //object declaration and size of width and height
                Mat element = Cv2.GetStructuringElement(MorphShapes.Rect, ksize);// element shap 
                Cv2.Erode(TempImg, TempImg, element);//applied erode
                Rslt_picbox.Image = TempImg.ToBitmap();//showing bitmap format
            }
          
            if (PreprocessorCbox1.Text == "Invert")
            {
                Orgimg.CopyTo(TempImg);
                // Cv2.CvtColor(temp, temp, ColorConversionCodes.BGR2GRAY);
                //Cv2.Threshold(temp, temp, 70, 255, ThresholdTypes.BinaryInv);
                TempImg = ~TempImg;
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            
            if (PreprocessorCbox1.Text == "BlackHat")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
                Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.BlackHat, null);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox1.Text == "TopHat")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
                Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.TopHat, null);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox1.Text == "Detail Enhance")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.DetailEnhance(TempImg, TempImg, sigmaS: 10, sigmaR: 1);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
           


            if (PreprocessorCbox1.Text == "Dilate")
            {
                Orgimg.CopyTo(TempImg); // copy img for openfiledialog
                OpenCvSharp.Size ksize = new OpenCvSharp.Size(3, 3); //object declaration and size of width and height
                Mat element = Cv2.GetStructuringElement(MorphShapes.Rect, ksize);// element shap 
                Cv2.Dilate(TempImg, TempImg, element, iterations: 2);//applied dialte
                Rslt_picbox.Image = TempImg.ToBitmap();//showing bitmap format
            }
            if (PreprocessorCbox1.Text == "Equalize")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.EqualizeHist(TempImg, TempImg);
                Rslt_picbox.Image = TempImg.ToBitmap();

            }
            if (PreprocessorCbox1.Text == "Normalize")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Normalize(TempImg, TempImg, (int)UpDownbtn1.Value, (int)UpDownbtn1.Value, NormTypes.INF);
                Rslt_picbox.Image = TempImg.ToBitmap();

            }
            if (PreprocessorCbox1.Text == "Adaptive Threshold")
            {
                Orgimg.CopyTo(TempImg);
                if (Orgimg.Channels() == 3)
                    Cv2.CvtColor(TempImg, TempImg, ColorConversionCodes.BGR2GRAY);
                Cv2.AdaptiveThreshold(TempImg, TempImg, 255, AdaptiveThresholdTypes.GaussianC, ThresholdTypes.Binary, 5, 0);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if(PreprocessorCbox1.Text=="Filter 2D")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Filter2D(TempImg, TempImg, -1, 3);
                Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.Open, null);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
          
            if (PreprocessorCbox1.Text == "Open")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn1.Value, 0, ThresholdTypes.Binary);
                Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.Open, null);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox1.Text == "Close")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn1.Value, 255, ThresholdTypes.Binary);
                Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.Close, null);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox1.Text == "Erode")
            {
                // Orgimg.CopyTo(TempImg);
                OpenCvSharp.Size ksize = new OpenCvSharp.Size(3, 3); //object declaration and size of width and height
                Mat element = Cv2.GetStructuringElement(MorphShapes.Rect, ksize);// element shap 
                Cv2.Erode(TempImg, TempImg, element);//applied erode
                Rslt_picbox.Image = TempImg.ToBitmap();//showing bitmap format
            }
           
            if (PreprocessorCbox1.Text == "Invert")
            {
                Orgimg.CopyTo(TempImg);
                TempImg = ~TempImg;
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
          
            if (PreprocessorCbox1.Text == "BlackHat")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn1.Value, 255, ThresholdTypes.Binary);
                Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.BlackHat, null);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox1.Text == "TopHat")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn1.Value, 255, ThresholdTypes.Binary);
                Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.TopHat, null);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (CboxAlgortithms.Text == "COUNT")
            {
                int TotalPixels = 0;
                int BlackPixels = 0;
                int WhitePixels = 0;
                Orgimg.CopyTo(TempImg);
                if (Orgimg.Channels() > 1)
                {
                    Cv2.CvtColor(Orgimg, TempImg, ColorConversionCodes.BGR2GRAY);
                }
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn1.Value, 255, ThresholdTypes.Binary);
                //Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
                WhitePixels = Cv2.CountNonZero(TempImg);
                Txtwhitepxls.Text = WhitePixels.ToString();

                TotalPixels = TempImg.Width * TempImg.Height;
                TxttotalPxls.Text = TotalPixels.ToString();

                BlackPixels = TotalPixels - WhitePixels;
                Txtblackpxls.Text = BlackPixels.ToString();

                if (BlackPixels < 950000)
                {
                    TxtboxPass_fail.Text = "PASS";
                    TxtboxPass_fail.BackColor = Color.Green;
                    TxtboxPass_fail.Visible = true;
                }
                else
                {
                    TxtboxPass_fail.Text = "FAIL";
                    TxtboxPass_fail.BackColor = Color.Red;
                    TxtboxPass_fail.Visible = true;
                }
            }
            if(CboxAlgortithms.Text=="Convex Hull")
            {

            }

        }

        private void Testbtn_Click(object sender, EventArgs e)
        {

            //Orgimg.CopyTo(TempImg);
            if (PreprocessorCbox2.Text == "") 
            {
                  return;
            }   
            if (PreprocessorCbox2.Text == "Threshold") // condition
            {
                    //image copy for temprary variable
                    Orgimg.CopyTo(TempImg);
                    //Cv2.CvtColor(TempImg, TempImg, ColorConversionCodes.BayerGR2GRAY); // Converting grayscale image into grayscale.
                    // applying thershold
                    Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
                    //disply to picturebox
                    Rslt_picbox.Image = TempImg.ToBitmap();

            }
            if (PreprocessorCbox2.Text == "Dilate")
            {
                    Orgimg.CopyTo(TempImg); // copy img for openfiledialog
                    OpenCvSharp.Size ksize = new OpenCvSharp.Size(3, 3); //object declaration and size of width and height
                    Mat element = Cv2.GetStructuringElement(MorphShapes.Rect, ksize);// element shap 
                    Cv2.Dilate(TempImg, TempImg,element);
                    //Cv2.Dilate(TempImg, TempImg, element);//applied dialte
                    Rslt_picbox.Image = TempImg.ToBitmap();//showing bitmap format
            }
            if (PreprocessorCbox2.Text == "Equalize")
            {
                    Orgimg.CopyTo(TempImg);
                    Cv2.EqualizeHist(TempImg, TempImg);
                    Rslt_picbox.Image = TempImg.ToBitmap();

            }
            if (PreprocessorCbox2.Text == "Normalize")
            {
                    Orgimg.CopyTo(TempImg);
                    Cv2.Normalize(TempImg, TempImg, (int)UpDownbtn2.Value, (int)UpDownbtn2.Value, NormTypes.INF);
                    Rslt_picbox.Image = TempImg.ToBitmap();

            }
            if (PreprocessorCbox2.Text == "Adaptive Threshold")
            {
                    Orgimg.CopyTo(TempImg);
                    if (Orgimg.Channels() == 3)
                        Cv2.CvtColor(TempImg, TempImg, ColorConversionCodes.BGR2GRAY);
                    Cv2.AdaptiveThreshold(TempImg, TempImg, 255, AdaptiveThresholdTypes.GaussianC, ThresholdTypes.Binary, 5, 0);
                    Rslt_picbox.Image = TempImg.ToBitmap();

                if (PreprocessorCbox2.Text == "Detail Enhance")
                {
                    Orgimg.CopyTo(TempImg);
                    Cv2.DetailEnhance(TempImg, TempImg, sigmaS: 100, sigmaR: 0.1f);
                    Rslt_picbox.Image = TempImg.ToBitmap();
                }
            }   
            if (PreprocessorCbox2.Text == "Filter 2D")
            {
                Orgimg.CopyTo(TempImg);
                Cv2.Filter2D(TempImg, TempImg, -1, 3);
                Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.Open, null);
                Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox2.Text == "Open")
            {
                    Orgimg.CopyTo(TempImg);
                    Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 0, ThresholdTypes.Binary);
                    Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.Open, null);
                    Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox2.Text == "Close")
            {
                    Orgimg.CopyTo(TempImg);
                    Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
                    Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.Close, null);
                    Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox2.Text == "Erode")
            {
                Mat newimg = new Mat();
                TempImgCopy.CopyTo(newimg);
               // Cv2.NamedWindow("ddd", WindowFlags.Normal);
                //Cv2.ImShow("ddd", TempImgCopy);
                OpenCvSharp.Size ksize = new OpenCvSharp.Size(3, 3); //object declaration and size of width and height
                Mat element = Cv2.GetStructuringElement(MorphShapes.Rect, ksize);// element shape 
                Cv2.Erode(newimg, newimg, element, iterations: (int)UpDownbtn2.Value);//applied erode
                Rslt_picbox.Image = newimg.ToBitmap();//showing bitmap format
            }
            
            if (PreprocessorCbox2.Text == "Invert")
            {
                    Orgimg.CopyTo(TempImg);
                    TempImg = ~TempImg;
                    Rslt_picbox.Image = TempImg.ToBitmap();
            }
            
            if (PreprocessorCbox2.Text == "BlackHat")
            {
                    Orgimg.CopyTo(TempImg);
                    Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
                    Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.BlackHat, null);
                    Rslt_picbox.Image = TempImg.ToBitmap();
            }
            if (PreprocessorCbox2.Text == "TopHat")
            {
                    Orgimg.CopyTo(TempImg);
                    Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
                    Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.TopHat, null);
                    Rslt_picbox.Image = TempImg.ToBitmap();
            }


            if (PreprocessorCbox2.Text == "Dilate")
            {
                Mat newimg = new Mat();
                TempImgCopy.CopyTo(newimg);
                OpenCvSharp.Size ksize = new OpenCvSharp.Size(3, 3); //object declaration and size of width and height
                Mat element = Cv2.GetStructuringElement(MorphShapes.Rect, ksize);// element shap 
                Cv2.Dilate(newimg, newimg, element, iterations: (int)UpDownbtn2.Value);//applied dialte
                Rslt_picbox.Image = TempImg.ToBitmap();//showing bitmap format
            }    
            if(PreprocessorCbox2.Text == "Equalize")
            {
                    Orgimg.CopyTo(TempImg);
                    Cv2.EqualizeHist(TempImg, TempImg);
                    Rslt_picbox.Image = TempImg.ToBitmap();

            }
            if (PreprocessorCbox2.Text == "Normalize")
            {
                    Orgimg.CopyTo(TempImg);
                    Cv2.Normalize(TempImg, TempImg, (int)UpDownbtn2.Value, (int)UpDownbtn2.Value, NormTypes.INF);
                    Rslt_picbox.Image = TempImg.ToBitmap();

            }    
            if (PreprocessorCbox2.Text== "Adaptive Threshold")
            {
                    Orgimg.CopyTo(TempImg);
                    if (Orgimg.Channels() == 3)
                        Cv2.CvtColor(TempImg, TempImg, ColorConversionCodes.BGR2GRAY);
                    Cv2.AdaptiveThreshold(TempImg, TempImg, 255, AdaptiveThresholdTypes.GaussianC, ThresholdTypes.Binary, 5, 0);
                    Rslt_picbox.Image = TempImg.ToBitmap();
            }    

            if (PreprocessorCbox2.Text == "Open")
            {
                    Orgimg.CopyTo(TempImg);
                    Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 0, ThresholdTypes.Binary);
                    Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.Open, null);
                    Rslt_picbox.Image = TempImg.ToBitmap();
            }        
            if(PreprocessorCbox2.Text == "Close")
            {
                    Orgimg.CopyTo(TempImg);
                    Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
                    Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.Close, null);
                    Rslt_picbox.Image = TempImg.ToBitmap();
            }    
            if(PreprocessorCbox2.Text == "Invert")
            {
                    Orgimg.CopyTo(TempImg);
                    TempImg = ~TempImg;
                    Rslt_picbox.Image = TempImg.ToBitmap();
            }         
            if (PreprocessorCbox2.Text == "BlackHat")
            {
                    Orgimg.CopyTo(TempImg);
                    Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
                    Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.BlackHat, null);
                    Rslt_picbox.Image = TempImg.ToBitmap();
            }        
             if (PreprocessorCbox2.Text == "TopHat")
             {
                    Orgimg.CopyTo(TempImg);
                    Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
                    Cv2.MorphologyEx(TempImg, TempImg, MorphTypes.TopHat, null);
                    Rslt_picbox.Image = TempImg.ToBitmap();
             }
            if (CboxAlgortithms.Text == "COUNT")
            {
                int TotalPixels = 0;
                int BlackPixels = 0;
                int WhitePixels = 0;
                Orgimg.CopyTo(TempImg);
                if (Orgimg.Channels() > 1)
                {
                    Cv2.CvtColor(Orgimg, TempImg, ColorConversionCodes.BGR2GRAY);
                }
                Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn1.Value, 255, ThresholdTypes.Binary);

                //Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn1.Value, 255, ThresholdTypes.Binary);
                //Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
                WhitePixels = Cv2.CountNonZero(TempImg);
                Txtwhitepxls.Text = WhitePixels.ToString();

                TotalPixels = TempImg.Width * TempImg.Height;
                TxttotalPxls.Text = TotalPixels.ToString();

                BlackPixels = TotalPixels - WhitePixels;
                Txtblackpxls.Text = BlackPixels.ToString();

                if (BlackPixels < 950000)
                {
                    TxtboxPass_fail.Text = "PASS";
                    TxtboxPass_fail.BackColor = Color.Green;
                    TxtboxPass_fail.Visible = true;
                }
                else
                {
                    TxtboxPass_fail.Text = "FAIL";
                    TxtboxPass_fail.BackColor = Color.Red;
                    TxtboxPass_fail.Visible = true;
                }
            }
            if(CboxAlgortithms.Text== "CONVEX HULL")
            {
                
            }

        }
        

       
        
        
        private void lblpre_process_Click(object sender, EventArgs e)
        {

        }

        private void backbtn_Click_1(object sender, EventArgs e)
        {

        }

        private void Nextbtn1_Click(object sender, EventArgs e)
        {

        }

        private void lblpreprocessors_Click(object sender, EventArgs e)
        {

        }

        private void PreprocessorCbox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void UpDownbtn_ValueChanged(object sender, EventArgs e)
        {
            Testbtn_Click(sender, e);
        }

       
        private void UpDownbtn1_ValueChanged(object sender, EventArgs e)
        {

            Testbtn1_Click(sender, e);
            int TotalPixels = 0;
            int BlackPixels = 0;
            int WhitePixels = 0;
            Orgimg.CopyTo(TempImg);
            if (Orgimg.Channels() > 1)
            {
                Cv2.CvtColor(Orgimg, TempImg, ColorConversionCodes.BGR2GRAY);
            }
            Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn1.Value, 255, ThresholdTypes.Binary);
            //Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
            //WhitePixels = Cv2.CountNonZero(TempImg);
            //Txtwhitepxls.Text = WhitePixels.ToString();

            TotalPixels = TempImg.Width * TempImg.Height;
            TxttotalPxls.Text = TotalPixels.ToString();

            BlackPixels = TotalPixels - WhitePixels;
            Txtblackpxls.Text = BlackPixels.ToString();

            if (BlackPixels < 950000)
            {
                TxtboxPass_fail.Text = "PASS";
                TxtboxPass_fail.BackColor = Color.Green;
                TxtboxPass_fail.Visible = true;
            }
            else
            {
                TxtboxPass_fail.Text = "FAIL";
                TxtboxPass_fail.BackColor = Color.Red;
                TxtboxPass_fail.Visible = true;
            }
        }

        private void PreprocessorCbox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Starttrm_btn_Click(object sender, EventArgs e)
        {
            timer.Start();
        }

        private void Stoptmr_btn_Click(object sender, EventArgs e)
        {
            timer.Stop();
        }

        private void Resettmr_btn_Click(object sender, EventArgs e)
        {
            timer.Stop();
            h = 0;
            m = 0;
            s = 0;
            ms = 0;
            lblstopwatch.Text = "00:00:00:00";

        }

        private void Login_FormAccessbtn_Click(object sender, EventArgs e)
        {
            LogInForm form1 = new LogInForm();
            form1.ShowDialog();

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                lblpreprocessors1.Visible= true;
            }
            else
            {
                lblpreprocessors1.Visible= false;
            }
        }

        private void UpDownbtn2_Scroll(object sender, ScrollEventArgs e)
        {
            
        }

        private void lblstopwatch_Click(object sender, EventArgs e)
        {

        }

        private void Add_DataGrid_btn_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    List<string> numberlist = new List<string> { };
            //    List<string> textlist = new List<string> { };

            //    numberlist.Add(Convert.ToString(PartNoTxtBox.Text));
            //    textlist.Add(Convert.ToString(PartNameTxtBox.Text));

            //    int n = DataGrid.Rows.Add();
                
            //    DataGrid.Rows[n].Cells[0].Value = (PartNameTxtBox.Text);
            //    DataGrid.Rows[n].Cells[1].Value = (PartNoTxtBox.Text);
            //}
            //catch(Exception )
            //{

            //}
            DataGrid.Rows.Add(PartNameTxtBox.Text, PartNoTxtBox.Text);
        }

        private void DataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        
        private void lblFilepath_Click(object sender, EventArgs e)
        {

        }

        private void lblpath_Click(object sender, EventArgs e)
        {

        }

        private void Org_picbox_Click(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }

        private void lblpreprocessors1_Enter(object sender, EventArgs e)
        {

        }

        private void Testbtn1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void Form1_KeyPress_1(object sender, KeyPressEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        
        private void Countbtn_Click(object sender, EventArgs e)
        {
            int TotalPixels = 0;
            int BlackPixels = 0;
            int WhitePixels = 0;
            Orgimg.CopyTo(TempImg);
            if (Orgimg.Channels() > 1)
            {
                Cv2.CvtColor(Orgimg, TempImg, ColorConversionCodes.BGR2GRAY);
            }
            Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn1.Value, 255, ThresholdTypes.Binary);
            //Cv2.Threshold(TempImg, TempImg, (int)UpDownbtn2.Value, 255, ThresholdTypes.Binary);
            WhitePixels = Cv2.CountNonZero(TempImg);
            Txtwhitepxls.Text = WhitePixels.ToString();

            TotalPixels = TempImg.Width * TempImg.Height;
            TxttotalPxls.Text = TotalPixels.ToString();

            BlackPixels = TotalPixels - WhitePixels;
            Txtblackpxls.Text = BlackPixels.ToString();

            if (BlackPixels < 950000)
            {
                TxtboxPass_fail.Text = "PASS";
                TxtboxPass_fail.BackColor = Color.Green;
                TxtboxPass_fail.Visible = true;
            }
            else
            {
                TxtboxPass_fail.Text = "FAIL";
                TxtboxPass_fail.BackColor = Color.Red;
                TxtboxPass_fail.Visible = true;
            }
        }

        private void BtnDriveDetails_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Here Is you Drive Details");
            foreach( DriveInfo drInfo in DriveInfo.GetDrives())
            {
                MessageBox.Show("Drive name:" + drInfo.Name + "\n" + "Drive Label:" + drInfo.VolumeLabel+ "\n" + "Drive Type :" + drInfo.DriveType + "\n" + "Total Space:" + drInfo.TotalSize + "\n" + "Total Free Space:" + drInfo.TotalFreeSpace );
            }
        }

    }
}
