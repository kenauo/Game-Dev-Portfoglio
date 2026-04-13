using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace Arcana.Engine
{
    class Decoration
    {
        private Texture2D sprite;
        private Vector2 spritePosition = new Vector2();
        private String decorationName = "";

        public Decoration(Game game,int xGrid, int yGrid, String decoration)
        {
            decorationName = decoration;
            sprite = game.Content.Load<Texture2D>("Decoration\\" + decoration);
            spritePosition.X = (xGrid * Stage.TileWidth);
            spritePosition.Y = (yGrid * -Stage.TileHeight);
        }

        public Texture2D Sprite
        {
            get { return sprite; }
            set { sprite = value; }
        }
        public Vector2 SpritePosition
        {
            get { return spritePosition; }
            set { spritePosition = value; }
        }
        public String DecorationName
        {
            get { return decorationName; }
            set { decorationName = value; }
        }
    }
}
