using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Net;
using Microsoft.Xna.Framework.Storage;

namespace DistortionProject.Scenes
{
    class Story : Layers.DialogBox
    {
        Layers.ChooseName chooseName;
        Layers.Transition transition;

        Layers.Background DormEntrance;
        Layers.Background DormLounge;
        Layers.Background DormRoom;
        Layers.Background DormRoomDoor;
        Layers.Background Shrine;
        Layers.Background TrainStation;

        Layers.DialogSprite Protagonist;
        Layers.DialogSprite Supervisor;
        Layers.DialogSprite Takao;

        int progress = 0;
        int currentScene = 0;
        Game game;
        SpriteBatch spriteBatch;
        public bool sceneComplete = false;

        public Story(Game game,SpriteBatch spriteBatch,Data data)
            : base(game,spriteBatch,data)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.DrawOrder = 3;


            DormEntrance = new Layers.Background(game, spriteBatch, game.Content.Load<Texture2D>("BG\\DormEntrance"));
            DormLounge = new Layers.Background(game, spriteBatch, game.Content.Load<Texture2D>("BG\\DormLounge"));
            DormRoom = new Layers.Background(game, spriteBatch, game.Content.Load<Texture2D>("BG\\DormRoom"));
            DormRoomDoor = new Layers.Background(game, spriteBatch, game.Content.Load<Texture2D>("BG\\DormRoomDoor"));
            Shrine = new Layers.Background(game, spriteBatch, game.Content.Load<Texture2D>("BG\\Shrine"));
            TrainStation = new Layers.Background(game, spriteBatch, game.Content.Load<Texture2D>("BG\\TrainStation"));
            Protagonist = new Layers.DialogSprite(game, spriteBatch, game.Content.Load<Texture2D>("Character\\Protagonist"));
            Supervisor = new Layers.DialogSprite(game, spriteBatch, game.Content.Load<Texture2D>("Character\\Supervisor"));
            Takao = new Layers.DialogSprite(game, spriteBatch, game.Content.Load<Texture2D>("Character\\Takao"));
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (finished)
            {
                progress++;
                start = false;
                finished = false;
                reset();
                loadStoryScene(currentScene);
            }

            if (chooseName != null && chooseName.finished)
            {
                chooseName = null;
                progress++;
                start = false;
                finished = false;
                reset();
                loadStoryScene(currentScene);
            }

            if (transition != null && transition.finished)
            {
                transition = null;
                progress++;
                start = false;
                finished = false;
                reset();
                AllowControls = true;
                this.Visible = true;
                loadStoryScene(currentScene);
            }
        }
        public void loadStoryScene(int Scene)
        {
            currentScene = Scene;
            switch (Scene)
            {
                case 0:
                    {
                        Day1();
                        break;
                    }
                case 1:
                    {
                        break;
                    }
                case 2:
                    {
                        break;
                    }
                case 3:
                    {

                        break;
                    }
                case 4:
                    {

                        break;
                    }
                default:
                    {
                        break;
                    }
            }           
        }

        public void makeTransition(DrawableGameComponent remove, DrawableGameComponent add)
        {
            transition = new Layers.Transition(game, spriteBatch, remove, add);
            AllowControls = false;
            this.Visible = false;
        }
        public void Day1()
        {
            switch (progress)
            {
                case 0:
                    {
                        game.Components.Add(TrainStation);
                        game.Components.Add(Protagonist);
                        name = "";
                        text = ">You arrived late...";
                        splitText();
                        break;
                    }
                case 1:
                    {
                        text = ">It's around 10PM and you still have to get to the dorm...";
                        splitText();
                        break;
                    }
                case 2:
                    {
                        makeTransition(TrainStation, Shrine);
                        break;
                    }
                case 3:
                    {
                        Protagonist.enter(Layers.DialogSpritePosition.Center);
                        text = ".....";
                        splitText();
                        break;
                    }
                case 4:
                    {
                        game.Components.Remove(Protagonist);
                        text = ">On your way to the dorm you pass by a shrine.";
                        splitText();
                        break;
                    }
                case 5:
                    {
                        text = ".....?";
                        splitText();
                        break;
                    }
                case 6:
                    {
                        text = ">Something about the shrine's atmosphere seems odd.";
                        splitText();
                        break;
                    }
                case 7:
                    {
                        text = ">It would be best to hurry to the dorm.";
                        splitText();
                        break;
                    }
                case 8:
                    {
                        makeTransition(Shrine, DormEntrance);
                        break;
                    }
                case 9:
                    {
                        text = ">Togami High School, Toriyama Dorm...";
                        splitText();
                        break;
                    }
                case 10:
                    {
                        text = ">You finally made it to the location marked on your map...";
                        splitText();
                        break;
                    }
                case 11:
                    {
                        game.Components.Add(Takao);
                        Takao.enter(Layers.DialogSpritePosition.Center);
                        text = ">Somebody seems to be waiting outside...";
                        splitText();
                        break;
                    }
                case 12:
                    {
                        name = "Unknown Girl";
                        text = "Ah, you must be the transfer student! I thought you weren't coming!";
                        splitText();
                        break;
                    }
                case 13:
                    {
                        name = "";
                        text = ">The girl grabs your hand and drags you in the dorm...";
                        splitText();
                        break;
                    }
                case 14:
                    {
                        name = "Unknown Girl";
                        text = "Come on, the supervisor is waiting!";
                        splitText();
                        break;
                    }
                case 15:
                    {
                        makeTransition(DormEntrance, DormLounge);
                        Takao.Visible = false;
                        break;
                    }
                case 16:
                    {
                        Takao.enter(Layers.DialogSpritePosition.Left);
                        text = "Hey <supervisor's name>, the transfer student arrived.";
                        splitText();
                        break;
                    }
                case 17:
                    {
                        game.Components.Add(Supervisor);
                        Supervisor.enter(Layers.DialogSpritePosition.Right);
                        name = "Supervisor";
                        text = "Ah, you're finally here. I thought you weren't coming.";
                        splitText();
                        break;
                    }
                case 18:
                    {
                        text = "Welcome, my name is <supervisor's name>. I'm the <job position> and also this dorm's supervisor.";
                        splitText();
                        break;
                    }
                case 19:
                    {
                        Takao.enter(Layers.DialogSpritePosition.Center);
                        name = "Unknown Girl";
                        text = "Ah right, I forgot to introduce myself. I'm Takao Kazehaya, nice to meet you!";
                        string[] option = {"\"Nice to meet you.\"", "\"This is a co-ed dorm?\""};
                        makeSelection(option);
                        splitText();
                        break;
                    }
                case 20:
                    {
                        Takao.enter(Layers.DialogSpritePosition.Left);
                        Supervisor.enter(Layers.DialogSpritePosition.Center);
                        name = "Supervisor";
                        switch (choice)
                        {
                            case 0:
                                {
                                    progress += 2;
                                    loadStoryScene(0);
                                    break;
                                }
                            case 1:
                                {
                                    text = "Yes. This dorm is usually used for when the other ones are full however there are times when students request to be placed here.";
                                    splitText();
                                    break;
                                }
                            default:
                                break;
                        }
                        break;
                    }
                case 21:
                    {
                        text = "In your case the other dorms where already full when you applied.";
                        splitText();
                        break;
                    }
                case 22:
                    {
                        text = "Before I forget, could you sign this paper? It's just a formality to register you as a resident of this dorm.";
                        splitText();
                        break;
                    }
                case 23:
                    {
                        Takao.Visible = false;
                        Supervisor.Visible = false;
                        chooseName = new Layers.ChooseName(game, spriteBatch, data);
                        makeTransition(DormLounge, chooseName);
                        break;
                    }
                case 24:
                    {
                        AllowControls = false;
                        this.Visible = false;
                        break;
                    }
                case 25:
                    {
                        makeTransition(chooseName, DormLounge);
                        break;
                    }
                case 26:
                    {
                        this.Visible = true;
                        DormLounge.Visible = true;
                        Takao.Visible = true;
                        Supervisor.Visible = true;
                        AllowControls = true;
                        text = "Ok, everything seems to be in order. Well anyway, since school starts tomorrow and it's already this late let's stop here for now.";
                        splitText();
                        break;
                    }
                case 27:
                    {
                        text = "Your room is on the second floor at the end of the hall. Your things should already be there.";
                        splitText();
                        break;
                    }
                case 28:
                    {
                        name = "Takao";
                        text = "I'll show you the way. Follow me.";
                        splitText();
                        break;
                    }
                case 29:
                    {
                        makeTransition(DormLounge, DormRoomDoor);
                        Takao.Visible = false;
                        game.Components.Remove(Supervisor);
                        break;
                    }
                case 30:
                    {
                        name = "";
                        text = "Dormitory, 2nd floor hallway, at the furthest door...";
                        splitText();
                        break;
                    }
                case 31:
                    {
                        Takao.enter(Layers.DialogSpritePosition.Center);
                        name = "Takao";
                        text = "This is it. This place isn't so big so you shouldn't get lost.";
                        splitText();
                        break;
                    }
                case 32:
                    {
                        text = "So, any questions?";
                        string[] option = { "\"What's up with that weird shrine?\"", "\"Are there any other people in the dorm?\"" };
                        makeSelection(option);
                        splitText();
                        break;
                    }
                case 33:
                    {
                        switch (choice)
                        {
                            case 0:
                                {
                                    text = "Weird shrine? Ah, the small one? Nobody really knows about the origin of that place or what god it worshipped. ";
                                    splitText();
                                    break;
                                }
                            case 1:
                                {
                                    text = "Well there is <Beanie guy> but you probably won't see him much. Even if you do he doesn't like to talk much.";
                                    splitText();
                                    progress += 1;
                                    break;
                                }
                            default:
                                break;
                        }
                        break;
                    }
                case 34:
                    {
                        text = "The <other shrine> is where people hold festivals and stuff so that one is pretty much abandoned.";
                        splitText();
                        break;
                    }
                case 35:
                    {
                        text = "Well anyway, I don't want to be sleepy for the opening ceremony so if you have any other questions save them for later.";
                        splitText();
                        break;
                    }
                case 36:
                    {
                        text = "Good night!";
                        splitText();
                        break;
                    }
                case 37:
                    {
                        game.Components.Remove(Takao);
                        name = "";
                        text = "Takao goes off to her room...";
                        splitText();
                        break;
                    }
                case 38:
                    {
                        text = "You enter your assigned room...";
                        splitText();
                        break;
                    }
                case 39:
                    {
                        //load room
                        break;
                    }
                default:
                    {
                        break;
                    }
            }   
        }
    }
}
