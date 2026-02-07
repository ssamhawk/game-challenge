# 🎮 Cosmic Survivors: Arena Rush

Mobile roguelike auto-battler game for Appodeal Accelerator Contest

## 📱 Game Overview

**Genre:** Survivors-like (Bullet Heaven) with tactical elements
**Platform:** iOS (Unity 2022.3 LTS)
**Development Time:** 30 days
**Team:** Solo developer + AI assistance

### Core Features
- Auto-shooting with manual movement
- 3 active abilities (Dash, Bomb, Special)
- 30+ upgrades with synergies
- Tactical zones (Danger/Safe/Power)
- Meta-progression system
- Daily challenges

## 🎯 Target Metrics

- **D1 Retention:** ≥40%
- **D7 Retention:** ≥13%
- **Average Session:** ≥15 minutes
- **eROAS D7:** ≥150%

## 🚀 Quick Start

### Prerequisites
- Unity 2022.3 LTS or newer
- iOS build support
- Xcode (for iOS deployment)

### Installation

1. Clone the repository:
```bash
git clone https://github.com/ssamhawk/game-challenge.git
cd game-challenge
```

2. Open in Unity:
   - Open Unity Hub
   - Click "Open" → Select project folder
   - Let Unity import all assets

3. Open Main Scene:
   - `Assets/Scenes/MainGame.unity`

4. Test in Editor:
   - Press Play button
   - Use WASD/Arrows for movement
   - Space (Dash), Q (Bomb), E (Special)

### Build for iOS

1. File → Build Settings → iOS
2. Player Settings:
   - Bundle ID: `com.yourname.cosmicsurvivors`
   - Target SDK: Device SDK
3. Build → Open in Xcode
4. Run on device

## 🎮 Game Mechanics

### Player Controls
- **Movement:** Joystick (mobile) or WASD (testing)
- **Auto-shoot:** Targets nearest enemy automatically
- **Dash:** Quick dodge with invincibility (3s cooldown)
- **Bomb:** Area damage around player (10s cooldown)
- **Special:** Laser/Freeze/Shield (15s cooldown)

### Tactical Zones
- 🔴 **Danger Zone:** 2x enemies, 2x rewards
- 🟢 **Safe Zone:** Heal 5 HP/sec, slower movement
- 🟡 **Power Zone:** 3x damage for 10 seconds

### Progression
- **In-run:** Choose upgrades every 30 seconds
- **Meta:** Permanent upgrades between runs
- **Daily:** New challenge with unique modifiers

## 📁 Project Structure

```
AppodealGame/
├── UnityProject/
│   ├── Scripts/
│   │   ├── PlayerController.cs    # Player logic
│   │   ├── Enemy.cs              # Enemy behavior
│   │   ├── EnemySpawner.cs       # Wave system
│   │   ├── UpgradeSystem.cs      # Upgrade logic
│   │   ├── GameManager.cs        # Game state
│   │   └── UIManager.cs          # UI handling
│   └── Prefabs/                  # Game objects
├── docs/                          # Documentation
├── analysis/                      # Market research
└── scripts/                       # Python analytics

```

## 🛠️ Technical Features

- **Performance optimized** for mobile (60 FPS target)
- **Object pooling** for bullets/enemies
- **Procedural difficulty** scaling
- **Save system** using PlayerPrefs
- **Analytics ready** for metrics tracking

## 📊 Development Status

### Completed ✅
- [x] Core gameplay loop
- [x] Player controller with abilities
- [x] Enemy AI system
- [x] Upgrade system (30+ upgrades)
- [x] Wave spawning system
- [x] Tactical zones
- [x] Basic UI

### In Progress 🚧
- [ ] Visual polish
- [ ] Sound effects
- [ ] Monetization (IAP + Ads)
- [ ] Analytics integration
- [ ] Store listing

### TODO 📝
- [ ] Tutorial
- [ ] Achievements
- [ ] Leaderboards
- [ ] More enemy types
- [ ] Boss battles

## 🎨 Art Style

- **Visual:** Low-poly cartoon style
- **Theme:** Sci-fi cute (robots & aliens)
- **Colors:** Bright neon palette
- **Camera:** Top-down view

## 💰 Monetization

- **Starter Pack:** $1.99
- **Remove Ads:** $4.99
- **Battle Pass:** $9.99/month
- **Rewarded Ads:** Revive, reroll, double rewards

## 📈 Analytics Events

```csharp
// Core events tracked
- tutorial_complete
- first_purchase
- daily_return (D1, D7, D30)
- session_length
- upgrade_selected
- boss_defeated
```

## 🐛 Known Issues

- Joystick needs calibration on some devices
- Enemy spawning can overlap
- UI scaling issues on tablets

## 🤝 Contributing

This is a contest submission, but feedback is welcome!

1. Fork the project
2. Create feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open Pull Request

## 📝 License

This project is for the Appodeal Accelerator Contest.

## 👥 Credits

- **Developer:** Viacheslav Skrynnyk
- **AI Assistance:** Claude
- **Contest:** Appodeal Accelerator 2025

## 📞 Contact

- GitHub: [@ssamhawk](https://github.com/ssamhawk)
- Project: [game-challenge](https://github.com/ssamhawk/game-challenge)

---

*Built with Unity for iOS • 30-day development challenge*