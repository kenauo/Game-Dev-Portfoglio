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
    class IceBlock : ObstacleBase
    {
        private Vector2 iceLoc = new Vector2();
        private Rectangle iceRect = new Rectangle();
        private bool showDraw = false;

        public IceBlock(Game game, SpriteBatch spriteBatch, Stage levelStage, int xGrid, int yGrid,
            bool showDraw)
            : base(game, spriteBatch, levelStage, xGrid, yGrid)
        {
            this.showDraw = showDraw;
        }
        public IceBlock(Game game, SpriteBatch spriteBatch, float scale, int xGrid, int yGrid)
            : base(game, spriteBatch, xGrid, yGrid, scale)
        {

        }

        public override void setBorders()
        {
            base.setBorders();

            iceLoc = new Vector2(spritePosition.X, spritePosition.Y - 5);
            iceRect = new Rectangle((int)iceLoc.X, (int)iceLoc.Y, SpriteRec.Width,5);
        }
        public override void Initialize()
        {
            if (!set)
            {
                setObstaclePosition(xGrid, yGrid);
                SpriteRec = new Rectangle((int)spritePosition.X, (int)spritePosition.Y, 40, 40);
                setBorders();
                set = true;
            }
        }
        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);

            if (showDraw)
            {
                spriteBatch.Draw(dot, iceLoc + stageOffset, iceRect, Color.LightBlue);
            }

            drawAfter();
        }

        public Rectangle IceRect
        {
            get { return iceRect; }
            set { iceRect = value; }
        }
    }
}
