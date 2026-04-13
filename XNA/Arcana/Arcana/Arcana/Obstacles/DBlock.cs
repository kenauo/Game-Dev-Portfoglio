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
    class DBlock : ObstacleBase
    {
        private int blockWidth = 3, intervalIndex = 0, intervalAdd = 100;
        private float currentInterval = 0;
        private int[] intervals;

        private Rectangle leftSourceRect = new Rectangle(0, 0, 40, 40),
            centerSourceRect = new Rectangle(40, 0, 40, 40),
            rightSourceRect = new Rectangle(80, 0, 40, 40);

        public DBlock(Game game, SpriteBatch spriteBatch, Stage levelStage, int xGrid, int yGrid,
          int blockWidth, int[] intervals)
            : base(game, spriteBatch, levelStage, xGrid, yGrid)
        {
            //Main info
            this.blockHeight = 1;
            this.blockWidth = blockWidth;
            this.intervals = intervals;

            this.sprite = game.Content.Load<Texture2D>("Obstacle\\DBlock");
            if (blockWidth == 1)
            {
                leftSourceRect.Width = 20;
                rightSourceRect.Width = 20;
                rightSourceRect.X += 20;
            }
        }
        public DBlock(Game game, SpriteBatch spriteBatch, float scale, int xGrid, int yGrid,
          int blockWidth, int[] intervals)
            : base(game, spriteBatch, xGrid, yGrid, scale)
        {
            //Main info
            this.blockHeight = 1;
            this.blockWidth = blockWidth;
            this.intervals = intervals;

            this.sprite = game.Content.Load<Texture2D>("Obstacle\\DBlock");
            if (blockWidth == 1)
            {
                leftSourceRect.Width = 20;
                rightSourceRect.Width = 20;
                rightSourceRect.X += 20;
            }
        }

        public override void Initialize()
        {
            if (!set)
            {
                currentInterval = 0;
                intervalIndex = 0;
                tangible = true;
                Visible = true;
            }
            base.Initialize();
        }
        public override void Update(GameTime gameTime)
        {
            if (intervals != null)
            {
                currentInterval += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                if (currentInterval > intervals[intervalIndex])
                {
                    if (tangible)
                    {
                        this.tangible = false;
                        this.Visible = false;
                    }
                    else
                    {
                        this.tangible = true;
                        this.Visible = true;
                    }

                    currentInterval = 0;
                    if (intervalIndex < intervals.Length - 1)
                    {
                        intervalIndex++;
                    }
                    else
                    {
                        intervalIndex = 0;
                    }
                    setBorders();
                }
            }
        }
        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);

            if (blockWidth > 1)
            {
                spriteBatch.Draw(sprite, SpritePosition + stageOffset, leftSourceRect, Color.White, 0, new Vector2(), 1, SpriteEffects.None, 0);

                for (int i = 0; i < (blockWidth - 2); i++)
                {
                    spriteBatch.Draw(sprite, SpritePosition + stageOffset + new Vector2(40 * (i + 1), 0), centerSourceRect, Color.White,
                        0, new Vector2(), 1, SpriteEffects.None, 0);
                }

                spriteBatch.Draw(sprite, SpritePosition + stageOffset + new Vector2(40 * (blockWidth - 1), 0), rightSourceRect, Color.White,
                    0, new Vector2(), 1, SpriteEffects.None, 0);
            }
            else
            {
                spriteBatch.Draw(sprite, SpritePosition + stageOffset, leftSourceRect, Color.White, 0, new Vector2(), 1, SpriteEffects.None, 0);
                spriteBatch.Draw(sprite, SpritePosition + stageOffset + new Vector2(20, 0), rightSourceRect, Color.White,
                    0, new Vector2(), 1, SpriteEffects.None, 0);
            }

            drawAfter();
        }

        public int[] Intervals
        {
            get { return intervals; }
            set { intervals = value; }
        }
        public int BlockWidth
        {
            get { return blockWidth; }
            set { blockWidth = value; }
        }
        public int IntervalAdd
        {
            get { return intervalAdd; }
            set { intervalAdd = value; }
        }
    }
}
