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
using Arcana.Dialogue;
using Arcana.Obstacles;

namespace Arcana.Engine
{
    class ScenePlayer : Microsoft.Xna.Framework.DrawableGameComponent
    {
        protected Game game;
        protected SpriteBatch spriteBatch;
        protected LevelBase level;

        //sprite action info
        private List<DialogueBlock> dialogueBlocks = new List<DialogueBlock>();
        private int currentProgress = 0;
        private DialogueBox chatBox;
        private List<DialogueSprite> sprites = new List<DialogueSprite>();
        private List<DialogueSpriteAction> spriteActions = new List<DialogueSpriteAction>();
        private List<int> spriteIndexes = new List<int>();
        private List<int> actionTimes = new List<int>();
        private List<int[]> actionArgs = new List<int[]>();
        private bool finished = false;

        //prompt info
        private List<PromptBase> prompts = new List<PromptBase>();
        private List<bool> promptActivate = new List<bool>();
        private List<int> promptTime = new List<int>();

        //Elevator info
        private List<Elevator> elevators = new List<Elevator>();
        private List<int> elevatorTime = new List<int>();

        //Obstacle info
        private List<ObstacleBase> obstacles = new List<ObstacleBase>();
        private List<int> obstacleTime = new List<int>();

        //Camera info
        private List<Vector2> cameraMove = new List<Vector2>();
        private List<int> moveTime = new List<int>();
        private bool cameraSet = true;
        private Vector2 currentCam, destinationCam;
        private int cameraSpeed = 5;

        public ScenePlayer(Game game, SpriteBatch spriteBatch)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
        }
        public ScenePlayer(Game game, SpriteBatch spriteBatch, LevelBase level)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.level = level;
        }

        public void addBlock(DialogueBlock block)
        {
            dialogueBlocks.Add(block);
        }
        public void addSprite(DialogueSprite sprite)
        {
            sprites.Add(sprite);

        }
        public void addAction(int spriteIndex, DialogueSpriteAction action, int actionTime, int[] actionArg)
        {
            spriteIndexes.Add(spriteIndex);
            spriteActions.Add(action);
            actionTimes.Add(actionTime);
            actionArgs.Add(actionArg);
        }
        public void addPrompt(PromptBase prompt, bool activated, int promptTime)
        {
            prompts.Add(prompt);
            promptActivate.Add(activated);
            this.promptTime.Add(promptTime);
        }
        public void addCameraMove(Vector2 move, int moveTime)
        {
            cameraMove.Add(move);
            this.moveTime.Add(moveTime);
        }
        public void addObstacle(ObstacleBase obstacle, int time)
        {
            obstacles.Add(obstacle);
            obstacleTime.Add(time);
        }
        public void openElevator(Elevator elevator, int time)
        {
            elevators.Add(elevator);
            elevatorTime.Add(time);
        }
        public void start()
        {
            for (int i = 0; i < sprites.Count; i++)
            {
                game.Components.Add(sprites[i]);
            }
            Finished = false;
            currentProgress = 0;
            showBox();
        }
        private void showBox()
        {
            for (int i = 0; i < spriteActions.Count; i++)
            {
                if (actionTimes[i] == currentProgress)
                {
                    sprites[spriteIndexes[i]].action(spriteActions[i], actionArgs[i]);
                }
            }

            for (int i = 0; i < prompts.Count; i++)
            {
                if (promptTime[i] == currentProgress)
                {
                    prompts[i].Activated = promptActivate[i];
                }
            }

            for (int i = 0; i < cameraMove.Count; i++)
            {
                if (moveTime[i] == currentProgress)
                {
                    cameraSet = false;
                    currentCam = level.Player.StageOffset;
                    destinationCam = currentCam + cameraMove[i];
                }
            }
            for (int i = 0; i < elevators.Count; i++)
            {
                if (elevatorTime[i] == currentProgress)
                {
                    elevators[i].openElevator();
                }
            }
            for (int i = 0; i < obstacles.Count; i++)
            {
                if (obstacleTime[i] == currentProgress)
                {
                    obstacles[i].interact();
                }
            }

            chatBox = new DialogueBox(game, spriteBatch);
            chatBox.addText(dialogueBlocks[currentProgress].TextName, dialogueBlocks[currentProgress].AddText, dialogueBlocks[currentProgress].TextColor);
            for (int i = 0; i < dialogueBlocks[currentProgress].AddLines.Count; i++)
            {
                chatBox.addLine(dialogueBlocks[currentProgress].AddLines[i], dialogueBlocks[currentProgress].LineColors[i]);
            }
            chatBox.start();
            game.Components.Add(chatBox);
        }

        public override void Update(GameTime gameTime)
        {
            bool spriteFinished = false;
            if (sprites.Count > 0)
            {
                for (int i = 0; i < sprites.Count; i++)
                {
                    if (sprites[i].Finished)
                    {
                        spriteFinished = true;
                    }
                    else
                    {
                        spriteFinished = false;
                        break;
                    }
                }
            }
            else
            {
                spriteFinished = true;
            }
            

            if (!cameraSet)
            {
                bool xCheck = false;
                bool yCheck = false;

                if (currentCam.X < destinationCam.X)
                {
                    currentCam.X += cameraSpeed;
                }
                else if (currentCam.X > destinationCam.X)
                {
                    currentCam.X -= cameraSpeed;
                }
                else
                {
                    xCheck = true;
                }

                if (currentCam.Y < destinationCam.Y)
                {
                    currentCam.Y += cameraSpeed;
                }
                else if (currentCam.Y > destinationCam.Y)
                {
                    currentCam.Y -= cameraSpeed;
                }
                else
                {
                    yCheck = true;
                }

                level.Player.StageOffset = currentCam;

                if (yCheck && xCheck)
                {
                    cameraSet = true;
                }
            }

            if (chatBox.Finished && spriteFinished && cameraSet)
            {
                currentProgress++;
                if (currentProgress >= dialogueBlocks.Count)
                {
                    Finished = true;
                    for (int i = 0; i < sprites.Count; i++)
                    {
                        game.Components.Remove(sprites[i]);
                    }
                    game.Components.Remove(chatBox);
                }
                else
                {
                    game.Components.Remove(chatBox);
                    showBox();
                }
            }
        }

        public bool Finished
        {
            get { return finished; }
            set { finished = value; }
        }
    }
}
