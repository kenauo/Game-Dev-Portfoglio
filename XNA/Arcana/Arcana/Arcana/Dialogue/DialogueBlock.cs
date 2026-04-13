using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
namespace Arcana.Dialogue
{
    class DialogueBlock
    {
        private string textName = "", addText = "";
        private Color textColor = new Color();
        private List<string> addLines = new List<string>();
        private List<Color> lineColors = new List<Color>();

        public DialogueBlock(string textName, string addText, Color textColor)
        {
            this.textName = textName;
            this.addText = addText;
            this.textColor = textColor;
        }

        public void addLine(string addLine, Color lineColor)
        {
            addLines.Add(addLine);
            lineColors.Add(lineColor);
        }

        public string TextName
        {
            get { return textName; }
            set { textName = value; }
        }
        public string AddText
        {
            get { return addText; }
            set { addText = value; }
        }
        public Color TextColor
        {
            get { return textColor; }
            set { textColor = value; }
        }
        public List<string> AddLines
        {
            get { return addLines; }
            set { addLines = value; }
        }
        public List<Color> LineColors
        {
            get { return lineColors; }
            set { lineColors = value; }
        }
    }
}
