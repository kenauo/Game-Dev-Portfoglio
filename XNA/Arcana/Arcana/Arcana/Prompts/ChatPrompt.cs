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
    class ChatPrompt : PromptBase
    {
        private ScenePlayer scene;
        private LevelBase level;
        private bool started = false;
        private bool cameraFollow = false;

        public ChatPrompt(Game game, int xGrid, int yGrid, ScenePlayer scene, LevelBase level, bool disable, bool cameraFollow)
            : base(game, xGrid, yGrid,disable)
        {
            this.level = level;
            this.scene = scene;
            this.cameraFollow = cameraFollow;
        }

        public ChatPrompt(Game game, int xGrid, int yGrid, int xSize, int ySize, ScenePlayer scene, LevelBase level, bool disable , bool cameraFollow)
            : base(game, xGrid, yGrid, xSize, xSize, disable)
        {
            this.level = level;
            this.scene = scene;
            this.cameraFollow = cameraFollow;
        }

        private void prompt()
        {
            this.Finished = false;
            level.setControls(false);
            scene.start();
            level.Player.cameraFollow = cameraFollow;
            game.Components.Add(scene);
        }

        public override void Update(GameTime gameTime)
        {
            if (Activated && !started && level.Player.HitBox.Intersects(this.promptRec))
            {
                prompt();
                started = true;
            }

            if (!Finished && scene.Finished)
            {
                this.Finished = true;
                game.Components.Remove(scene);
                level.setControls(true);
                started = false;
                level.Player.cameraFollow = true;
                if (disable)
                {
                    Activated = false;
                }
            }
        }
    }
}
