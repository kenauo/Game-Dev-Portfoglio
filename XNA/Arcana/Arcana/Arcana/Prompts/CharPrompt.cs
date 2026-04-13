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
    enum CharAction { moveRight, moveLeft, moveJump, stop, tapLeft, tapRight };

    class CharPrompt : PromptBase
    {
        private List<CharacterBase> characters = new List<CharacterBase>();
        private CharAction action = CharAction.moveRight;
        private bool tap = false;

        public CharPrompt(Game game, int xGrid, int yGrid, CharAction action, bool disable)
            : base(game, xGrid, yGrid, disable)
        {
            this.action = action;
        }

        public CharPrompt(Game game, int xGrid, int yGrid, int xSize, int ySize, CharAction action, bool disable)
            : base(game, xGrid, yGrid, xSize, ySize, disable)
        {
            this.action = action;
        }

        public void addCharacter(CharacterBase character)
        {
            characters.Add(character);
        }
        private void prompt(CharacterBase character)
        {
            switch (action)
            {
                case CharAction.moveRight:
                    {
                        character.moveLeft = false;
                        character.moveRight = true;
                        break;
                    }
                case CharAction.moveLeft:
                    {
                        character.moveRight = false;
                        character.moveLeft = true;
                        break;
                    }
                case CharAction.moveJump:
                    {
                        character.moveJump = true;
                        break;
                    }
                case CharAction.stop:
                    {
                        character.moveRight = false;
                        character.moveLeft = false;
                        break;
                    }
                case CharAction.tapLeft:
                    {
                        character.moveRight = false;
                        character.moveLeft = true;
                        tap = true;
                        break;
                    }
                case CharAction.tapRight:
                    {
                        character.moveLeft = false;
                        character.moveRight = true;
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
                this.Activated = true;
                tap = false;
            }
            if (Activated)
            {
                for (int i = 0; i < characters.Count; i++)
                {
                    if (characters[i].HitBox.Intersects(promptRec))
                    {
                        prompt(characters[i]);
                    }
                }
            }
        }
    }
}
