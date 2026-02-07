# 🚀 Unity Project Setup Instructions

## Prerequisites
- Unity 2022.3 LTS or newer
- iOS build support installed
- Xcode (for iOS testing)

## Step 1: Create New Unity Project

1. Open Unity Hub
2. Click "New Project"
3. Select "2D Core" template
4. Name: "CosmicSurvivors"
5. Create

## Step 2: Import Scripts

1. Copy all scripts from `UnityProject/Scripts/` to `Assets/Scripts/`
2. Create folder structure:
   ```
   Assets/
   ├── Scripts/
   │   ├── Player/
   │   ├── Enemies/
   │   ├── Systems/
   │   ├── UI/
   │   └── Helpers/
   ```

## Step 3: Create Game Objects

### Main Scene Setup:

1. **GameManager**
   - Create Empty GameObject → Name: "GameManager"
   - Add Component: GameManager.cs

2. **Player**
   - Create 2D Sprite (Circle) → Name: "Player"
   - Tag: "Player"
   - Add Components:
     - PlayerController.cs
     - Rigidbody2D (Body Type: Dynamic, Gravity Scale: 0)
     - CircleCollider2D
   - Position: (0, 0, 0)

3. **EnemySpawner**
   - Create Empty GameObject → Name: "EnemySpawner"
   - Add Component: EnemySpawner.cs

4. **UpgradeSystem**
   - Create Empty GameObject → Name: "UpgradeSystem"
   - Add Component: UpgradeSystem.cs

5. **UIManager**
   - Create Empty GameObject → Name: "UIManager"
   - Add Component: UIManager.cs

## Step 4: Create UI

1. **Canvas**
   - Right-click Hierarchy → UI → Canvas
   - Canvas Scaler: Scale with Screen Size
   - Reference Resolution: 1080 x 1920

2. **HUD Panel**
   ```
   Canvas/
   ├── HUD/
   │   ├── HealthBar (Slider)
   │   ├── KillCount (Text)
   │   ├── Timer (Text)
   │   └── CoinCount (Text)
   ```

3. **Ability Buttons**
   ```
   Canvas/
   ├── AbilityPanel/
   │   ├── DashButton (Button)
   │   ├── BombButton (Button)
   │   └── SpecialButton (Button)
   ```

4. **Joystick** (Simple version)
   ```
   Canvas/
   └── Joystick/
       ├── Background (Image)
       └── Handle (Image)
   ```

## Step 5: Create Prefabs

### Enemy Prefab:
1. Create 2D Sprite (Square) → Name: "Enemy_Basic"
2. Tag: "Enemy"
3. Add Components:
   - Enemy.cs
   - Rigidbody2D (Body Type: Dynamic, Gravity Scale: 0)
   - BoxCollider2D
4. Save as Prefab in `Assets/Prefabs/Enemies/`

### Bullet Prefab:
1. Create 2D Sprite (Capsule, scale 0.2) → Name: "Bullet"
2. Add Components:
   - Bullet.cs
   - Rigidbody2D (Body Type: Kinematic)
   - CapsuleCollider2D (Is Trigger: true)
3. Save as Prefab in `Assets/Prefabs/Projectiles/`

### Experience Orb Prefab:
1. Create 2D Sprite (Circle, scale 0.3) → Name: "ExperienceOrb"
2. Color: Green
3. Add CircleCollider2D (Is Trigger: true)
4. Add simple collection script
5. Save as Prefab in `Assets/Prefabs/Pickups/`

## Step 6: Configure References

### PlayerController:
- Bullet Prefab: Drag Bullet prefab
- Fire Point: Create empty child of Player at (0, 0.5, 0)
- Movement Joystick: Link to UI Joystick (optional)

### EnemySpawner:
- Enemy Prefabs: Add Enemy_Basic to array
- Player: Drag Player GameObject
- Configure waves in inspector

### UpgradeSystem:
- Upgrade Panel: Create and link UI panel
- Upgrade Button Prefab: Create button template

## Step 7: Quick Test Setup

For fastest testing without full UI:

```csharp
// Add to PlayerController Start():
if (movementJoystick == null)
{
    Debug.Log("Using keyboard controls: WASD/Arrows");
}

// Test controls:
// WASD or Arrows - Move
// Space - Dash
// Q - Bomb
// E - Special
// U - Force upgrade menu
```

## Step 8: Build for iOS

1. File → Build Settings
2. Switch Platform to iOS
3. Player Settings:
   - Bundle Identifier: com.yourname.cosmicsurvivors
   - Target SDK: Device SDK
   - Minimum iOS Version: 12.0

4. Build
5. Open in Xcode
6. Select your device
7. Run on iPhone

## 🎮 Minimal Playable Version

For quickest testing, you need only:
1. GameManager
2. Player with PlayerController
3. 1 Enemy prefab
4. EnemySpawner with 1 wave
5. Basic movement (keyboard or touch)

## ⚠️ Common Issues

### "NullReferenceException"
- Make sure all GameObjects are tagged correctly
- Ensure singleton managers are in scene

### "Enemies not spawning"
- Check Enemy prefabs are assigned in EnemySpawner
- Verify Player is tagged "Player"

### "Can't move"
- Rigidbody2D required on Player
- Check Gravity Scale = 0

### "UI not showing"
- Canvas must be in scene
- UIManager needs references set

## 📱 Touch Controls (Simple Joystick)

```csharp
// SimpleJoystick.cs - Add this for basic touch
public class SimpleJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    public RectTransform background;
    public RectTransform handle;
    public float Horizontal { get; private set; }
    public float Vertical { get; private set; }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out pos);

        pos.x = (pos.x / background.sizeDelta.x) * 2;
        pos.y = (pos.y / background.sizeDelta.y) * 2;

        Vector2 input = new Vector2(pos.x, pos.y);
        input = (input.magnitude > 1.0f) ? input.normalized : input;

        Horizontal = input.x;
        Vertical = input.y;

        handle.anchoredPosition = new Vector2(
            input.x * (background.sizeDelta.x / 2),
            input.y * (background.sizeDelta.y / 2));
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Horizontal = 0;
        Vertical = 0;
        handle.anchoredPosition = Vector2.zero;
    }
}
```

---

## Ready to Test! 🎮

With these steps, you should have a playable prototype. Start with keyboard controls for fastest testing!