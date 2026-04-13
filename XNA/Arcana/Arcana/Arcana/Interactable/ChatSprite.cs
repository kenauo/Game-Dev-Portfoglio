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
    class ChatSprite : InteractableBase
    {
        private ScenePlayer scene;

        public ChatSprite(Game game, SpriteBatch spriteBatch, Stage levelStage, int xGrid, int yGrid, String sprite, int blockHeight)
            :base(game,spriteBatch,levelStage, xGrid,yGrid)
        {
            this.sprite = game.Content.Load<Texture2D>("Interactable\\" + sprite);
            this.blockHeight = blockHeight;
            this.scene = new ScenePlayer(game, spriteBatch);
        }

        public override void interact()
        {
            this.Finished = false;
            scene.start();
            game.Components.Add(scene);
        }
        public override void Update(GameTime gameTime)
        {
            if (scene.Finished)
            {
                this.Finished = true;
                game.Components.Remove(scene);
            }
        }

        public ScenePlayer Scene
        {
            get { return scene; }
            set { scene = value; }
        }
    }
}
