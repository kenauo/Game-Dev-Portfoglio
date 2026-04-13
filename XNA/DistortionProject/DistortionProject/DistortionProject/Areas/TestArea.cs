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


namespace DistortionProject.Areas
{
    class TestArea : Layers.Area
    {
        Scenes.Story scene;

        public TestArea(Game game, SpriteBatch spriteBatch,Data data, Texture2D background)
            : base(game,spriteBatch,data,background)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;

            AddIcons();
        }

        public void AddIcons()
        {
            Layers.SelectIcon Cirno = new Layers.SelectIcon(game, spriteBatch, game.Content.Load<Texture2D>("Cirno"), game.Content.Load<Texture2D>("TestIcon"), Color.Orange, new Vector2(200, 200));
            Layers.SelectIcon Empty = new Layers.SelectIcon(game, spriteBatch, null, game.Content.Load<Texture2D>("TestIcon"), Color.Blue, new Vector2(620, 200));

            Layers.SelectIcon Dungeon = new Layers.SelectIcon(game, spriteBatch, null, game.Content.Load<Texture2D>("TestIcon"), Color.Green, new Vector2(400, 200));
            icons.Add(Cirno);
            icons.Add(Empty);
            icons.Add(Dungeon);

            for (int i = 0; i < icons.Count; i++)
            {
                game.Components.Add(icons[i]);
            }
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (scene != null && scene.sceneComplete)
            {
                allowControls = true;
                scene = null;
            }
        }

        public override void SelectOption()
        {
            base.SelectOption();
            scene = new Scenes.Story(game, spriteBatch,data);

            switch (selectedIndex)
            {
                case 0:
                    {
                        scene.loadStoryScene(1);
                        game.Components.Add(scene);
                        break;
                    }
                case 1:
                    {
                        scene.loadStoryScene(2);
                        game.Components.Add(scene);
                        break;
                    }
                case 2:
                    {
                        for (int i = 0; i < icons.Count; i++)
                        {
                            game.Components.Remove(icons[i]);
                        }
                        game.Components.Remove(this);
                        Layers.Map Floor1 = new Layers.Map(game, spriteBatch);
                        game.Components.Add(Floor1);
                        break;
                    }
                default:
                    break;
            }
        }
    }
}
