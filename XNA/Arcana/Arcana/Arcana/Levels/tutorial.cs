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
    class tutorial: LevelBase
    {
        public tutorial(Game game, SpriteBatch spriteBatch, int startX, int startY)
            : base(game, spriteBatch, startX, startY)
        {
            loadhud = false;
        }

        protected override void setStage()
        {
            for (int i = 0; i < 45; i++)
            {
                for (int a = 0; a < 35; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }

            // Decorations
            levelStage.setDecoration(25, 32, "window");

            //Blocks
            for (int i = 0; i < 46; i++)
            {
                 levelStage.setTile(2, 0, i);
                 levelStage.setTile(2, 35, i);
            }
            for (int i = 4; i < 16; i++)
            {
                levelStage.setTile(2, 7, i);
                levelStage.setTile(2, 7, i + 15);
                levelStage.setTile(2, 7, i + 30);
            }



            for (int i = 7; i < 35; i++)
            {
                levelStage.setTile(0, i, 0);
            }
            for (int i = 8; i < 17; i++)
            {
                levelStage.setTile(0,i, 15);
                levelStage.setTile(0, i, 30);
            }
            for (int i = 20; i < 35; i++)
            {
                levelStage.setTile(0,i, 30);
            }
            for (int i = 24; i < 35; i++)
            {
                levelStage.setTile(0, i, 15);
            }
            for (int i = 27; i < 35; i++)
            {
                levelStage.setTile(0, i, 4);
            }
            base.setStage();
        }
        protected override void setEnemies()
        {
            //Knife knife = new Knife(game, spriteBatch, levelStage, 30, 34);
            //enemies.Add(knife);
            base.setEnemies();
        }
        private ScenePlayer doorScene;
        protected override void setInteractables()
        {
            Door floor1 = new Door(game, spriteBatch, levelStage, 32, 1);
            floor1.setPlan(new DemoPlan(game, spriteBatch, 0), this);
            interactables.Add(floor1);

            Door floor2 = new Door(game, spriteBatch, levelStage, 32, 16);

            doorScene = new ScenePlayer(game, spriteBatch);
            DialogueSprite fortune = new DialogueSprite(game, spriteBatch, "Fortune",220,3);
            doorScene.addSprite(fortune);

            int progress = 0;
            DialogueBlock sceneBlock = new DialogueBlock("", "This door is locked.", Color.White);
            doorScene.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Fortune", "Of course...", Color.White);
            doorScene.addAction(0, DialogueSpriteAction.enterRight, progress, null);
            doorScene.addAction(0, DialogueSpriteAction.flipFalse, progress, null);
            doorScene.addBlock(sceneBlock);
            progress++;

            floor2.setScene(doorScene,this);
            interactables.Add(floor2);

            Door floor3 = new Door(game, spriteBatch, levelStage, 32, 31);
            floor3.setMessage(new DialogueBlock("", "This door is locked.", Color.Black));
            interactables.Add(floor3);

            base.setInteractables();
        }

        private Elevator elevator;
        protected override void setObstacles()
        {
            Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage, 27, 3, 3, true, true, false, Color.Gray, false));
            Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage, 28, 3, 3, false, true, false, Color.Gray, false));
            Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage, 29, 3, 3, true, true, false, Color.Gray, false));
            Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage, 30, 3, 3, false, true, false, Color.Gray, false));
            Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage, 31, 3, 3, true, true, false, Color.Gray, false));

            for (int i = 0; i < 5; i++)
            {
                Obstacles.Add(new Light(game, spriteBatch, levelStage, 17 + i, 4, (SlideDoor)Obstacles[i]));
            }



            Switch doorSwitch1 = new Switch(game, spriteBatch, levelStage, 17, 1, Direction.down, SwitchType.number, 2, false);
            Switch doorSwitch2 = new Switch(game, spriteBatch, levelStage, 19, 1, Direction.down, SwitchType.number, 4, false);
            Switch doorSwitch3 = new Switch(game, spriteBatch, levelStage, 21, 1, Direction.down, SwitchType.inverse, 0, false);
            Switch resetSwitch = new Switch(game, spriteBatch, levelStage, 24, 1, Direction.down, SwitchType.cSwitch, 0, false);
            for (int i = 0; i < 5; i++)
            {
                doorSwitch1.addObstacle(Obstacles[i]);
                doorSwitch2.addObstacle(Obstacles[i]);
                doorSwitch3.addObstacle(Obstacles[i]);
            }
            resetSwitch.addObstacle(doorSwitch1);
            resetSwitch.addObstacle(doorSwitch2);
            resetSwitch.addObstacle(doorSwitch3);

            Obstacles.Add(doorSwitch1);
            Obstacles.Add(doorSwitch2);
            Obstacles.Add(doorSwitch3);
            Obstacles.Add(resetSwitch);


            elevator = new Elevator(game, spriteBatch, levelStage, new Vector2(1, 34), new Vector2(6, 5), this, true, new int[] { 30, 15, 0 }, false);

            Obstacles.Add(elevator);


            base.setObstacles();
        }
        protected override void setCharacters()
        {
            CharacterBase empress = new CharacterBase(game, spriteBatch, 33, 31,"Empress");
            Characters.Add(empress);
            CharacterBase MC = new CharacterBase(game, spriteBatch, 33, 31,"MC");
            Characters.Add(MC);
            CharacterBase priestess = new CharacterBase(game, spriteBatch, 7, 31,"Priestess");
            Characters.Add(priestess);

            base.setCharacters();
        }
        protected override void setPrompts()
        {
            //setScene1();
            //setScene2();
            //setScene3();
            //setScene4();
            //setScene5();

            base.setPrompts();
        }

        private void setScene1()
        {
            //prompts
            MainPrompt tapLeft = new MainPrompt(game, 22, 31, this, CharAction.tapLeft, true);
            tapLeft.Activated = true;
            prompts.Add(tapLeft);
            MainPrompt tapRight = new MainPrompt(game, 22, 31, this, CharAction.tapRight, true);
            prompts.Add(tapRight);


            CharPrompt moveLeftMC = new CharPrompt(game, 33, 31, CharAction.moveLeft, true);
            CharPrompt moveLeftEmpress = new CharPrompt(game, 33, 31, CharAction.moveLeft, true);
            CharPrompt stopMC = new CharPrompt(game, 25, 31, CharAction.stop, true);
            CharPrompt stopEmpress = new CharPrompt(game, 24, 31, CharAction.stop, true);

            moveLeftEmpress.addCharacter(characters[0]);
            moveLeftMC.addCharacter(characters[1]);
            stopMC.addCharacter(characters[1]);
            stopEmpress.addCharacter(characters[0]);

            prompts.Add(moveLeftEmpress);
            prompts.Add(moveLeftMC);
            prompts.Add(stopMC);
            prompts.Add(stopEmpress);


            CharPrompt jumpBoth = new CharPrompt(game, 20, 31, CharAction.moveJump, false);
            jumpBoth.addCharacter(characters[0]);
            jumpBoth.addCharacter(characters[1]);
            prompts.Add(jumpBoth);
           

            CharPrompt moveLeftMC2 = new CharPrompt(game, 25, 31, CharAction.moveLeft, true);
            CharPrompt moveLeftEmpress2 = new CharPrompt(game, 24, 31, CharAction.moveLeft, true);
            moveLeftMC2.addCharacter(characters[1]);
            moveLeftEmpress2.addCharacter(characters[0]);
            prompts.Add(moveLeftMC2);
            prompts.Add(moveLeftEmpress2);

            CharPrompt stopMC2 = new CharPrompt(game, 12, 31, CharAction.stop, true);
            CharPrompt stopEmpress2 = new CharPrompt(game, 11, 31, CharAction.stop, true);
            stopMC2.addCharacter(characters[1]);
            stopEmpress2.addCharacter(characters[0]);
            prompts.Add(stopMC2);
            prompts.Add(stopEmpress2);


            //Scene
            ScenePlayer scene1 = new ScenePlayer(game, spriteBatch, this);

            DialogueSprite fortune = new DialogueSprite(game, spriteBatch, "Fortune",220,4);
            DialogueSprite empress = new DialogueSprite(game, spriteBatch, "Empress", 220, 1);
            DialogueSprite mc = new DialogueSprite(game, spriteBatch, "MC", 220, 0);

            scene1.addSprite(fortune);
            scene1.addSprite(mc);
            scene1.addSprite(empress);


            //Scene parts
            int progress = 0;
            DialogueBlock sceneBlock = new DialogueBlock("Fortune", "Ugh... w-where am I?", Color.White);
            scene1.addAction(0, DialogueSpriteAction.enterLeft, progress, new int[] { 100, 100 });
            scene1.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Empress", "That's what I'd like to know.", Color.White);
            scene1.addAction(2, DialogueSpriteAction.enterRight, progress, null);
            scene1.addPrompt(moveLeftEmpress,true, progress);
            scene1.addPrompt(stopEmpress, true, progress);
            scene1.addBlock(sceneBlock);
            
            progress++;

            sceneBlock = new DialogueBlock("MC", "Same here.", Color.White);
            scene1.addAction(1, DialogueSpriteAction.enterCenter, progress, new int[] { 0, 100 });
            scene1.addPrompt(moveLeftMC, true, progress);
            scene1.addPrompt(stopMC, true, progress);
            scene1.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Fortune", "Wha-! Who are you?!", Color.White);
            scene1.addAction(0, DialogueSpriteAction.flipTrue, progress, null);
            scene1.addAction(0, DialogueSpriteAction.moveLeft, progress, new int[] { 100, 400 });
            scene1.addAction(0, DialogueSpriteAction.switchFrame, progress, new int[] {2});
            scene1.addPrompt(tapRight, true, progress);
            scene1.addBlock(sceneBlock);
            scene1.addCameraMove(new Vector2(-200, 0), progress);
            progress++;

            sceneBlock = new DialogueBlock("Empress", "That's not important right now. What's important is that we get out of here.", Color.White);
            scene1.addAction(1, DialogueSpriteAction.moveRight, progress, new int[] { 200, 500 });
            scene1.addAction(2, DialogueSpriteAction.moveLeft, progress, new int[] { 100, 300 });
            scene1.addAction(2, DialogueSpriteAction.switchFrame, progress, new int[] { 3 });
            scene1.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("MC", "We're as lost as you are right now...", Color.White);
            scene1.addAction(1, DialogueSpriteAction.moveLeft, progress, new int[] { 200, 500 });
            scene1.addAction(2, DialogueSpriteAction.moveRight, progress, new int[] { 100, 300 });
            scene1.addAction(1, DialogueSpriteAction.switchFrame, progress, new int[] { 3 });
            scene1.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Fortune", "How do we get out?!", Color.White);
            scene1.addAction(0, DialogueSpriteAction.moveRight, progress, new int[] { 50 });
            scene1.addAction(0, DialogueSpriteAction.switchFrame, progress, new int[] { 4 });
            scene1.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Empress", "Have you not been listening? We've got no clue either!", Color.White);
            scene1.addAction(1, DialogueSpriteAction.moveRight, progress, new int[] { 200, 500 });
            scene1.addAction(2, DialogueSpriteAction.moveLeft, progress, new int[] { 100, 300 });
            scene1.addAction(2, DialogueSpriteAction.switchFrame, progress, new int[] { 4 });
            scene1.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("MC", "Hey, look, there's someone else over here!", Color.White);
            scene1.addAction(1, DialogueSpriteAction.moveLeft, progress, new int[] { 300, 500 });
            scene1.addAction(2, DialogueSpriteAction.moveRight, progress, new int[] { 100, 300 });
            scene1.addAction(1, DialogueSpriteAction.switchFrame, progress, new int[] { 1 });
            scene1.addPrompt(jumpBoth, true, progress);
            scene1.addPrompt(moveLeftMC2, true, progress);
            scene1.addPrompt(stopMC2, true, progress);
            scene1.addBlock(sceneBlock);
            scene1.addCameraMove(new Vector2(400, 0), progress);
            progress++;

            sceneBlock = new DialogueBlock("Empress", "Hopefully this one will have an idea of what's going on.", Color.White);
            scene1.addAction(1, DialogueSpriteAction.leaveDown, progress, new int[] { 800 });
            scene1.addAction(2, DialogueSpriteAction.switchFrame, progress, new int[] { 3 });
            scene1.addBlock(sceneBlock);
            scene1.addCameraMove(new Vector2(-300, 0), progress);
            progress++;

            sceneBlock = new DialogueBlock("Fortune", "...", Color.White);
            scene1.addAction(2, DialogueSpriteAction.leaveRight, progress, new int[] { 800 });
            scene1.addAction(0, DialogueSpriteAction.switchFrame, progress, new int[] { 3 });
            scene1.addPrompt(moveLeftEmpress2, true, progress);
            scene1.addPrompt(stopEmpress2, true, progress);
            scene1.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("", "Use the arrow keys to move and the A button to jump.", Color.White);
            scene1.addAction(0, DialogueSpriteAction.leaveLeft, progress, new int[] { 800 });
            scene1.addBlock(sceneBlock);
            progress++;

            ChatPrompt scene1prompt = new ChatPrompt(game, 22, 31, scene1, this,true,false);
            scene1prompt.Activated = true;

            prompts.Add(scene1prompt);
        }
        private void setScene2()
        {
            CharPrompt moveLeft = new CharPrompt(game, 7, 31, 6, 1, CharAction.moveLeft, false);
            moveLeft.addCharacter(Characters[0]);
            moveLeft.addCharacter(Characters[2]);
            CharPrompt moveLeftMC = new CharPrompt(game, 7, 31, 6, 1, CharAction.moveLeft, false);
            moveLeftMC.addCharacter(Characters[1]);
            prompts.Add(moveLeftMC);
            prompts.Add(moveLeft);

            CharPrompt stopMC = new CharPrompt(game, 4, 31, CharAction.stop, true);
            CharPrompt stopEmpress = new CharPrompt(game, 2, 31, CharAction.stop, true);
            CharPrompt stopPriestess = new CharPrompt(game, 3, 31, CharAction.stop, true);

            stopMC.addCharacter(characters[1]);
            stopEmpress.addCharacter(characters[0]);
            stopPriestess.addCharacter(characters[2]);

            prompts.Add(stopMC);
            prompts.Add(stopEmpress);
            prompts.Add(stopPriestess);


            //Scene
            ScenePlayer scene2 = new ScenePlayer(game, spriteBatch, this);

            DialogueSprite fortune = new DialogueSprite(game, spriteBatch, "Fortune", 220, 2);
            DialogueSprite empress = new DialogueSprite(game, spriteBatch, "Empress", 220, 2);
            DialogueSprite mc = new DialogueSprite(game, spriteBatch, "MC", 220, 0);
            DialogueSprite priestess = new DialogueSprite(game, spriteBatch, "Priestess", 220, 0);
            priestess.Flip = true;

            scene2.addSprite(fortune);
            scene2.addSprite(empress);
            scene2.addSprite(mc);
            scene2.addSprite(priestess);


            //Scene parts
            int progress = 0;
            DialogueBlock sceneBlock = new DialogueBlock("Fortune", "Hey you! Do you have any idea what's going on?", Color.White);
            scene2.addAction(0, DialogueSpriteAction.enterRight, progress, null);
            scene2.addAction(3, DialogueSpriteAction.enterLeft, progress, null);
            scene2.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Priestess", "Uhm...I was supposed to prepare for the morning ceremony-wait...Where am I?", Color.White);
            //scene2.addAction(0, DialogueSpriteAction.moveRight, progress, new int[] { 100, 400 });
            scene2.addAction(3, DialogueSpriteAction.switchFrame, progress, new int[] { 2 });
            scene2.addBlock(sceneBlock);
            progress++;


            sceneBlock = new DialogueBlock("Empress", "No luck with this one either I suppose.", Color.White);
            scene2.addAction(1, DialogueSpriteAction.enterRight, progress, new int[] { 200, 100 });
            scene2.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("MC", "...", Color.White);
            scene2.addAction(2, DialogueSpriteAction.enterCenter, progress, new int[] { 200, 120,1 });
            scene2.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Fortune", "So nobody here has any idea what's going on?", Color.White);
            scene2.addAction(1, DialogueSpriteAction.moveRight, progress, new int[] { 200, 500 });
            scene2.addAction(0, DialogueSpriteAction.moveLeft, progress, new int[] { 100, 300 });
            scene2.addAction(1, DialogueSpriteAction.switchFrame, progress, new int[] { 0 });
            scene2.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("MC", "Uhh...I've just lived in a farm for most of my life.", Color.White);
            scene2.addAction(2, DialogueSpriteAction.switchFrame, progress, new int[] { 1 });
            scene2.addAction(2, DialogueSpriteAction.moveRight, progress, new int[] { 100, 500 });
            scene2.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("MC", "I don't know how or why I'd end up in a place like this.", Color.White);
            scene2.addAction(2, DialogueSpriteAction.switchFrame, progress, new int[] { 0 });
            scene2.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Priestess", "I wouldn't really know either. I'm a priestess from the eastern guardian shrine.", Color.White);
            scene2.addAction(3, DialogueSpriteAction.switchFrame, progress, new int[] { 1 });
            scene2.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Priestess", "This place doesn't look like anywhere that would be close to there.", Color.White);
            scene2.addAction(3, DialogueSpriteAction.switchFrame, progress, new int[] { 0 });
            scene2.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Empress", "A Priestess?!", Color.White);
            scene2.addAction(1, DialogueSpriteAction.moveLeft, progress, new int[] { 200, 500 });
            scene2.addAction(0, DialogueSpriteAction.moveRight, progress, new int[] { 100, 300 });
            scene2.addAction(0, DialogueSpriteAction.switchFrame, progress, new int[] { 2 });
            scene2.addAction(1, DialogueSpriteAction.switchFrame, progress, new int[] { 2 });
            scene2.addAction(2, DialogueSpriteAction.switchFrame, progress, new int[] { 2 });
            scene2.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Priestess", "Well...a priestess in training more accurately.", Color.White);
            scene2.addAction(3, DialogueSpriteAction.switchFrame, progress, new int[] { 2 });
            scene2.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Fortune", "This isn't really getting anywhere.", Color.White);
            scene2.addAction(1, DialogueSpriteAction.moveRight, progress, new int[] { 200, 500 });
            scene2.addAction(0, DialogueSpriteAction.moveLeft, progress, new int[] { 100, 300 });
            scene2.addAction(0, DialogueSpriteAction.switchFrame, progress, new int[] { 2 });
            scene2.addAction(1, DialogueSpriteAction.switchFrame, progress, new int[] { 0 });
            scene2.addAction(2, DialogueSpriteAction.switchFrame, progress, new int[] { 0 });
            scene2.addAction(3, DialogueSpriteAction.switchFrame, progress, new int[] { 0 });
            scene2.openElevator(elevator, progress);
            scene2.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("MC", "The door!", Color.White);
            scene2.addAction(2, DialogueSpriteAction.switchFrame, progress, new int[] { 1 });
            scene2.addAction(2, DialogueSpriteAction.moveLeft, progress, new int[] { 600, 500 });
            scene2.addPrompt(moveLeftMC, true, progress);
            scene2.addPrompt(stopMC, true, progress);
            scene2.addCameraMove(new Vector2(200, 0), progress);
            scene2.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Empress", "Hey wait!", Color.White);
            scene2.addAction(1, DialogueSpriteAction.switchFrame, progress, new int[] { 1 });
            scene2.addAction(3, DialogueSpriteAction.switchFrame, progress, new int[] { 1 });
            scene2.addAction(1, DialogueSpriteAction.moveLeft, progress, new int[] { 900, 600 });
            scene2.addAction(3, DialogueSpriteAction.moveLeft, progress, new int[] { 600, 100 });
            scene2.addPrompt(moveLeft, true, progress);
            scene2.addPrompt(stopEmpress, true, progress);
            scene2.addPrompt(stopPriestess, true, progress);
            scene2.addCameraMove(new Vector2(-200, 0), progress);
            scene2.addBlock(sceneBlock);
            progress++;



            ChatPrompt scene2prompt = new ChatPrompt(game, 6, 31, 4, 6, scene2, this, false,true);
            scene2prompt.Activated = true;

            prompts.Add(scene2prompt);
        }
        private void setScene3()
        {
            CharPrompt moveRight = new CharPrompt(game, 2, 16, 3, 1, CharAction.moveRight, false);
            moveRight.addCharacter(Characters[0]);
            moveRight.addCharacter(Characters[1]);
            moveRight.addCharacter(Characters[2]);
            prompts.Add(moveRight);

            CharPrompt stopMC = new CharPrompt(game, 12, 16, CharAction.stop, true);
            CharPrompt stopEmpress = new CharPrompt(game, 11, 16, CharAction.stop, true);
            CharPrompt stopPriestess = new CharPrompt(game, 10, 16, CharAction.stop, true);

            stopMC.addCharacter(characters[1]);
            stopEmpress.addCharacter(characters[0]);
            stopPriestess.addCharacter(characters[2]);

            prompts.Add(stopMC);
            prompts.Add(stopEmpress);
            prompts.Add(stopPriestess);

            MainPrompt moveRightFortune = new MainPrompt(game, 2, 16, 4, 1,this, CharAction.moveRight, true);
            prompts.Add(moveRightFortune);
            MainPrompt stopFortune = new MainPrompt(game, 13, 16, this, CharAction.stop, true);
            prompts.Add(stopFortune);
            MainPrompt tapLeftFortune = new MainPrompt(game, 13, 16, this, CharAction.tapLeft, true);
            prompts.Add(tapLeftFortune);


            //Scene
            ScenePlayer scene3 = new ScenePlayer(game, spriteBatch, this);

            DialogueSprite fortune = new DialogueSprite(game, spriteBatch, "Fortune", 220, 0);
            DialogueSprite empress = new DialogueSprite(game, spriteBatch, "Empress", 220, 0);
            DialogueSprite mc = new DialogueSprite(game, spriteBatch, "MC", 220, 0);
            DialogueSprite priestess = new DialogueSprite(game, spriteBatch, "Priestess", 220, 0);
            priestess.Flip = true;

            scene3.addSprite(fortune);
            scene3.addSprite(mc);
            scene3.addSprite(empress);
            scene3.addSprite(priestess);


            //Scene parts
            int progress = 0;
            DialogueBlock sceneBlock = new DialogueBlock("", "Elevator scene.", Color.White);
            scene3.addAction(0, DialogueSpriteAction.enterRight, progress, null);
            scene3.addCameraMove(new Vector2(0, -200), progress);
            scene3.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("", "Derp", Color.White);
            scene3.addAction(2, DialogueSpriteAction.enterLeft, progress, null);
            scene3.addCameraMove(new Vector2(-200, 0), progress);
            scene3.addBlock(sceneBlock);
            scene3.addPrompt(moveRight, true, progress);
            scene3.addPrompt(stopMC, true, progress);
            scene3.addPrompt(stopEmpress, true, progress);
            scene3.addPrompt(stopPriestess, true, progress);
            scene3.addPrompt(moveRightFortune, true, progress);
            scene3.addPrompt(stopFortune, true, progress);
            progress++;

            sceneBlock = new DialogueBlock("", "lakjdlasjlasklsad", Color.White);
            scene3.addPrompt(tapLeftFortune, true, progress);
            setScene3b();
            scene3.addPrompt(scene3bPrompt, true, progress);
            scene3.addPrompt(moveRight, false, progress);
            scene3.addBlock(sceneBlock);
            progress++;


            ChatPrompt scene3prompt = new ChatPrompt(game, 2, 16, 4, 1, scene3, this, false,true);
            scene3prompt.Activated = true;

            prompts.Add(scene3prompt);
        }
        private ChatPrompt scene3bPrompt;
        private void setScene3b()
        {
            MainPrompt moveRightFortune = new MainPrompt(game, 2, 16, 4, 1, this, CharAction.moveRight, true);
            prompts.Add(moveRightFortune);
            MainPrompt stopFortune = new MainPrompt(game, 13, 16, this, CharAction.stop, true);
            prompts.Add(stopFortune);

            //Scene 3.5
            ScenePlayer scene3b = new ScenePlayer(game, spriteBatch, this);


            DialogueSprite fortuneb = new DialogueSprite(game, spriteBatch, "Fortune", 220, 0);
            DialogueSprite empressb = new DialogueSprite(game, spriteBatch, "Empress", 220, 0);
            empressb.Flip = true;
            scene3b.addSprite(fortuneb);
            scene3b.addSprite(empressb);


            //Scene parts
            int progressb = 0;
            DialogueBlock sceneBlockb = new DialogueBlock("Empress", "Hey, where are you going? You need to check that door over there!", Color.White);
            scene3b.addAction(1, DialogueSpriteAction.enterRight, progressb, null);
            scene3b.addAction(1, DialogueSpriteAction.flipFalse, progressb, null);
            scene3b.addBlock(sceneBlockb);
            progressb++;

            sceneBlockb = new DialogueBlock("Fortune", "Oh, right.", Color.White);
            scene3b.addAction(0, DialogueSpriteAction.enterLeft, progressb, null);
            scene3b.addAction(0, DialogueSpriteAction.flipTrue, progressb, null);
            scene3b.addBlock(sceneBlockb);
            scene3b.addPrompt(moveRightFortune, true, progressb);
            scene3b.addPrompt(stopFortune, true, progressb);
            progressb++;

            scene3bPrompt = new ChatPrompt(game, 2, 16, 4, 1, scene3b, this, false, false);

            doorScene.addPrompt(scene3bPrompt, false, 1);
            
            prompts.Add(scene3bPrompt);
        }
        private void setScene4()
        {
            CharPrompt moveLeft = new CharPrompt(game, 7, 16, 6, 1, CharAction.moveLeft, false);
            moveLeft.addCharacter(Characters[0]);
            moveLeft.addCharacter(Characters[1]);
            moveLeft.addCharacter(Characters[2]);
            prompts.Add(moveLeft);

            CharPrompt stopMC = new CharPrompt(game, 4, 16, CharAction.stop, true);
            CharPrompt stopEmpress = new CharPrompt(game, 2, 16, CharAction.stop, true);
            CharPrompt stopPriestess = new CharPrompt(game, 3, 16, CharAction.stop, true);

            stopMC.addCharacter(characters[1]);
            stopEmpress.addCharacter(characters[0]);
            stopPriestess.addCharacter(characters[2]);

            prompts.Add(stopMC);
            prompts.Add(stopEmpress);
            prompts.Add(stopPriestess);

            //Scene
            ScenePlayer scene4 = new ScenePlayer(game, spriteBatch, this);

            DialogueSprite fortune = new DialogueSprite(game, spriteBatch, "Fortune", 220, 0);
            DialogueSprite empress = new DialogueSprite(game, spriteBatch, "Empress", 220, 0);
            DialogueSprite mc = new DialogueSprite(game, spriteBatch, "MC", 220, 0);
            DialogueSprite priestess = new DialogueSprite(game, spriteBatch, "Priestess", 220, 0);
            scene4.addSprite(fortune);
            scene4.addSprite(mc);
            scene4.addSprite(empress);
            scene4.addSprite(priestess);


            //Scene parts
            int progress = 0;
            DialogueBlock sceneBlock = new DialogueBlock("Fortune", "It's a no go, this door is locked too.", Color.White);
            scene4.addAction(0, DialogueSpriteAction.enterRight, progress, null);
            scene4.addAction(0, DialogueSpriteAction.flipFalse, progress, null);
            scene4.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Empress", "...What now?", Color.White);
            scene4.addAction(2, DialogueSpriteAction.enterLeft, progress, null);
            scene4.addAction(2, DialogueSpriteAction.flipTrue, progress, null);
            scene4.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Fortune", "When I jumped over the gap there looked like there's another floor below. Maybe the elevator will take us there.", Color.White);
            scene4.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Empress", "Might as well check I guess. If anything we could just throw you in the gap if nothing else works.", Color.White);
            scene4.addPrompt(moveLeft,true, progress);
            scene4.addPrompt(stopEmpress, true, progress);
            scene4.addPrompt(stopMC, true, progress);
            scene4.addPrompt(stopPriestess, true, progress);
            scene4.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("Fortune", "Hey!", Color.White);
            scene4.addBlock(sceneBlock);
            progress++;

            ChatPrompt scene4Prompt = new ChatPrompt(game, 2, 16, 10, 1, scene4, this,false, true);
            doorScene.addPrompt(scene4Prompt, true, 1);
            prompts.Add(scene4Prompt);
        }
        private void setScene5()
        {
            CharPrompt moveRight = new CharPrompt(game, 2, 1, 3, 1, CharAction.moveRight, false);
            moveRight.addCharacter(Characters[0]);
            moveRight.addCharacter(Characters[1]);
            moveRight.addCharacter(Characters[2]);
            prompts.Add(moveRight);

            CharPrompt stopMC = new CharPrompt(game, 12, 1, CharAction.stop, true);
            CharPrompt stopEmpress = new CharPrompt(game, 11, 1, CharAction.stop, true);
            CharPrompt stopPriestess = new CharPrompt(game, 10, 1, CharAction.stop, true);

            stopMC.addCharacter(characters[1]);
            stopEmpress.addCharacter(characters[0]);
            stopPriestess.addCharacter(characters[2]);

            prompts.Add(stopMC);
            prompts.Add(stopEmpress);
            prompts.Add(stopPriestess);

            MainPrompt moveRightFortune = new MainPrompt(game, 2, 1, 4, 1, this, CharAction.moveRight, true);
            prompts.Add(moveRightFortune);
            MainPrompt stopFortune = new MainPrompt(game, 13, 1, this, CharAction.stop, true);
            prompts.Add(stopFortune);
            MainPrompt tapLeftFortune = new MainPrompt(game, 13, 1, this, CharAction.tapLeft, true);
            prompts.Add(tapLeftFortune);


            //Scene
            ScenePlayer scene5 = new ScenePlayer(game, spriteBatch, this);

            DialogueSprite fortune = new DialogueSprite(game, spriteBatch, "Fortune", 220, 0);
            DialogueSprite empress = new DialogueSprite(game, spriteBatch, "Empress", 220, 0);
            DialogueSprite mc = new DialogueSprite(game, spriteBatch, "MC", 220, 0);
            DialogueSprite priestess = new DialogueSprite(game, spriteBatch, "Priestess", 220, 0);
            priestess.Flip = true;

            scene5.addSprite(fortune);
            scene5.addSprite(mc);
            scene5.addSprite(empress);
            scene5.addSprite(priestess);


            //Scene parts
            int progress = 0;
            DialogueBlock sceneBlock = new DialogueBlock("", "ST0FF.", Color.White);
            scene5.addAction(0, DialogueSpriteAction.enterRight, progress, null);
            scene5.addCameraMove(new Vector2(0, -200), progress);
            scene5.addBlock(sceneBlock);
            progress++;

            sceneBlock = new DialogueBlock("", "Derp", Color.White);
            scene5.addAction(2, DialogueSpriteAction.enterLeft, progress, null);
            scene5.addCameraMove(new Vector2(-200, 0), progress);
            scene5.addBlock(sceneBlock);
            scene5.addPrompt(moveRight, true, progress);
            scene5.addPrompt(stopMC, true, progress);
            scene5.addPrompt(stopEmpress, true, progress);
            scene5.addPrompt(stopPriestess, true, progress);
            scene5.addPrompt(moveRightFortune, true, progress);
            scene5.addPrompt(stopFortune, true, progress);
            progress++;

            sceneBlock = new DialogueBlock("", "lakjdlasjlasklsad", Color.White);
            scene5.addPrompt(tapLeftFortune, true, progress);
            setScene5b();
            scene5.addPrompt(scene5bPrompt, true, progress);
            scene5.addPrompt(moveRight, false, progress);
            scene5.openElevator(elevator, progress);
            scene5.addBlock(sceneBlock);
            progress++;


            ChatPrompt scene5prompt = new ChatPrompt(game, 2, 1, 4, 1, scene5, this, false, true);
            scene5prompt.Activated = true;

            prompts.Add(scene5prompt);
        }
        private ChatPrompt scene5bPrompt;
        private void setScene5b()
        {
            MainPrompt moveRightFortune = new MainPrompt(game, 2, 1, 4, 1, this, CharAction.moveRight, true);
            prompts.Add(moveRightFortune);
            MainPrompt stopFortune = new MainPrompt(game, 13, 1, this, CharAction.stop, true);
            prompts.Add(stopFortune);

            //Scene 5.5
            ScenePlayer scene5b = new ScenePlayer(game, spriteBatch, this);


            DialogueSprite fortuneb = new DialogueSprite(game, spriteBatch, "Fortune", 220, 0);
            DialogueSprite empressb = new DialogueSprite(game, spriteBatch, "Empress", 220, 0);
            empressb.Flip = true;
            scene5b.addSprite(fortuneb);
            scene5b.addSprite(empressb);


            //Scene parts
            int progressb = 0;
            DialogueBlock sceneBlockb = new DialogueBlock("Empress", "Hey, where are you going? You need to check that door over there!", Color.White);
            scene5b.addAction(1, DialogueSpriteAction.enterRight, progressb, null);
            scene5b.addAction(1, DialogueSpriteAction.flipFalse, progressb, null);
            scene5b.addBlock(sceneBlockb);
            progressb++;

            sceneBlockb = new DialogueBlock("Fortune", "Oh, right.", Color.White);
            scene5b.addAction(0, DialogueSpriteAction.enterLeft, progressb, null);
            scene5b.addAction(0, DialogueSpriteAction.flipTrue, progressb, null);
            scene5b.addBlock(sceneBlockb);
            scene5b.addPrompt(moveRightFortune, true, progressb);
            scene5b.addPrompt(stopFortune, true, progressb);
            progressb++;

            scene5bPrompt = new ChatPrompt(game, 2, 1, 4, 1, scene5b, this, false, false);

            prompts.Add(scene5bPrompt);
        }

        public override void Initialize()
        {
            base.Initialize();
            this.Player.StageOffset = new Vector2(Player.StageOffset.X - 100, Player.StageOffset.Y);
        }
    }
}
