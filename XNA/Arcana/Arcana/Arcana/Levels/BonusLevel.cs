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
using Arcana.Enemies;
using Arcana.Shots;
using Arcana.Interactable;
using Arcana.Dialogue;
using Arcana.Plans;
using Arcana.Obstacles;
using Arcana.Prompts;

namespace Arcana.Levels
{
    class BonusLevel : ArcadeLevel
    {

        public BonusLevel(Game game, SpriteBatch spriteBatch, int startX, int startY, int stage, int currentFloor)
            : base(game, spriteBatch, startX, startY, stage, currentFloor)
        {
        }

        protected override void setStage()
        {
            for (int i = 0; i < 35; i++)
            {
                for (int a = 1; a < 12; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }


            for (int i = 0; i < 4; i++)
            {
                levelStage.setTile(0, i, 0);
                levelStage.setTile(0, i, 34);
            }
            for (int i = 9; i < 13; i++)
            {
                levelStage.setTile(0, i, 0);
                levelStage.setTile(0, i, 34);
            }
            for (int i = 5; i < 8; i++)
            {
                levelStage.setTile(0, i, 30);
                levelStage.setTile(0, i, 4);
            }


            for (int i = 1; i < 34; i++)
            {
                levelStage.setTile(2, 0, i);
                levelStage.setTile(2, 12, i);
            }

            for (int i = 9; i < 27; i++)
            {
                levelStage.setTile(2, 4, i);
                levelStage.setTile(2, 8, i);
            }

            base.setStage();
        }
        protected override void setObstacles()
        {
            Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage, 1, 9, 3, true, false,false, Color.Gray, false));
            Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage, 5, 9, 3, true, false, false, Color.Gray, false));
            Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage, 9, 9, 3, true, false, false, Color.Gray, false));

            Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage, 1, 26, 3, true, false, false, Color.Gray, false));
            Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage, 5, 26, 3, true, false, false, Color.Gray, false));
            Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage, 9, 26, 3, true, false, false, Color.Gray, false));

            //if (!this.HPpowerUp1[stage - 1])
            //{
            //    Obstacles[3].interact();
            //}
            //if (!this.AttPowerUp[stage - 1])
            //{
            //    Obstacles[5].interact();
            //}
            //if (!this.DefPowerUp[stage - 1])
            //{
            //    Obstacles[4].interact();
            //}

            base.setObstacles();
        }
        protected override void setPrompts()
        {
            Entrance = new ArcadeDoor(game, spriteBatch, 4, 34, 5, this);
            Exit.Add(new ArcadeDoor(game, spriteBatch, 4, 0, 5, this));


            prompts.Add(new PowerUp(game, 2, 12, spriteBatch, stage, this, PowerUpType.HP));
            prompts.Add(new PowerUp(game, 6, 12, spriteBatch, stage, this, PowerUpType.DEF));
            prompts.Add(new PowerUp(game, 10, 12, spriteBatch, stage, this, PowerUpType.ATT));

            ScenePlayer HPmessage = new ScenePlayer(game, spriteBatch, this);
            ScenePlayer attMessage = new ScenePlayer(game, spriteBatch, this);
            ScenePlayer defMessage = new ScenePlayer(game, spriteBatch, this);
            DialogueBlock sceneBlockHP = new DialogueBlock("", "Your HP has been increased by 4.", Color.White);
            DialogueBlock sceneBlockDef = new DialogueBlock("", "You will now be healed a bit after every floor.", Color.White);
            DialogueBlock sceneBlockAtt = new DialogueBlock("", "Your damage has been increased.", Color.White);
            switch (stage)
            {
                case 1:
                    {
                        sceneBlockHP = new DialogueBlock("", "Your HP has been increased by 4.", Color.White);
                        sceneBlockDef = new DialogueBlock("", "You will now be healed a bit after every floor.", Color.White);
                        sceneBlockAtt = new DialogueBlock("", "Your damage has been increased.", Color.White);
                        break;
                    }
                case 2:
                    {
                        sceneBlockHP = new DialogueBlock("", "Your HP has been increased by 5.", Color.White);
                        sceneBlockDef = new DialogueBlock("", "Hit invulnerability lasts longer.", Color.White);
                        sceneBlockAtt = new DialogueBlock("", "You obtained the charge shot!", Color.White);
                        break;
                    }
                case 3:
                    {
                        sceneBlockHP = new DialogueBlock("", "Your HP has been increased by 8.", Color.White);
                        sceneBlockDef = new DialogueBlock("", "All damage is now halfed!", Color.White);
                        sceneBlockAtt = new DialogueBlock("", "Your damage has been tripled!", Color.White);
                        break;
                    }
                case 4:
                    {
                        sceneBlockHP = new DialogueBlock("", "Your HP has been increased by 10!", Color.White);
                        sceneBlockDef = new DialogueBlock("", "Attackers recieve damage if you are hit!", Color.White);
                        sceneBlockAtt = new DialogueBlock("", "Your shots can now pierce walls and enemies!", Color.White);
                        break;
                    }
                case 5:
                    {
                        sceneBlockHP = new DialogueBlock("", "Your HP has been increased by 20!!", Color.White);
                        sceneBlockDef = new DialogueBlock("", "Auto-shield has been activated!!", Color.White);
                        sceneBlockAtt = new DialogueBlock("", "Your shots now steal health!!", Color.White);
                        break;
                    }
                default:
                    break;
            }
            
            HPmessage.addBlock(sceneBlockHP);
            attMessage.addBlock(sceneBlockAtt);
            defMessage.addBlock(sceneBlockDef);
            HPmessage.addObstacle(Obstacles[0],0);
            defMessage.addObstacle(Obstacles[1], 0);
            attMessage.addObstacle(Obstacles[2], 0);
            ChatPrompt HPprompt = new ChatPrompt(game, 2, 12, HPmessage, this, true,true);
            ChatPrompt defPrompt = new ChatPrompt(game, 6, 12, defMessage, this, true, true);
            ChatPrompt attPrompt = new ChatPrompt(game, 10, 12, attMessage, this, true, true);
            HPprompt.Activated = true;
            defPrompt.Activated = true;
            attPrompt.Activated = true;
            prompts.Add(HPprompt);
            prompts.Add(defPrompt);
            prompts.Add(attPrompt);

            
            base.setPrompts();
        }
    }
}
