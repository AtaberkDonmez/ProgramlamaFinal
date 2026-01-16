using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Audio;

namespace final;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    Texture2D playerTexture;

    Texture2D backgroundTexture;

    Texture2D advancedTexture, bulletTexture;
    Texture2D pixel;


    bool isUpgraded = false;

    bool hasMooBomb = false;

    bool isMooSequenceActive = false;
    float mooDelayTimer = 0f;


    bool isGhost = false;
    float ghostTimer = 0f;


    float shakeTimer = 0f;
    Matrix screenTransform = Matrix.Identity;
    bool isChoosingUpgrade = false;


    bool isInvincible = false;
    float invincibilityTimer = 0f;

    bool isChoosingCowReward = false;


    bool isTiny = false;
    float tinyTimer = 0f;


    bool canShoot = false;
    float shootTimer = 0f;
    float fireRate = 0.2f;
    float fireCooldown = 0f;
    List<Vector2> bullets = new List<Vector2>();

    Texture2D cowTexture, astronautTexture;
    List<Collectible> collectibles = new List<Collectible>();

    int cowCount = 0;
    int astronautCount = 0;

    float spawnTimer = 0f;

    float scoreTimer = 0f;
    float asteroidSpawnTimer = 0f;

    bool isMagnet = false;
    float magnetTimer = 0f;
    Vector2 playerPosition;
    Vector2 playerVelocity;




    float bgPos = 0;


    Texture2D obstacleTexture;
    List<Asteroid> asteroids = new List<Asteroid>();

    int score = 0;

    bool gameOver = false;

    SpriteFont gameFont;


    Random random = new Random();

    Song gameMusic;

    SoundEffect laserSfx;
    SoundEffect collectSfx;
    SoundEffect explosionSfx;
    SoundEffect crashSfx;
    SoundEffect mooSfx;






    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {


        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);


        playerTexture = Content.Load<Texture2D>("ufo");


        playerPosition = new Vector2(100, 100);


        obstacleTexture = Content.Load<Texture2D>("asteroid");


        gameFont = Content.Load<SpriteFont>("Score");

        backgroundTexture = Content.Load<Texture2D>("space");

        cowTexture = Content.Load<Texture2D>("cow");

        astronautTexture = Content.Load<Texture2D>("astronaut");

        advancedTexture = Content.Load<Texture2D>("ufoupgrade");
        bulletTexture = Content.Load<Texture2D>("laserbullet");
        laserSfx = Content.Load<SoundEffect>("laser");
        collectSfx = Content.Load<SoundEffect>("collect");
        explosionSfx = Content.Load<SoundEffect>("explosion");
        crashSfx = Content.Load<SoundEffect>("crash");
        mooSfx = Content.Load<SoundEffect>("moo");


        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData(new[] { Color.White });

        gameMusic = Content.Load<Song>("music");

        MediaPlayer.Play(gameMusic);
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 0.5f;








    }

    protected override void Update(GameTime gameTime)
    {

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        if (gameOver)
        {

            MediaPlayer.Volume = MathHelper.Lerp(MediaPlayer.Volume, 0.0f, 0.05f);
        }
        else if (isChoosingUpgrade || isChoosingCowReward)
        {

            MediaPlayer.Volume = MathHelper.Lerp(MediaPlayer.Volume, 0.2f, 0.05f);
        }
        else
        {

            MediaPlayer.Volume = MathHelper.Lerp(MediaPlayer.Volume, 0.5f, 0.05f);
        }


        if (isChoosingCowReward)
        {
            var kstateSelect = Keyboard.GetState();
            if (kstateSelect.IsKeyDown(Keys.D1) || kstateSelect.IsKeyDown(Keys.NumPad1))
            {

                isTiny = true;
                tinyTimer = 20f;

                cowCount -= 5;
                isChoosingCowReward = false;


                isInvincible = true;
                invincibilityTimer = 1.0f;
            }
            else if (kstateSelect.IsKeyDown(Keys.D2) || kstateSelect.IsKeyDown(Keys.NumPad2))
            {

                hasMooBomb = true;

                cowCount -= 5;
                isChoosingCowReward = false;


                isInvincible = true;
                invincibilityTimer = 1.0f;
            }

            else if (isChoosingCowReward)
            {




                if (kstateSelect.IsKeyDown(Keys.D3) || kstateSelect.IsKeyDown(Keys.NumPad3))
                {
                    isMagnet = true;
                    magnetTimer = 20f;

                    cowCount -= 5;
                    isChoosingCowReward = false;

                    isInvincible = true; invincibilityTimer = 1.0f;
                }
            }


            return;
        }


        if (cowCount >= 5 && !isChoosingCowReward && !isChoosingUpgrade)
        {
            isChoosingCowReward = true;
        }








        if (isChoosingUpgrade)
        {
            var kstateSelect = Keyboard.GetState();
            if (kstateSelect.IsKeyDown(Keys.D1) || kstateSelect.IsKeyDown(Keys.NumPad1))
            {

                canShoot = true;
                shootTimer = 20f;
                astronautCount -= 10;
                isChoosingUpgrade = false;

                isInvincible = true;
                invincibilityTimer = 1.0f;
            }
            else if (kstateSelect.IsKeyDown(Keys.D2) || kstateSelect.IsKeyDown(Keys.NumPad2))
            {

                isUpgraded = true;
                astronautCount -= 10;
                isChoosingUpgrade = false;
                isInvincible = true;
                invincibilityTimer = 1.0f;
            }
            return;
        }


        if (astronautCount >= 10 && !isChoosingUpgrade && !canShoot && !isUpgraded)
        {
            isChoosingUpgrade = true;
        }


        if (hasMooBomb && Keyboard.GetState().IsKeyDown(Keys.M))
        {
            mooSfx.Play();

            hasMooBomb = false;

            isMooSequenceActive = true;

            mooDelayTimer = 1f;
        }

        if (isMooSequenceActive)
        {
            mooDelayTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (mooDelayTimer <= 0)
            {
                asteroids.Clear();
                score += 50;

                shakeTimer = 1f;

                isGhost = true;
                ghostTimer = 10f;

                isMooSequenceActive = false;
            }
        }







        if (isGhost)
        {
            ghostTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (ghostTimer <= 0) isGhost = false;
        }


        if (shakeTimer > 0)
        {
            shakeTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

            float offsetX = (float)(random.NextDouble() * 20 - 10);
            float offsetY = (float)(random.NextDouble() * 20 - 10);
            screenTransform = Matrix.CreateTranslation(offsetX, offsetY, 0);
        }
        else
        {
            screenTransform = Matrix.Identity;
        }


        if (canShoot)
        {
            shootTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (shootTimer <= 0) canShoot = false;

            fireCooldown -= (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (Keyboard.GetState().IsKeyDown(Keys.Space) && fireCooldown <= 0)
            {
                bullets.Add(new Vector2(playerPosition.X + 50, playerPosition.Y + 20));
                fireCooldown = fireRate;
                laserSfx.Play(0.6f, 0.0f, 0.0f);
            }
        }


        if (isTiny)
        {
            tinyTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (tinyTimer <= 0)
            {
                isTiny = false;
            }
        }


        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            Vector2 b = bullets[i];
            b.X += 10f;
            bullets[i] = b;
            if (b.X > 850) bullets.RemoveAt(i);
        }







        if (gameOver)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.R))
            {

                playerPosition = new Vector2(100, 100);
                playerVelocity = Vector2.Zero;
                score = 0;
                scoreTimer = 0;
                cowCount = 0;
                astronautCount = 0;
                bgPos = 0;
                spawnTimer = 0;
                asteroidSpawnTimer = 0;
                isMagnet = false;
                magnetTimer = 0f;


                collectibles.Clear();
                asteroids.Clear();
                bullets.Clear();


                isUpgraded = false;
                isChoosingUpgrade = false;
                isChoosingCowReward = false;

                canShoot = false;
                shootTimer = 0f;

                isTiny = false;
                tinyTimer = 0f;

                isInvincible = false;
                invincibilityTimer = 0f;

                hasMooBomb = false;
                isGhost = false;
                ghostTimer = 0f;
                shakeTimer = 0f;

                MediaPlayer.Volume = 0.5f;
                MediaPlayer.Play(gameMusic);


                gameOver = false;
            }
            return;
        }

        scoreTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (scoreTimer > 0.1f)
        {
            score++;
            scoreTimer = 0;
        }


        float difficultyMultiplier = 1f + (score / 1000f);

        if (isInvincible)
        {
            invincibilityTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (invincibilityTimer <= 0)
            {
                isInvincible = false;
            }
        }




        playerVelocity = Vector2.Zero;
        float moveSpeed = 5f;

        var kstate = Keyboard.GetState();


        if (kstate.IsKeyDown(Keys.W) || kstate.IsKeyDown(Keys.Up))
        {
            playerVelocity.Y = -moveSpeed;
        }


        if (kstate.IsKeyDown(Keys.S) || kstate.IsKeyDown(Keys.Down))
        {
            playerVelocity.Y = moveSpeed;
        }













        playerPosition += playerVelocity;



        if (playerPosition.Y < 0) playerPosition.Y = 0;
        if (playerPosition.Y > 430) playerPosition.Y = 430;


        if (playerPosition.X < 0) playerPosition.X = 0;
        if (playerPosition.X > 750) playerPosition.X = 750;




        if (playerPosition.Y > 400) { playerPosition.Y = 400; playerVelocity.Y = 0; }
        if (playerPosition.Y < 0) { playerPosition.Y = 0; playerVelocity.Y = 0; }





        float bgSpeed = 3f * difficultyMultiplier;
        bgPos -= bgSpeed;
        if (bgPos <= -800)
        {
            bgPos = 0;
        }



        float asteroidSpawnInterval = 0.8f / difficultyMultiplier;

        asteroidSpawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (asteroidSpawnTimer > asteroidSpawnInterval && asteroids.Count < 15)
        {
            Asteroid newAsteroid = new Asteroid();
            int safeY = random.Next(20, 460);
            newAsteroid.Position = new Vector2(800, safeY);


            newAsteroid.Speed = 5f * difficultyMultiplier;

            asteroids.Add(newAsteroid);
            asteroidSpawnTimer = 0;
        }


        for (int i = asteroids.Count - 1; i >= 0; i--)
        {
            Asteroid ast = asteroids[i];


            ast.Speed = 5f * difficultyMultiplier;
            ast.Position.X -= ast.Speed;

            if (ast.Position.X < -100)
            {
                asteroids.RemoveAt(i);
            }
        }



        float spawnInterval = 2.5f / difficultyMultiplier;
        spawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (spawnTimer > spawnInterval && collectibles.Count < 20)
        {
            Collectible item = new Collectible();
            item.Type = (random.Next(0, 2) == 0) ? ItemType.Cow : ItemType.Astronaut;
            item.Position = new Vector2(800, random.Next(50, 400));
            item.Rotation = 0f;


            item.Speed = random.Next(4, 8) * difficultyMultiplier;

            collectibles.Add(item);
            spawnTimer = 0;
        }


        for (int i = collectibles.Count - 1; i >= 0; i--)
        {
            Collectible item = collectibles[i];


            item.Position.X -= item.Speed;

            if (isMagnet && item.Type == ItemType.Astronaut)
            {
                Vector2 direction = playerPosition - item.Position;

                if (direction != Vector2.Zero) direction.Normalize();

                item.Position += direction * 7f;
            }


            item.Rotation += 0.05f;


            Texture2D currentTexture = (item.Type == ItemType.Cow) ? cowTexture : astronautTexture;
            float itemScale = 0.1f;

            Rectangle itemRect = new Rectangle(
                (int)item.Position.X - (int)(currentTexture.Width * itemScale / 2),
                (int)item.Position.Y - (int)(currentTexture.Height * itemScale / 2),
                (int)(currentTexture.Width * itemScale),
                (int)(currentTexture.Height * itemScale)
            );

            Rectangle playerRect = new Rectangle((int)playerPosition.X, (int)playerPosition.Y, (int)(playerTexture.Width * 0.2f), (int)(playerTexture.Height * 0.2f));
            playerRect.Inflate(-15, -15);


            if (playerRect.Intersects(itemRect))
            {
                if (item.Type == ItemType.Cow) cowCount++;
                else astronautCount++;
                collectSfx.Play();

                collectibles.RemoveAt(i);
            }
            else if (item.Position.X < -100)
            {
                collectibles.RemoveAt(i);
            }
        }

        if (isMagnet)
        {
            magnetTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (magnetTimer <= 0) isMagnet = false;
        }




        float sizeMultiplier = isTiny ? 0.5f : 1.0f;


        Texture2D currentShip = isUpgraded ? advancedTexture : playerTexture;




        float finalShipScale = 0.2f * sizeMultiplier;

        Rectangle shipRect = new Rectangle(
            (int)playerPosition.X, (int)playerPosition.Y,
            (int)(currentShip.Width * finalShipScale), (int)(currentShip.Height * finalShipScale));



        int inflateAmount = isTiny ? -10 : -20;
        shipRect.Inflate(inflateAmount, inflateAmount);


        for (int i = asteroids.Count - 1; i >= 0; i--)
        {
            Asteroid ast = asteroids[i];
            Rectangle obstacleRect = new Rectangle((int)ast.Position.X, (int)ast.Position.Y, (int)(obstacleTexture.Width * 0.4f), (int)(obstacleTexture.Height * 0.4f));
            obstacleRect.Inflate(-25, -25);


            bool isHit = false;
            for (int j = bullets.Count - 1; j >= 0; j--)
            {

                float bulletScale = 0.2f * sizeMultiplier;

                Rectangle bulletRect = new Rectangle(
                    (int)bullets[j].X, (int)bullets[j].Y,
                    (int)(bulletTexture.Width * bulletScale),
                    (int)(bulletTexture.Height * bulletScale)
                );

                if (bulletRect.Intersects(obstacleRect))
                {
                    asteroids.RemoveAt(i); bullets.RemoveAt(j);
                    score += 10;
                    explosionSfx.Play();
                    isHit = true; break;
                }
            }
            if (isHit) continue;




            if (shipRect.Intersects(obstacleRect))
            {
                if (isInvincible || isGhost) continue;

                canShoot = false;
                shootTimer = 0f;

                if (isUpgraded)
                {

                    isUpgraded = false;
                    asteroids.RemoveAt(i);
                    isInvincible = true;
                    invincibilityTimer = 1.0f;
                }
                else
                {
                    gameOver = true;
                    crashSfx.Play();
                }
            }
        }



        base.Update(gameTime);
    }



    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);


        float asteroidScale = 0.4f;

        _spriteBatch.Begin(transformMatrix: screenTransform);



        _spriteBatch.Draw(backgroundTexture, new Rectangle((int)bgPos, 0, 800, 480), Color.White);



        _spriteBatch.Draw(backgroundTexture, new Rectangle((int)bgPos + 800, 0, 800, 480), Color.White);





        float sizeMultiplier = isTiny ? 0.5f : 1.0f;
        float finalDrawScale = 0.2f * sizeMultiplier;


        Color shipColor = Color.White;


        if (isInvincible && (invincibilityTimer % 0.1f > 0.05f)) shipColor = Color.Transparent;


        else if (isGhost) shipColor = Color.White * 0.5f;





        if (isUpgraded)
            _spriteBatch.Draw(advancedTexture, playerPosition, null, shipColor, 0f, Vector2.Zero, finalDrawScale, SpriteEffects.None, 0f);
        else
            _spriteBatch.Draw(playerTexture, playerPosition, null, shipColor, 0f, Vector2.Zero, finalDrawScale, SpriteEffects.None, 0f);


        foreach (Vector2 b in bullets)
        {

            _spriteBatch.Draw(bulletTexture, b, null, Color.White, 0f, Vector2.Zero, 0.2f * sizeMultiplier, SpriteEffects.None, 0f);
        }


        foreach (Asteroid ast in asteroids)
        {
            _spriteBatch.Draw(obstacleTexture, ast.Position, null, Color.White, 0f, Vector2.Zero, asteroidScale, SpriteEffects.None, 0f);
        }


        _spriteBatch.DrawString(gameFont, "Score: " + (score / 10), new Vector2(20, 20), Color.White);

        foreach (Collectible item in collectibles)
        {

            Texture2D textureToDraw = (item.Type == ItemType.Cow) ? cowTexture : astronautTexture;


            Vector2 origin = new Vector2(textureToDraw.Width / 2, textureToDraw.Height / 2);

            _spriteBatch.Draw(
                textureToDraw,
                item.Position,
                null,
                Color.White,
                item.Rotation,
                origin,
                0.1f,
                SpriteEffects.None,
                0f
            );
        }


        _spriteBatch.DrawString(gameFont, "Cow: " + cowCount, new Vector2(20, 60), Color.Yellow);
        _spriteBatch.DrawString(gameFont, "Astronaut: " + astronautCount, new Vector2(20, 90), Color.Cyan);



        if (gameOver == true)
        {

            _spriteBatch.DrawString(gameFont, "GAME OVER! Press R to restart", new Vector2(200, 200), Color.Red);
        }


        if (canShoot)
        {
            _spriteBatch.DrawString(gameFont, "FIRE MODE: " + (int)shootTimer, new Vector2(350, 20), Color.Red);
        }

        if (isChoosingUpgrade)
        {

            _spriteBatch.Draw(pixel, new Rectangle(0, 0, 800, 480), Color.Black * 0.8f);

            _spriteBatch.DrawString(gameFont, "ASTRONAUT POWER!", new Vector2(300, 100), Color.Gold);
            _spriteBatch.DrawString(gameFont, "1 - LASER GUN (20 sec)", new Vector2(200, 150), Color.White);
            _spriteBatch.DrawString(gameFont, "2 - UFO UPGRADE ", new Vector2(200, 200), Color.White);
        }

        if (isChoosingCowReward)
        {
            _spriteBatch.Draw(pixel, new Rectangle(0, 0, 800, 480), Color.Black * 0.8f);
            _spriteBatch.DrawString(gameFont, "COW POWER!", new Vector2(320, 100), Color.Gold);
            _spriteBatch.DrawString(gameFont, "1 - SHRINK ", new Vector2(250, 150), Color.White);
            _spriteBatch.DrawString(gameFont, "2 - MOOOOOOOOO ", new Vector2(250, 200), Color.White);
            _spriteBatch.DrawString(gameFont, "3 - MAGNETIC PULL(astronauts) ", new Vector2(250, 250), Color.White);
        }

        if (isMagnet)
        {
            _spriteBatch.DrawString(gameFont, "MAGNET MODE: " + (int)magnetTimer, new Vector2(350, 80), Color.LightBlue);
        }


        if (isTiny)
        {
            _spriteBatch.DrawString(gameFont, "MINI MOD: " + (int)tinyTimer, new Vector2(350, 50), Color.Lime);
        }

        if (hasMooBomb)
        {

            _spriteBatch.DrawString(gameFont, "PRESS M FOR MOOOOO!", new Vector2(250, 50), Color.Orange);
        }

        if (isGhost)
        {
            _spriteBatch.DrawString(gameFont, "GHOST COW MODE: " + (int)ghostTimer, new Vector2(20, 120), Color.White * 0.7f);
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }


    public enum ItemType { Cow, Astronaut }


    public class Collectible
    {
        public Vector2 Position;
        public ItemType Type;
        public float Rotation;

        public float Speed;
    }


    public class Asteroid
    {
        public Vector2 Position;
        public float Speed;
    }
}
