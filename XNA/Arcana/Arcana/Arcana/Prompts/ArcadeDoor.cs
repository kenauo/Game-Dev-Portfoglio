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

namespace Arcana.Prompts
{
    class ArcadeDoor : PromptBase
    {
        private SpriteBatch spriteBatch;
        private int blockWidth = 1;
        private Texture2D sprite;
        private LevelBase level;
        private Rectangle leftSourceRect = new Rectangle(0, 0, 40, 40),
            centerSourceRect = new Rectangle(40, 0, 40, 40),
            rightSourceRect = new Rectangle(80, 0, 40, 40);

        private bool triggered = false;

        public ArcadeDoor(Game game, SpriteBatch spriteBatch, int xGrid, int yGrid, int blockWidth, LevelBase level)
            : base(game, xGrid, yGrid,true)
        {
            //Main info
            this.blockWidth = blockWidth;
            this.spriteBatch = spriteBatch;
            this.sprite = game.Content.Load<Texture2D>("Obstacle\\ArcadeDoor");
            this.level = level;
            this.promptRec.Width = 40 * blockWidth;
            this.Activated = true;
        }

        private void prompt()
        {
            this.triggered = true;
            if (disable)
            {
                this.Activated = false;
            }
        }

        public override void Update(GameTime gameTime)
        {
            if (Activated && level.Player.HitBox.Intersects(promptRec))
            {
                prompt();
            }
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(sprite, new Vector2(promptRec.X, promptRec.Y) + level.Player.StageOffset, leftSourceRect, new Color(240, 173, 59));

            for (int i = 0; i < (blockWidth - 2); i++)
            {
                spriteBatch.Draw(sprite, new Vector2(promptRec.X, promptRec.Y) + level.Player.StageOffset + new Vector2(40 * (i + 1), 0), centerSourceRect, new Color(240, 173, 59));
            }

            spriteBatch.Draw(sprite, new Vector2(promptRec.X, promptRec.Y) + level.Player.StageOffset + new Vector2(40 * (blockWidth - 1), 0), rightSourceRect, new Color(240, 173, 59));

            spriteBatch.End();
        }

        public bool Triggered
        {
            get { return triggered; }
            set { triggered = value; }
        }
    }
}
