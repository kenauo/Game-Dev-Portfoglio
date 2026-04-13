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

namespace Arcana.Engine
{
    class PlanTarget
    {
        private Game game;
        private SpriteBatch spriteBatch;

        public Texture2D icon;
        public Vector2 location;
        public PlanTarget Up = null,Down = null,Right = null,Left = null;
        public bool isRelay = false, arcade = false;

        //interact info
        public LevelBase level;
        private DialogueBlock message;
        public DialogueBox chatBox;

        public PlanTarget(Game game, SpriteBatch spriteBatch,Texture2D icon, Vector2 location)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.icon = icon;
            this.location = location;
        }

        public void setTopTarget(PlanTarget target)
        {
            Up = target;
        }
        public void setBottomTarget(PlanTarget target)
        {
            Down = target;
        }
        public void setRightTarget(PlanTarget target)
        {
            Right = target;
        }
        public void setLeftTarget(PlanTarget target)
        {
            Left = target;
        }

        public void setRelay()
        {
            this.isRelay = true;
        }
        public void setLevel(LevelBase level)
        {
            this.level = level;
        }
        public void setMessage(DialogueBlock message)
        {
            this.message = message;
        }
        public void startArcade()
        {
            arcade = true;
        }
        public void interact()
        {
            if (arcade)
            {
                game.Components.Add(new ArcadeMode(game, spriteBatch));
            }
            else if (level != null)
            {
                game.Components.Add(level);
            }
            else if(message != null)
            {
                chatBox = new DialogueBox(game, spriteBatch);
                chatBox.addText(message.TextName, message.AddText, message.TextColor);
                for (int i = 0; i < message.AddLines.Count; i++)
                {
                    chatBox.addLine(message.AddLines[i], message.LineColors[i]);
                }
                chatBox.start();
                game.Components.Add(chatBox);
            }
        }
    }
}
