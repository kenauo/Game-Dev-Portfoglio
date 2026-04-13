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
using Arcana.Dialogue;

namespace Arcana.Interactable
{
    class Door : InteractableBase
    {
        public PlanBase plan;
        private LevelBase level;
        private DialogueBlock message;
        private ScenePlayer scene;
        public DialogueBox chatBox;

        public Door(Game game, SpriteBatch spriteBatch,Stage levelStage, int xGrid, int yGrid)
            :base(game,spriteBatch, levelStage, xGrid,yGrid)
        {
            this.sprite = game.Content.Load<Texture2D>("Interactable\\Door");
            this.blockHeight = 3;
        }

        public void setPlan(PlanBase plan, LevelBase level)
        {
            this.plan = plan;
            this.level = level;
        }
        public void setMessage(DialogueBlock message)
        {
            this.message = message;
        }
        public void setScene(ScenePlayer scene, LevelBase level)
        {
            this.scene = scene;
            this.level = level;
        }

        public override void interact()
        {
            this.Finished = false;
            if (plan != null)
            {
                game.Components.Remove(level);
                level.Dispose();
                game.Components.Add(plan);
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
            else if(scene != null)
            {
                this.Finished = false;
                level.setControls(false);
                scene.start();
                game.Components.Add(scene);
            }
        }

        public override void Update(GameTime gameTime)
        {
            if (chatBox != null && chatBox.Finished)
            {
                this.Finished = true;
                game.Components.Remove(chatBox);
            }

            if (scene != null && !Finished && scene.Finished)
            {
                this.Finished = true;
                game.Components.Remove(scene);
            }
        }
    }
}
