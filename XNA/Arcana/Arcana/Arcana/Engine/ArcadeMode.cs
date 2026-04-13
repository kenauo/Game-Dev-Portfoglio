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
using Arcana.Levels;

namespace Arcana.Engine
{
    class ArcadeMode : Microsoft.Xna.Framework.DrawableGameComponent
    {
        private Game game;
        private SpriteBatch spriteBatch;

        private ArcadeLevel currentLevel;
        private int currentFloor = 1, currentStage = 1, currentSubstage = 1, currentRandom, bonusSubstage = 0, challengeStage;

        public ArcadeMode(Game game, SpriteBatch spriteBatch)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            generateNext();
        }

        private void generateNext()
        {
            if (currentLevel != null)
            {
                currentLevel.Dispose();
                game.Components.Remove(currentLevel);
            }

            setStage();
            setSubstage();
            if (bonusSubstage != currentSubstage)
            {
                Random rndBonus = new Random();
                int rndBonusLevel = rndBonus.Next(1, 6);

                if (rndBonusLevel <= currentFloor - ((currentSubstage - 1) * 5))
                {
                    //currentLevel = new BonusLevel(Game, spriteBatch, 6, 34, currentStage, getHP(), currentFloor);
                    currentRandom = 0;
                    bonusSubstage = currentSubstage;
                    game.Components.Add(currentLevel);
                    return;
                }
            }

            if (false)//challengeStage != currentStage)
            {
                Random rndBonus = new Random();
                int rndBonusLevel = rndBonus.Next(1, 11);

                if (rndBonusLevel <= currentFloor - ((currentStage - 1) * 10))
                {
                    //currentLevel = new ArcadeChallenge(Game, spriteBatch, 0, 1, currentStage, getPowerUps(), getHP(), currentFloor);
                    currentRandom = 0;
                    challengeStage = currentStage;
                    game.Components.Add(currentLevel);
                    return;
                }
            }


            Random rnd = new Random();
            int rndLevel = 3;// rnd.Next(1, 6);

            while (currentRandom == rndLevel)
            {
                rndLevel = rnd.Next(1, 6);
            }

            currentRandom = rndLevel;

            switch (rndLevel)
            {
                case 1:
                    {
                        currentLevel = new ArcadeLevel1(game, spriteBatch, 2, 30, currentStage, getPowerUps(), currentFloor);
                        break;
                    }
                case 2:
                    {
                        currentLevel = new ArcadeLevel2(game, spriteBatch, 3, 33, currentStage, getPowerUps(), currentFloor);
                        break;
                    }
                case 3:
                    {
                        currentLevel = new ArcadeLevel3(game, spriteBatch, 33, 42, currentStage, getPowerUps(), currentFloor);
                        break;
                    }
                case 4:
                    {
                        currentLevel = new ArcadeLevel4(game, spriteBatch, 0, 1, currentStage, getPowerUps(), currentFloor);
                        break;
                    }
                case 5:
                    {
                        currentLevel = new ArcadeLevel5(game, spriteBatch, 0, 1, currentStage, getPowerUps(), currentFloor);
                        break;
                    }
                default:
                    break;
            }

            game.Components.Add(currentLevel);
        }
        private void setStage()
        {
            currentStage = 1;
            if (currentFloor > 40)
            {
                currentStage = 5;
            }
            else if (currentFloor > 30)
            {
                currentStage = 4;
            }
            else if (currentFloor > 20)
            {
                currentStage = 3;
            }
            else if (currentFloor > 10)
            {
                currentStage = 2;
            }
        }
        private void setSubstage()
        {
            currentSubstage = 1;
            if (currentFloor > 45)
            {
                currentSubstage = 10;
            }
            else if (currentFloor > 40)
            {
                currentSubstage = 9;
            }
            else if (currentFloor > 35)
            {
                currentSubstage = 8;
            }
            else if (currentFloor > 30)
            {
                currentSubstage = 7;
            }
            else if (currentFloor > 25)
            {
                currentSubstage = 6;
            }
            else if (currentFloor > 20)
            {
                currentSubstage = 5;
            }
            else if (currentFloor > 15)
            {
                currentSubstage = 4;
            }
            else if (currentFloor > 10)
            {
                currentSubstage = 3;
            }
            else if (currentFloor > 5)
            {
                currentSubstage = 2;
            }
        }
        private List<bool[]> getPowerUps()
        {
            if (currentLevel == null)
            {
                return null;
            }
            else
            {
                List<bool[]> powerUps = new List<bool[]>();
                //powerUps.Add(currentLevel.HPpowerUp1);
                //powerUps.Add(currentLevel.DefPowerUp);
                //powerUps.Add(currentLevel.AttPowerUp);
                return powerUps;
            }
        }

        public override void Update(GameTime gameTime)
        {
            if (currentLevel.Exit[0].Triggered)
            {
                currentFloor++;
                generateNext();
            }
            if (currentLevel.Exit.Count > 1 && currentLevel.Exit[1].Triggered)
            {
                currentFloor += 3;
                generateNext();
            }
            if (currentLevel.Exit.Count > 2 && currentLevel.Exit[2].Triggered)
            {
                currentFloor++;
                generateNext();
            }
        }
    }
}