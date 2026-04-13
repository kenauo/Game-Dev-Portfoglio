using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace MapMaker
{
    public partial class Form1 : Form
    {
        string variable = "floor";

        MapTile[][] tiles = new MapTile[50][];
        string[][] codeArray = new string[50][];
        int[][] imageArray = new int[50][];  


        MapTile[] buttons = new MapTile[15];
        Image[] buttonImage = 
        {
            Properties.Resources.Open,
            Properties.Resources.Upwall,
            Properties.Resources.Downwall,
            Properties.Resources.leftwall,
            Properties.Resources.Rightwall,
            Properties.Resources.Leftright,
            Properties.Resources.Updown,
            Properties.Resources.Topright,
            Properties.Resources.Topleft,
            Properties.Resources.Bottomright,
            Properties.Resources.Bottomleft,
            Properties.Resources.Upbox,
            Properties.Resources.Downbox,
            Properties.Resources.leftbox,
            Properties.Resources.Rightbox
        };

        String[] buttonCode =
        {
            " = new FloorTile(floorTileSheet, floorTile.open);\n",
            " = new FloorTile(floorTileSheet, floorTile.upWall);\n",
            " = new FloorTile(floorTileSheet, floorTile.downWall);\n",
            " = new FloorTile(floorTileSheet, floorTile.leftWall);\n",
            " = new FloorTile(floorTileSheet, floorTile.rightWall);\n",
            " = new FloorTile(floorTileSheet, floorTile.leftRightPassage);\n",
            " = new FloorTile(floorTileSheet, floorTile.upDownPassage);\n",
            " = new FloorTile(floorTileSheet, floorTile.topRightCorner);\n",
            " = new FloorTile(floorTileSheet, floorTile.topLeftCorner);\n",
            " = new FloorTile(floorTileSheet, floorTile.bottomRightCorner);\n",
            " = new FloorTile(floorTileSheet, floorTile.bottomleftCorner);\n",
            " = new FloorTile(floorTileSheet, floorTile.upBox);\n",
            " = new FloorTile(floorTileSheet, floorTile.downBox);\n",
            " = new FloorTile(floorTileSheet, floorTile.leftBox);\n",
            " = new FloorTile(floorTileSheet, floorTile.rightBox);\n"
        };

        MapTile Selected;

        public Form1()
        {
            InitializeComponent();

            for (int i = 0; i < 50; i++)
            {
                codeArray[i] = new string[50];
                imageArray[i] = new int[50];
            }

            Selected = new MapTile(25, 20,30, 30, "");
            Selected.SizeMode = PictureBoxSizeMode.Zoom;
            groupBox2.Controls.Add(Selected);

            loadTiles();

            for (int i = 0; i < 50; i++)
            {
                tiles[i] = new MapTile[50];
                for (int a = 0; a < 50; a++)
                {
                    tiles[i][a] = new MapTile(11 * (i + 1), 11 * (a + 1), 10, 10, "[" + i.ToString() + "][" + a.ToString() + "]");
                    tiles[i][a].MouseHover += new EventHandler(findIndex);
                    tiles[i][a].Click += new EventHandler(setTile);
                    Controls.Add(tiles[i][a]);
                }
            }
        }


        private void loadTiles()
        {
            buttons[0] = new MapTile(31, 17, 10, 10, "");
            buttons[0].Image = buttonImage[0];
            buttons[0].code = buttonCode[0];
            buttons[0].imageNo = 0 + 1;
            buttons[0].Click += new EventHandler(Select);
            groupBox1.Controls.Add(buttons[0]);

            for (int i = 0; i < 2; i++)
            {
                buttons[i + 5] = new MapTile(13 * (i + 2) - 1, 30, 10, 10, "");
                buttons[i + 5].Image = buttonImage[i + 5];
                buttons[i + 5].code = buttonCode[i + 5];
                buttons[i + 5].imageNo = i + 5 + 1;
                buttons[i + 5].Click += new EventHandler(Select);
                groupBox1.Controls.Add(buttons[i + 5]);
            }

            for (int i = 0; i < 4; i++)
            {
                buttons[i + 1] = new MapTile(13 * (i + 1) - 1, 43, 10, 10, "");
                buttons[i + 1].Image = buttonImage[i + 1];
                buttons[i + 1].code = buttonCode[i + 1];
                buttons[i + 1].imageNo = i + 1 + 1;
                buttons[i + 1].Click += new EventHandler(Select);
                groupBox1.Controls.Add(buttons[i + 1]);
            }

            for (int i = 0; i < 4; i++)
            {
                buttons[i + 7] = new MapTile(13 * (i + 1) - 1, 56, 10, 10, "");
                buttons[i + 7].Image = buttonImage[i + 7];
                buttons[i + 7].code = buttonCode[i + 7];
                buttons[i + 7].imageNo = i + 7 + 1;
                buttons[i + 7].Click += new EventHandler(Select);
                groupBox1.Controls.Add(buttons[i + 7]);
            }

            for (int i = 0; i < 4; i++)
            {
                buttons[i + 11] = new MapTile(13 * (i + 1) - 1, 69, 10, 10, "");
                buttons[i + 11].Image = buttonImage[i + 11];
                buttons[i + 11].code = buttonCode[i + 11];
                buttons[i + 11].imageNo = i + 11 + 1;
                buttons[i + 11].Click += new EventHandler(Select);
                groupBox1.Controls.Add(buttons[i + 11]);
            }
        }

        public void findIndex(object sender, EventArgs e)
        {
            MapTile currentTile = (MapTile)sender;
            label1.Text = "Current Index: " + currentTile.index;
        }

        private void Select(object sender, EventArgs e)
        {
            MapTile currentTile = (MapTile)sender;
            Selected.Image = currentTile.Image;
            Selected.code = currentTile.code;
            Selected.imageNo = currentTile.imageNo;
        }

        private void setTile(object sender, EventArgs e)
        {
            MapTile currentTile = (MapTile)sender;
            currentTile.Image = Selected.Image;
            currentTile.code = Selected.code;
            currentTile.imageNo = Selected.imageNo;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Selected.Image = null;
            Selected.code = "";
            Selected.imageNo = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 50; i++)
            {
                for (int a = 0; a < 50; a++)
                {
                    codeArray[i][a] = tiles[i][a].code;
                    imageArray[i][a] = tiles[i][a].imageNo;
                }
            }

            saveMap savefile = new saveMap();
            savefile.saveCode = codeArray;
            savefile.saveImage = imageArray;

            try
            {
                SaveFileDialog save = new SaveFileDialog();
                save.InitialDirectory = Directory.GetParent(System.Reflection.Assembly.GetExecutingAssembly().Location).ToString();
                save.Title = "Choose where to save.";
                save.Filter = "Xml Files| *.xml";
                String SavePath;

                if (save.ShowDialog() == DialogResult.OK)
                {
                    SavePath = save.FileName;
                    FileIO file = new FileIO();
                    file.FS = SavePath;
                    file.Write(savefile);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error!!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog open = new OpenFileDialog();
                open.InitialDirectory = Directory.GetParent(System.Reflection.Assembly.GetExecutingAssembly().Location).ToString();
                open.Title = "Select a file to open.";
                open.Filter = "Xml Files| *.xml";

                if (open.ShowDialog() == DialogResult.OK)
                {
                    FileIO file = new FileIO();
                    file.FS = open.FileName;
                    saveMap loadFile = file.Read();
                    codeArray = loadFile.saveCode;
                    imageArray = loadFile.saveImage;


                    for (int i = 0; i < 50; i++)
                    {
                        for (int a = 0; a < 50; a++)
                        {
                            tiles[i][a].code = codeArray[i][a];
                            tiles[i][a].Image = null;
                            tiles[i][a].imageNo = imageArray[i][a];
                            if (imageArray[i][a] != 0)
                            {
                                tiles[i][a].Image = buttonImage[imageArray[i][a] - 1];
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error!!");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult clear = MessageBox.Show(null,"Do you really want to clear?","Clear?",MessageBoxButtons.OKCancel);
            if (clear == DialogResult.OK)
            {
                for (int i = 0; i < 50; i++)
                {
                    for (int a = 0; a < 50; a++)
                    {
                        tiles[i][a].Image = null;
                        tiles[i][a].code = null;
                        tiles[i][a].imageNo = 0;
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            String code = "";
            for (int i = 0; i < 50; i++)
            {
                for (int a = 0; a < 50; a++)
                {
                    if (tiles[i][a].code != String.Empty && tiles[i][a].code != null)
                    {
                        code += variable + "" + tiles[i][a].index + "" + tiles[i][a].code;
                    }
                }
            }

            Form2 f2 = new Form2(code);
            f2.Show();
        }
    }
}
