using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MapMaker
{
    [Serializable]
    public class MapTile : PictureBox
    {
        public string code;
        public string index;
        public int imageNo;

        public MapTile()
            : base()
        {
        }

        public MapTile(int x, int y, int width, int height, string index)
            : base()
        {
            this.Location = new Point(x, y);
            this.Width = width;
            this.Height = height;
            this.index = index;
            this.BackColor = Color.Aqua;
        }
    }
}
