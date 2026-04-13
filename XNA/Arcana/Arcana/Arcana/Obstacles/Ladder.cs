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
using Arcana.Engine;

namespace Arcana.Obstacles
{
    class Ladder : ObstacleBase
    {
        private int size = 0;
        private Rectangle topSourceRect = new Rectangle(0, 0, 40, 40),
            centerSourceRect = new Rectangle(0, 40, 40, 40),
            bottomSourceRect = new Rectangle(0, 80, 40, 40);

        public Ladder(Game game, SpriteBatch spriteBatch, Stage levelStage, int xGrid, int yGrid,
           int size)
            : base(game, spriteBatch, levelStage, xGrid, yGrid)
        {
            this.sprite = game.Content.Load<Texture2D>("Obstacle\\Ladder");
            this.size = size;
            this.tangible = false;
            this.climable = true;

            if (size == 1)
            {
                topSourceRect.Height = 20;
                bottomSourceRect.Height = 20;
                bottomSourceRect.Y += 20;
            }
        }
        public Ladder(Game game, SpriteBatch spriteBatch, float scale, int xGrid, int yGrid,
          int size)
            : base(game, spriteBatch, xGrid, yGrid, scale)
        {
            this.sprite = game.Content.Load<Texture2D>("Obstacle\\Ladder");
            this.size = size;

            if (size == 1)
            {
                topSourceRect.Height = 20;
                bottomSourceRect.Height = 20;
                bottomSourceRect.Y += 20;
            }
        }

        public override void setBorders()
        {
            base.setBorders();
            climbRec = new Rectangle((int)spritePosition.X, (int)spritePosition.Y - 32,
                40, ((size + 1) * 40) + 20);
        }
        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);

            if (size > 1)
            {
                spriteBatch.Draw(sprite, spritePosition + stageOffset, topSourceRect, Color.White);

                for (int i = 0; i < size - 2; i++)
                {
                    spriteBatch.Draw(sprite, spritePosition + stageOffset + new Vector2(0, (i + 1) * 40),
                    centerSourceRect, Color.White);
                }

                spriteBatch.Draw(sprite, spritePosition + stageOffset + new Vector2(0, (size - 1) * 40),
                    bottomSourceRect, Color.White);
            }
            else
            {
                spriteBatch.Draw(sprite, SpritePosition + stageOffset, topSourceRect, Color.White, 0, new Vector2(), 1, SpriteEffects.None, 0);
                spriteBatch.Draw(sprite, SpritePosition + stageOffset + new Vector2(0, 20), bottomSourceRect, Color.White,
                    0, new Vector2(), 1, SpriteEffects.None, 0);
            }

            drawAfter();
        }

        public int Size
        {
            get { return size; }
            set { size = value; }
        }
    }
}
