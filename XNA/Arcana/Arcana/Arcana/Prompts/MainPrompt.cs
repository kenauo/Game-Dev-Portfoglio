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
    class MainPrompt : PromptBase
    {
        private LevelBase level;
        private CharAction action = CharAction.moveRight;
        private bool tap = false;

        public MainPrompt(Game game, int xGrid, int yGrid, LevelBase level, CharAction action, bool disable)
            : base(game, xGrid, yGrid, disable)
        {
            this.level = level;
            this.action = action;
        }

        public MainPrompt(Game game, int xGrid, int yGrid,int xSize, int ySize, LevelBase level, CharAction action, bool disable)
            : base(game, xGrid, yGrid, xSize, ySize, disable)
        {
            this.level = level;
            this.action = action;
        }

        private void prompt()
        {
            switch (action)
            {
                case CharAction.moveRight:
                    {
                        level.Player.moveLeft = false;
                        level.Player.moveRight = true;
                        break;
                    }
                case CharAction.moveLeft:
                    {
                        level.Player.moveRight = false;
                        level.Player.moveLeft = true;
                        break;
                    }
                case CharAction.moveJump:
                    {
                        level.Player.moveJump = true;
                        break;
                    }
                case CharAction.stop:
                    {
                        level.Player.moveRight = false;
                        level.Player.moveLeft = false;
                        break;
                    }
                case CharAction.tapLeft:
                    {
                        level.Player.moveRight = false;
                        level.Player.moveLeft = true;
                        tap = true;
                        break;
                    }
                case CharAction.tapRight:
                    {
                        level.Player.moveLeft = false;
                        level.Player.moveRight = true;
                        tap = true;
                        break;
                    }
                default:
                    break;
            }
            if (disable)
            {
                this.Activated = false;
            }
        }

        public override void Update(GameTime gameTime)
        {
            if (tap)
            {
                action = CharAction.stop;
                tap = false;
                prompt();
            }
            if (Activated && level.Player.HitBox.Intersects(promptRec))
            {
                prompt();
            }
        }
    }
}
