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
using Microsoft.Xna.Framework.Net;
using Microsoft.Xna.Framework.Storage;


namespace DistortionProject.Layers
{
    class SelectIcon : Microsoft.Xna.Framework.DrawableGameComponent
    {
        Game game;
        SpriteBatch spriteBatch;
        Texture2D sprite;
        Texture2D icon;
        Color color;

        Vector2 spriteCenter;
        Vector2 iconCenter = new Vector2(15,15);
        public Vector2 position;
        public Vector2 bgMove;
        public Rectangle iconRec = new Rectangle(200, 200, 50, 50);

        public SelectIcon(Game game, SpriteBatch spriteBatch, Texture2D sprite, Texture2D icon,Color color, Vector2 position)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.sprite = sprite;
            this.icon = icon;
            this.color = color;
            this.position = position;
            this.DrawOrder = 1;

            if (sprite != null)
            {
                spriteCenter = new Vector2((float)Math.Round((double)sprite.Width / 2), (float)Math.Round((double)sprite.Height / 2));
            }
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);

            if (sprite != null)
            {
                spriteBatch.Draw(sprite, position + bgMove, null, Color.White, 0, spriteCenter, 1, SpriteEffects.None, 0);
            }

            spriteBatch.Draw(icon, position + bgMove, null, color, 0, iconCenter, 1, SpriteEffects.None, 0);
            iconRec.X = (int) (position.X + bgMove.X - iconCenter.X);
            iconRec.Y = (int)(position.Y + bgMove.Y - iconCenter.Y);

            spriteBatch.End();
        }
    }
}
