# Game Design Document
## Hero Rush: Daily Dungeon

### 📱 Загальна інформація

**Назва**: Hero Rush: Daily Dungeon
**Жанр**: Light Roguelike Auto-Battler
**Платформи**: iOS, Android
**Цільова аудиторія**: 18-35 років, casual+ гравці
**Час розробки**: 30 днів
**Розмір команди**: 1 розробник + AI

---

## 🎯 Цілі проекту

### KPI для конкурсу Appodeal Accelerator:
- **D1 Retention**: ≥40% (target: 42-45%)
- **D7 Retention**: ≥13% (target: 14-16%)
- **Average Session**: ≥15 хв (target: 15-20 хв)
- **eROAS D7**: ≥150% (target: 160-180%)

---

## 🎮 Core Gameplay Loop

### Основний цикл (3-5 хвилин):
1. **Start Run** → Герой автоматично б'ється з ворогами
2. **Room Clear** → Вибір 1 з 3 апгрейдів
3. **Progress** → 5 кімнат = 1 stage
4. **Boss Fight** → Кожні 5 кімнат
5. **Death** → Отримати meta-currency
6. **Meta Upgrade** → Постійні покращення
7. **New Run** → Сильніший старт

### Daily Loop:
- **Daily Challenge**: Унікальний seed щодня
- **Leaderboard**: Топ-100 гравців
- **Daily Rewards**: Login bonus + streak

---

## 🎨 Art Style & UI

### Візуальний стиль:
- **Стиль**: Low-poly або pixel art (швидко створювати)
- **Палітра**: Яскраві, контрастні кольори
- **UI**: Мінімалістичний, великі кнопки

### Ключові екрани:
1. **Main Menu**: Play, Shop, Heroes, Settings
2. **Battle Screen**: Auto-battle з upgrade choices
3. **Meta Progress**: Skill tree
4. **Daily Challenge**: Leaderboard + rewards
5. **Shop**: IAP + rewarded ads

---

## ⚔️ Battle System

### Auto-Battle механіка:
```
Герой автоматично:
- Атакує найближчого ворога
- Використовує abilities по cooldown
- Збирає loot автоматично

Гравець контролює:
- Вибір upgrades між кімнатами
- Активація ultimate ability (1 кнопка)
- Pause для strategic planning
```

### Типи ворогів (MVP - 10 типів):
1. **Melee Grunt** - базовий ворог
2. **Ranged Archer** - стріляє здалека
3. **Tank Shield** - багато HP
4. **Fast Runner** - швидкий, мало HP
5. **Healer Priest** - лікує союзників
6. **Bomber** - AoE damage
7. **Summoner** - створює міньйонів
8. **Boss 1**: Giant - повільний, сильний
9. **Boss 2**: Wizard - телепорт + magic
10. **Boss 3**: Dragon - дихає вогнем

---

## 🎲 Upgrade System

### In-Run Upgrades (30+ для MVP):

#### Offensive (10):
1. **Double Strike** - 20% шанс x2 атаки
2. **Critical Hit** - +15% crit chance
3. **Attack Speed** - +25% швидкість атаки
4. **Damage Boost** - +30% damage
5. **Lightning Chain** - атака б'є 3 ворогів
6. **Poison Blade** - DoT на 3 сек
7. **Fire Aura** - damage навколо героя
8. **Ice Shard** - сповільнює ворогів
9. **Berserker** - +damage при low HP
10. **Execute** - instakill при <20% HP

#### Defensive (10):
1. **Health Boost** - +50% max HP
2. **Armor Up** - -20% incoming damage
3. **Dodge** - 15% шанс уникнути
4. **Shield Bash** - блок + контратака
5. **Regeneration** - +5 HP/сек
6. **Lifesteal** - 20% вампіризм
7. **Revive** - воскресіння 1 раз
8. **Barrier** - щит кожні 10 сек
9. **Thorns** - return damage
10. **Guardian Angel** - invincibility 2 сек

#### Utility (10):
1. **Gold Rush** - +50% gold
2. **Lucky Charm** - кращі rewards
3. **Speed Boots** - +30% movement
4. **Magnet** - auto-collect radius
5. **Experience Boost** - швидший level up
6. **Reroll Master** - cheaper rerolls
7. **Treasure Hunter** - більше chests
8. **Time Warp** - slow motion ability
9. **Double Up** - duplicate upgrades
10. **Combo Master** - synergy bonus

### Синергії (важливо для retention):
- **Fire + Ice** = Steam Explosion
- **Poison + Bleed** = Toxic Wounds
- **Speed + Crit** = Assassin Mode
- **Tank + Regen** = Immortal Build
- **Gold + Luck** = Treasure Build

---

## 💎 Meta-Progression

### Permanent Upgrades Tree:
```
Starting Stats:
├── Health (+10% per level, max 10)
├── Damage (+10% per level, max 10)
└── Speed (+5% per level, max 10)

Special Unlocks:
├── Start with 1 upgrade
├── Reroll cost -50%
├── Boss rewards x2
└── Daily challenge retry

New Content:
├── Unlock Hero 2
├── Unlock Hero 3
└── Unlock Endless Mode
```

### Currency System:
- **Coins**: In-run currency (buy upgrades)
- **Gems**: Meta currency (permanent upgrades)
- **NO третя валюта** - keep it simple

---

## 💰 Monetization Strategy

### IAP (In-App Purchases):
1. **Starter Pack** - $1.99
   - 500 gems
   - Legendary upgrade
   - Remove ads 3 days

2. **Remove Ads** - $4.99
   - Permanent ad removal
   - +20% gem rewards

3. **Battle Pass** - $9.99/month
   - Daily rewards
   - Exclusive hero skin
   - x2 progression speed

### Rewarded Ads:
1. **Revive** - 1 per run
2. **Reroll Shop** - 3 per run
3. **Double Rewards** - після boss fight
4. **Extra Daily Try** - 1 per day

### Ad Strategy:
- **NO forced ads** перші 48 годин
- **Rewarded only** для retention
- **Frequency cap**: max 5/session

---

## 📊 FTUE (First Time User Experience)

### Перші 5 хвилин (КРИТИЧНО):

```
0:00 - Game loads → Instant battle start
0:15 - First enemy killed → Big damage number
0:30 - First room clear → Choose upgrade (highlight best)
0:45 - Feel powerful → Clear 3 rooms fast
1:00 - First boss → Близька смерть але перемога
1:30 - Run complete → Get lots of gems
1:45 - Unlock permanent upgrade → Feel progression
2:00 - Start run 2 → Відчути що став сильнішим
3:00 - Die on room 4 → Show revive (rewarded ad)
5:00 - Complete daily quest → Hook for tomorrow
```

### Важливі моменти:
- **NO text tutorials** - тільки стрілки
- **Auto-select** якщо гравець не вибрав
- **Guaranteed good RNG** перші 2 рани
- **Fake "other players"** в leaderboard

---

## 📅 Development Plan (30 днів)

### Week 1: Core Systems
- [ ] Day 1-2: Unity setup + auto-battle system
- [ ] Day 3-4: Enemy AI + spawning
- [ ] Day 5-6: Upgrade selection UI
- [ ] Day 7: Basic 10 enemies

### Week 2: Content
- [ ] Day 8-10: 30 upgrades implementation
- [ ] Day 11-12: Synergy system
- [ ] Day 13-14: 3 boss fights + patterns

### Week 3: Meta & Polish
- [ ] Day 15-16: Meta-progression tree
- [ ] Day 17-18: Daily challenge + leaderboard
- [ ] Day 19-20: Polish + animations
- [ ] Day 21: Sound effects + music

### Week 4: Monetization & Launch
- [ ] Day 22-23: Ad integration
- [ ] Day 24-25: IAP setup
- [ ] Day 26-27: Balance testing
- [ ] Day 28-29: Store listing + ASO
- [ ] Day 30: Final build + submit

---

## 🎯 Success Metrics

### Tracking Events:
1. **tutorial_complete** - % who finish FTUE
2. **first_purchase** - conversion rate
3. **daily_return** - D1, D7, D30
4. **session_length** - average playtime
5. **ad_watched** - rewarded ad engagement
6. **boss_defeated** - progression tracking

### Target Funnel:
```
Install → 100%
Tutorial Complete → 80%
Day 1 Return → 42%
Day 7 Return → 15%
First Purchase → 3%
Ad Engagement → 65%
```

---

## 🚀 Marketing Hooks

### ASO Keywords:
- roguelike
- auto battle
- daily dungeon
- idle rpg
- survivor

### Store Description Hook:
"5-minute roguelike runs! Auto-battle through dungeons, collect powerful upgrades, compete daily!"

### Screenshots Focus:
1. Big damage numbers
2. Upgrade choices
3. Boss fight
4. Leaderboard
5. Meta progression

---

## ⚠️ Risk Mitigation

### Technical Risks:
- **Performance**: Keep particles minimal
- **Bugs**: Simple systems = fewer bugs
- **Balance**: Start easy, patch later

### Design Risks:
- **Too complex**: Keep it auto-battle
- **Not engaging**: Big numbers + fast progression
- **Low retention**: Daily content is key

### Contingency:
- Якщо не встигаємо: cut heroes 2-3
- Якщо баги: disable leaderboard
- Якщо баланс поганий: boost rewards

---

## 📝 Notes for Implementation

### Використовуйте AI для:
- Генерація sprite assets
- Балансування формул
- Написання коду систем
- Sound effect generation

### Готові assets:
- Unity Asset Store free packs
- Mixamo для анімацій
- Freesound для звуків
- Kevin MacLeod для музики

### Швидкі рішення:
- Використати DOTween для анімацій
- TextMeshPro для damage numbers
- PlayerPrefs для saves (no backend)
- Unity Analytics для метрик

---

*Цей документ оптимізований для швидкої розробки за 30 днів з фокусом на метрики Appodeal Accelerator. Пріоритет - простота і висока retention.*