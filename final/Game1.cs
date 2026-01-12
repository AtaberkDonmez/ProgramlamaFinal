using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace final;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    Texture2D playerTexture;

    Texture2D backgroundTexture;

    Texture2D advancedTexture, bulletTexture;
    Texture2D pixel; // UI çizmek için siyah perde

    // Gelişmiş Mod Değişkenleri
    bool isUpgraded = false;

    bool hasMooBomb = false; // Özellik envanterde mi? (Kullanılmayı bekliyor)

    // Hayalet Modu (Yarı saydam + Ölümsüz)
    bool isGhost = false;
    float ghostTimer = 0f;

    // Ekran Sallanma (Screen Shake)
    float shakeTimer = 0f;
    Matrix screenTransform = Matrix.Identity;
    bool isChoosingUpgrade = false; // Seçim ekranı açık mı?

    // --- ÖLÜMSÜZLÜK DEĞİŞKENLERİ ---
    bool isInvincible = false; // Şu an ölümsüz mü?
    float invincibilityTimer = 0f; // Ne kadar süre ölümsüz kalacak?

    bool isChoosingCowReward = false; // İnek seçim ekranı

    // Küçülme Özelliği
    bool isTiny = false;      // Küçüldük mü?
    float tinyTimer = 0f;

    // Ateş Etme Değişkenleri
    bool canShoot = false;
    float shootTimer = 0f;      // 20 saniye sayacı
    float fireRate = 0.2f;      // Ateş etme hızı
    float fireCooldown = 0f;
    List<Vector2> bullets = new List<Vector2>(); // Mermiler

    Texture2D cowTexture, astronautTexture;
    List<Collectible> collectibles = new List<Collectible>(); // Yeni listemiz

    int cowCount = 0;       // Toplanan inek sayısı
    int astronautCount = 0; // Toplanan astronot sayısı

    float spawnTimer = 0f;  // Zamanlayıcı

    float scoreTimer = 0f; // Skoru zamana göre arttırmak için
    float asteroidSpawnTimer = 0f;  // Asteroid spawn zamanlayıcısı
    Vector2 playerPosition;
    Vector2 playerVelocity;




    float bgPos = 0; // Tek bir ana pozisyonumuz olacak


    Texture2D obstacleTexture;
    List<Asteroid> asteroids = new List<Asteroid>(); // Asteroid listesi

    int score = 0;

    bool gameOver = false;

    SpriteFont gameFont;
    Random random = new Random();






    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // Kırmızı kare kodlarını sil, yerine bunu yaz:
        playerTexture = Content.Load<Texture2D>("ufo");

        // Karakterin başlangıç pozisyonu
        playerPosition = new Vector2(100, 100);

        // Yeşil kare kodlarını sil, yerine bunu yaz:
        obstacleTexture = Content.Load<Texture2D>("asteroid"); // Resmin adı neyse onu yaz

        // Font yükleme (bunu yapmıştık)
        gameFont = Content.Load<SpriteFont>("Score"); // Veya adı neyse

        backgroundTexture = Content.Load<Texture2D>("space");

        cowTexture = Content.Load<Texture2D>("cow");

        astronautTexture = Content.Load<Texture2D>("astronaut");

        advancedTexture = Content.Load<Texture2D>("ufoupgrade");   // Gelişmiş gemi resmi
        bulletTexture = Content.Load<Texture2D>("laserbullet");   // Mermi resmi

        // UI için siyah kutu oluşturuyoruz (Kodla)
        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData(new[] { Color.White });





        // TODO: use this.Content to load your game content here


    }

    protected override void Update(GameTime gameTime)
    {
        // Çıkış tuşları
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // --- 1. İNEK SEÇİM EKRANI (Update'in Başına Ekle) ---
        if (isChoosingCowReward)
        {
            var kstateSelect = Keyboard.GetState();
            if (kstateSelect.IsKeyDown(Keys.D1) || kstateSelect.IsKeyDown(Keys.NumPad1))
            {
                // SEÇENEK 1: KÜÇÜLME (Shrink) - 20 Saniye
                isTiny = true;
                tinyTimer = 20f;

                cowCount -= 5; // Bedel
                isChoosingCowReward = false;

                // Efektler: Ölümsüzlük Ver
                isInvincible = true;
                invincibilityTimer = 1.0f;
            }
            else if (kstateSelect.IsKeyDown(Keys.D2) || kstateSelect.IsKeyDown(Keys.NumPad2))
            {
                // SEÇENEK 2: MOOO BOMBASI (Envantere Ekle)
                hasMooBomb = true; // <--- Artık Space'e basınca çalışacak

                cowCount -= 5;
                isChoosingCowReward = false;

                // Seçim anında ufak bir ölümsüzlük (kazayla ölmemek için)
                isInvincible = true;
                invincibilityTimer = 1.0f;
            }
            return; // Seçim bitene kadar oyun donsun
        }

        // İnek Sayısı 10 oldu mu? (Diğer seçimler açık değilse aç)
        if (cowCount >= 5 && !isChoosingCowReward && !isChoosingUpgrade)
        {
            isChoosingCowReward = true;
        }





        // ... (Astronot seçim kodu burada devam edebilir) ...

        // 1. SEÇİM EKRANI MANTIĞI (OYUNU DONDURUR VE SEÇİM BEKLER)
        if (isChoosingUpgrade)
        {
            var kstateSelect = Keyboard.GetState();
            if (kstateSelect.IsKeyDown(Keys.D1) || kstateSelect.IsKeyDown(Keys.NumPad1))
            {
                // ATEŞ ETME
                canShoot = true;
                shootTimer = 20f;
                astronautCount -= 5;
                isChoosingUpgrade = false;

                isInvincible = true;
                invincibilityTimer = 1.0f;
            }
            else if (kstateSelect.IsKeyDown(Keys.D2) || kstateSelect.IsKeyDown(Keys.NumPad2))
            {
                // GELİŞMİŞ UFO (KALKAN SİSTEMİ)
                isUpgraded = true; // <--- İşte sihirli kod bu!
                astronautCount -= 5;
                isChoosingUpgrade = false;
                isInvincible = true;
                invincibilityTimer = 1.0f;
            }
            return; // Seçim yaparken aşağısı çalışmasın
        }

        // 10 Astronot kontrolü
        if (astronautCount >= 5 && !isChoosingUpgrade && !canShoot && !isUpgraded)
        {
            isChoosingUpgrade = true;
        }

        // --- MOOO BOMBASI AKTİVASYONU ---
        if (hasMooBomb && Keyboard.GetState().IsKeyDown(Keys.M))
        {
            // 1. Ekranı temizle
            asteroids.Clear();
            score += 5; // Temizlik bonusu!

            // 2. Ekranı Salla (0.5 saniye)
            shakeTimer = 0.5f;

            // 3. Hayalet Moduna Geç (10 saniye)
            isGhost = true;
            ghostTimer = 10f;

            // 4. Özelliği Tüket
            hasMooBomb = false;
        }

        // --- EFEKTLERİN SÜRELERİ ---

        // Hayalet Süresi
        if (isGhost)
        {
            ghostTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (ghostTimer <= 0) isGhost = false;
        }

        // Ekran Sallama Matematiği
        if (shakeTimer > 0)
        {
            shakeTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            // Ekranı rastgele sağa sola, yukarı aşağı kaydır (-10 ile +10 piksel arası)
            float offsetX = (float)(random.NextDouble() * 20 - 10);
            float offsetY = (float)(random.NextDouble() * 20 - 10);
            screenTransform = Matrix.CreateTranslation(offsetX, offsetY, 0);
        }
        else
        {
            screenTransform = Matrix.Identity; // Sallanma bitince ekranı düzelt
        }

        // --- ATEŞ ETME SİSTEMİ ---
        if (canShoot)
        {
            shootTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (shootTimer <= 0) canShoot = false; // Süre bitti

            fireCooldown -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            // Space tuşuna basınca ateş et
            if (Keyboard.GetState().IsKeyDown(Keys.Space) && fireCooldown <= 0)
            {
                bullets.Add(new Vector2(playerPosition.X + 50, playerPosition.Y + 20));
                fireCooldown = fireRate;
            }
        }

        // --- KÜÇÜLME SÜRESİ ---
        if (isTiny)
        {
            tinyTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (tinyTimer <= 0)
            {
                isTiny = false; // Süre bitti, normale dön
            }
        }

        // Mermileri Hareket Ettir
        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            Vector2 b = bullets[i];
            b.X += 10f; // Mermi hızı
            bullets[i] = b;
            if (b.X > 850) bullets.RemoveAt(i); // Ekrandan çıkınca sil
        }





        // --- RESTART (YENİDEN BAŞLATMA) SİSTEMİ ---
        // --- RESTART (YENİDEN BAŞLATMA) SİSTEMİ (GÜNCELLENMİŞ) ---
        if (gameOver)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.R))
            {
                // 1. Temel Değişkenleri Sıfırla
                playerPosition = new Vector2(100, 100);
                playerVelocity = Vector2.Zero;
                score = 0;
                scoreTimer = 0;
                cowCount = 0;
                astronautCount = 0;
                bgPos = 0;
                spawnTimer = 0;
                asteroidSpawnTimer = 0;

                // 2. Listeleri Temizle
                collectibles.Clear();
                asteroids.Clear();
                bullets.Clear();

                // 3. TÜM ÖZEL GÜÇLERİ VE MODLARI KAPAT (Eksik olanlar bunlardı)
                isUpgraded = false;         // Gelişmiş UFO
                isChoosingUpgrade = false;  // Seçim ekranları
                isChoosingCowReward = false;

                canShoot = false;           // Ateş etme modu
                shootTimer = 0f;

                isTiny = false;             // Küçülme modu
                tinyTimer = 0f;

                isInvincible = false;       // Ölümsüzlük
                invincibilityTimer = 0f;

                hasMooBomb = false;         // Mooo Bombası
                isGhost = false;            // Hayalet modu
                ghostTimer = 0f;
                shakeTimer = 0f;            // Ekran sallanıyorsa durdur

                // 4. Oyunu Başlat
                gameOver = false;
            }
            return;
        }

        scoreTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (scoreTimer > 0.1f) // Saniyenin 10'da birinde skor artar
        {
            score++;
            scoreTimer = 0;
        }

        // Oyun hızlanma çarpanı (Skor arttıkça artar)
        float difficultyMultiplier = 1f + (score / 1000f);

        if (isInvincible)
        {
            invincibilityTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (invincibilityTimer <= 0)
            {
                isInvincible = false; // Süre bitti, ölümsüzlük kalktı
            }
        }

        // --- YENİ OYUNCU KONTROLÜ (WASD / OK TUŞLARI) ---

        // Her karede hızı sıfırla (Böylece tuşu bırakınca UFO zınk diye durur)
        playerVelocity = Vector2.Zero;
        float moveSpeed = 5f; // Hareket hızı

        var kstate = Keyboard.GetState();

        // YUKARI (W veya Yukarı Ok)
        if (kstate.IsKeyDown(Keys.W) || kstate.IsKeyDown(Keys.Up))
        {
            playerVelocity.Y = -moveSpeed;
        }

        // AŞAĞI (S veya Aşağı Ok)
        if (kstate.IsKeyDown(Keys.S) || kstate.IsKeyDown(Keys.Down))
        {
            playerVelocity.Y = moveSpeed;
        }

        // SOLA VE SAĞA HAREKET İPTAL EDİLDİ
        // (Yorum satırları olarak kaldı)
        // if (kstate.IsKeyDown(Keys.A) || kstate.IsKeyDown(Keys.Left))
        // {
        //     playerVelocity.X = -moveSpeed;
        // }
        // if (kstate.IsKeyDown(Keys.D) || kstate.IsKeyDown(Keys.Right))
        // {
        //     playerVelocity.X = moveSpeed;
        // }

        // Pozisyonu güncelle
        playerPosition += playerVelocity;

        // --- EKRAN SINIRLARI (Oyun alanından çıkamasın) ---
        // Y Sınırı (Tavan ve Taban)
        if (playerPosition.Y < 0) playerPosition.Y = 0;
        if (playerPosition.Y > 430) playerPosition.Y = 430; // 480 - UFO boyutu kadar

        // X Sınırı (Sol ve Sağ Duvar)
        if (playerPosition.X < 0) playerPosition.X = 0;
        if (playerPosition.X > 750) playerPosition.X = 750; // 800 - UFO boyutu kadar



        // Zemin ve Tavan
        if (playerPosition.Y > 400) { playerPosition.Y = 400; playerVelocity.Y = 0; }
        if (playerPosition.Y < 0) { playerPosition.Y = 0; playerVelocity.Y = 0; }

        // --- ZORLUK SEVİYESİ (SKORA BAĞLI) ---
        // Skora göre zorluk seviyesi artar

        // --- ARKAPLAN HAREKETİ (HIZLANDIRILMIŞ) ---
        float bgSpeed = 3f * difficultyMultiplier; // Skor arttıkça hızlanır
        bgPos -= bgSpeed;
        if (bgPos <= -800)
        {
            bgPos = 0;
        }

        // --- ENGEL (ASTEROID) SPAWN (HIZLANDIRILMIŞ) ---
        // Skor arttıkça süre kısalır, daha sık gelirler
        float asteroidSpawnInterval = 0.8f / difficultyMultiplier;

        asteroidSpawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (asteroidSpawnTimer > asteroidSpawnInterval && asteroids.Count < 15)
        {
            Asteroid newAsteroid = new Asteroid();
            int safeY = random.Next(20, 460);
            newAsteroid.Position = new Vector2(800, safeY);

            // Asteroidin hızı da zorlukla artıyor
            newAsteroid.Speed = 5f * difficultyMultiplier;

            asteroids.Add(newAsteroid);
            asteroidSpawnTimer = 0;
        }

        // --- ENGEL (ASTEROID) HAREKETİ ---
        for (int i = asteroids.Count - 1; i >= 0; i--)
        {
            Asteroid ast = asteroids[i];

            // Hızı her karede güncelle (Oyun hızlandıkça ekrandakiler de hızlansın)
            ast.Speed = 5f * difficultyMultiplier;
            ast.Position.X -= ast.Speed;

            if (ast.Position.X < -100)
            {
                asteroids.RemoveAt(i);
            }
        }

        // --- EŞYA (İNEK/ASTRONOT) OLUŞTURMA (HIZLANDIRILMIŞ) ---
        // Bunlar da hızlanınca daha sık gelmeye başlar
        float spawnInterval = 2.5f / difficultyMultiplier;
        spawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (spawnTimer > spawnInterval && collectibles.Count < 20)
        {
            Collectible item = new Collectible();
            item.Type = (random.Next(0, 2) == 0) ? ItemType.Cow : ItemType.Astronaut;
            item.Position = new Vector2(800, random.Next(50, 400));
            item.Rotation = 0f;

            // Eşyalar da hızlı gelsin
            item.Speed = random.Next(4, 8) * difficultyMultiplier;

            collectibles.Add(item);
            spawnTimer = 0;
        }

        // --- EŞYA HAREKETİ VE TOPLAMA ---
        for (int i = collectibles.Count - 1; i >= 0; i--)
        {
            Collectible item = collectibles[i];


            item.Position.X -= item.Speed;

            // 2. Dönme Efekti
            item.Rotation += 0.05f;

            // 3. Çarpışma Kutusu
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

            // 4. Toplama
            if (playerRect.Intersects(itemRect))
            {
                if (item.Type == ItemType.Cow) cowCount++;
                else astronautCount++;

                collectibles.RemoveAt(i); // Toplanınca sil
            }
            else if (item.Position.X < -100)
            {
                collectibles.RemoveAt(i); // Ekrandan çıkınca sil
            }
        }

        // --- 3. ÇARPIŞMA SİSTEMİ (Update'in En Altı - GÜNCELLENMİŞ) ---

        // 1. BOYUT HESAPLAMA (ÇAKIŞMA MANTIĞI BURADA)
        float sizeMultiplier = isTiny ? 0.5f : 1.0f; // Eğer küçülme varsa her şey %50 küçülür

        // Gemi ne durumda? (Gelişmiş mi Normal mi?)
        Texture2D currentShip = isUpgraded ? advancedTexture : playerTexture;

        // Temel boyutumuz 0.2f idi. 
        // Eğer küçülme varsa: 0.2f * 0.5f = 0.1f (Çok küçük!)
        // Eğer yoksa: 0.2f * 1.0f = 0.2f (Normal)
        float finalShipScale = 0.2f * sizeMultiplier;

        Rectangle shipRect = new Rectangle(
            (int)playerPosition.X, (int)playerPosition.Y,
            (int)(currentShip.Width * finalShipScale), (int)(currentShip.Height * finalShipScale));

        // Hitbox'ı biraz daha daraltalım (Kıyak payı)
        // Küçülünce payı da biraz küçültelim ki yok olmasın
        int inflateAmount = isTiny ? -10 : -20;
        shipRect.Inflate(inflateAmount, inflateAmount);


        for (int i = asteroids.Count - 1; i >= 0; i--)
        {
            Asteroid ast = asteroids[i];
            Rectangle obstacleRect = new Rectangle((int)ast.Position.X, (int)ast.Position.Y, (int)(obstacleTexture.Width * 0.4f), (int)(obstacleTexture.Height * 0.4f));
            obstacleRect.Inflate(-25, -25);

            // A) MERMİ VURDU MU?
            bool isHit = false;
            for (int j = bullets.Count - 1; j >= 0; j--)
            {
                // Mermiler de küçülme modundan etkilenir!
                float bulletScale = 0.2f * sizeMultiplier;

                Rectangle bulletRect = new Rectangle(
                    (int)bullets[j].X, (int)bullets[j].Y,
                    (int)(bulletTexture.Width * bulletScale),
                    (int)(bulletTexture.Height * bulletScale)
                );

                if (bulletRect.Intersects(obstacleRect))
                {
                    asteroids.RemoveAt(i); bullets.RemoveAt(j); score += 5; isHit = true; break;
                }
            }
            if (isHit) continue;

            // B) OYUNCUYA ÇARPTI MI?
            if (shipRect.Intersects(obstacleRect))
            {
                if (isInvincible || isGhost) continue; // Ölümsüzsek geç

                if (isUpgraded)
                {
                    // Gelişmiş mod bozulursa 1 sn ölümsüzlük verelim
                    isUpgraded = false;
                    asteroids.RemoveAt(i);
                    isInvincible = true;
                    invincibilityTimer = 1.0f;
                }
                else
                {
                    gameOver = true;
                }
            }
        }

        base.Update(gameTime);
    }



    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black); // Mavi rengi sildik, siyah yaptık (resim yüklenmezse diye)


        float asteroidScale = 0.4f;

        _spriteBatch.Begin(transformMatrix: screenTransform);

        // 1. ÖNCE ARKA PLAN ÇİZİLİR (YENİ YÖNTEM)
        // Birinci parça: Ana pozisyonda (bgPos) çizilir.
        _spriteBatch.Draw(backgroundTexture, new Rectangle((int)bgPos, 0, 800, 480), Color.White);

        // İkinci parça: Birincinin tam bittiği yerden (bgPos + 800) başlar.
        // Böylece arada asla boşluk kalamaz.
        _spriteBatch.Draw(backgroundTexture, new Rectangle((int)bgPos + 800, 0, 800, 480), Color.White);

        // ... kodun geri kalanı aynı ...

        // 2. SONRA OYUNCU VE ENGELLER
        // --- ÇİZİM AYARLARI ---
        float sizeMultiplier = isTiny ? 0.5f : 1.0f; // Çizim için çarpan
        float finalDrawScale = 0.2f * sizeMultiplier; // Geminin son boyutu

        // --- OYUNCU ÇİZİMİ ---
        Color shipColor = Color.White;

        // 1. Yanıp Sönme (Kısa süreli ölümsüzlük)
        if (isInvincible && (invincibilityTimer % 0.1f > 0.05f)) shipColor = Color.Transparent;

        // 2. Hayalet Modu (Yarı Saydam) - Eğer yanıp sönmüyorsa bunu uygula
        else if (isGhost) shipColor = Color.White * 0.5f;


        // Çizim (Küçülme ve Gelişmiş modları korunarak)


        if (isUpgraded)
            _spriteBatch.Draw(advancedTexture, playerPosition, null, shipColor, 0f, Vector2.Zero, finalDrawScale, SpriteEffects.None, 0f);
        else
            _spriteBatch.Draw(playerTexture, playerPosition, null, shipColor, 0f, Vector2.Zero, finalDrawScale, SpriteEffects.None, 0f);

        // --- MERMİ ÇİZİMİ ---
        foreach (Vector2 b in bullets)
        {
            // Mermiler de küçülür
            _spriteBatch.Draw(bulletTexture, b, null, Color.White, 0f, Vector2.Zero, 0.2f * sizeMultiplier, SpriteEffects.None, 0f);
        }

        // Tüm asteroidleri çiz
        foreach (Asteroid ast in asteroids)
        {
            _spriteBatch.Draw(obstacleTexture, ast.Position, null, Color.White, 0f, Vector2.Zero, asteroidScale, SpriteEffects.None, 0f);
        }

        // 3. EN SON YAZILAR (En üstte görünsün diye)
        _spriteBatch.DrawString(gameFont, "Score: " + (score / 10), new Vector2(20, 20), Color.White);

        foreach (Collectible item in collectibles)
        {
            // Hangi resmi çizeceğiz?
            Texture2D textureToDraw = (item.Type == ItemType.Cow) ? cowTexture : astronautTexture;

            // Resmin merkez noktasını bul (Dönme ekseni)
            Vector2 origin = new Vector2(textureToDraw.Width / 2, textureToDraw.Height / 2);

            _spriteBatch.Draw(
                textureToDraw,
                item.Position,
                null,
                Color.White,
                item.Rotation, // Dönme açısını buraya veriyoruz
                origin,        // Merkez noktası (Çok önemli!)
                0.1f,          // Scale (Küçültme)
                SpriteEffects.None,
                0f
            );
        }

        // UI: Ekrana sayıları yaz
        _spriteBatch.DrawString(gameFont, "Cow: " + cowCount, new Vector2(20, 60), Color.Yellow);
        _spriteBatch.DrawString(gameFont, "Astronaut: " + astronautCount, new Vector2(20, 90), Color.Cyan);

        // Yazıyı beyaz yaptım uzayda görünsün diye

        if (gameOver == true)
        {
            // Ortaya "OYUN BITTI" yazalım
            _spriteBatch.DrawString(gameFont, "OYUN BITTI! Tekrar icin R'ye bas", new Vector2(200, 200), Color.Red);
        }

        // --- UI ve SEÇİM EKRANI (Draw En Altı) ---
        if (canShoot)
        {
            _spriteBatch.DrawString(gameFont, "ATES MODU: " + (int)shootTimer, new Vector2(350, 20), Color.Red);
        }

        if (isChoosingUpgrade)
        {
            // Ekranı karart
            _spriteBatch.Draw(pixel, new Rectangle(0, 0, 800, 480), Color.Black * 0.8f);

            _spriteBatch.DrawString(gameFont, "ASTRONAUT POWER!", new Vector2(300, 100), Color.Gold);
            _spriteBatch.DrawString(gameFont, "1 - LASER GUN (20 sn)", new Vector2(200, 150), Color.White);
            _spriteBatch.DrawString(gameFont, "2 - UFO UPGRADE ", new Vector2(200, 200), Color.White);
        }

        if (isChoosingCowReward)
        {
            _spriteBatch.Draw(pixel, new Rectangle(0, 0, 800, 480), Color.Black * 0.8f);
            _spriteBatch.DrawString(gameFont, "INEK GUCU!", new Vector2(320, 100), Color.Gold);
            _spriteBatch.DrawString(gameFont, "1 - SHRINK ", new Vector2(250, 150), Color.White);
            _spriteBatch.DrawString(gameFont, "2 - MOOOOOOOOO )", new Vector2(250, 200), Color.Gray);
        }

        // Küçülme süresini ekranda göster
        if (isTiny)
        {
            _spriteBatch.DrawString(gameFont, "MINI MOD: " + (int)tinyTimer, new Vector2(350, 50), Color.Lime);
        }

        if (hasMooBomb)
        {
            // Ekranın tam ortasında üstte yanıp sönen yazı
            _spriteBatch.DrawString(gameFont, "PRESS M FOR MOOOOO!", new Vector2(250, 50), Color.Orange);
        }

        if (isGhost)
        {
            _spriteBatch.DrawString(gameFont, "GHOST COW MODE: " + (int)ghostTimer, new Vector2(20, 120), Color.White * 0.7f);
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    // Türleri belirleyelim
    public enum ItemType { Cow, Astronaut }

    // Eşya sınıfı
    public class Collectible
    {
        public Vector2 Position;  // Nerede?
        public ItemType Type;     // İnek mi Astronot mu?
        public float Rotation;    // Kaç derece döndü?

        public float Speed;
    }

    // Asteroid sınıfı
    public class Asteroid
    {
        public Vector2 Position;
        public float Speed;
    }
}
