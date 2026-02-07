# 🎮 Appodeal Accelerator Game Project

## 📁 Структура проекту

```
AppodealGame/
├── docs/                    # Документація
│   └── GDD_Hero_Rush.md    # Game Design Document
├── scripts/                 # Python скрипти
│   ├── sensor_tower_analysis.py     # Базовий аналіз Sensor Tower
│   ├── sensor_tower_v2.py          # Оновлений аналіз з трендами
│   └── game_metrics_analyzer.py    # Детальний аналіз метрик
├── analysis/                # Аналіз ринку
│   └── Market_Trends_Analysis.md   # Тренди тем, стилів, камер
└── README.md               # Цей файл
```

## 🎯 Про проект

**Мета**: Створити мобільну гру за 30 днів для конкурсу Appodeal Accelerator

### Вимоги конкурсу:
- **D1 Retention**: ≥40%
- **D7 Retention**: ≥13%
- **Average Session**: ≥15 хв
- **eROAS**: ≥150%

### Обрана концепція: **Cosmic Survivors: Daily Arena**
- **Жанр**: Survivors-like (Bullet Heaven)
- **Камера**: Top-down
- **Арт стиль**: Cartoon Low-poly
- **Тема**: Sci-Fi Cute

## 📊 Ключові висновки з аналізу

1. **Survivors-like домінує ринок** (Brotato: 42% D1 retention)
2. **Top-down камера** використовують 45% топ ігор
3. **Cartoon/Low-poly стиль** зростає на 35% YoY
4. **Sci-Fi Cute тема** зростає на 37% YoY

## 🚀 Як використовувати

### Аналіз ринку (Python скрипти):
```bash
# Встановити залежності
pip3 install requests pandas

# Запустити аналіз
export SENSOR_TOWER_API_TOKEN='your_token_here'
python3 scripts/sensor_tower_v2.py
```

### Документація:
- `docs/GDD_Hero_Rush.md` - повний Game Design Document
- `analysis/Market_Trends_Analysis.md` - детальний аналіз трендів

## 📅 План розробки (30 днів)

### Week 1: Core Systems
- Auto-battle система
- Базові вороги (10 типів)
- UI та навігація

### Week 2: Content
- 30+ upgrades з синергіями
- Boss fights
- Sound effects

### Week 3: Meta & Polish
- Meta-progression
- Daily challenges
- Анімації та ефекти

### Week 4: Monetization
- Ad integration
- IAP setup
- Balance testing
- Store listing

## 💡 Наступні кроки

1. [ ] Створити Unity проект
2. [ ] Імплементувати core gameplay loop
3. [ ] Створити арт assets (low-poly sci-fi)
4. [ ] Інтегрувати аналітику
5. [ ] Підготувати store listing

## 📈 Очікувані метрики

- **D1**: 42-45%
- **D7**: 15-17%
- **D30**: 5-6%
- **Session**: 18-22 хв
- **ARPDAU**: $0.15-0.25
- **eROAS D7**: 160-180%

## 🛠️ Технології

- **Engine**: Unity 2022.3 LTS
- **Мова**: C#
- **Analytics**: Unity Analytics / GameAnalytics
- **Ads**: AppLovin MAX / IronSource
- **Backend**: Firebase (optional)

## 📞 Контакти

Проект для конкурсу Appodeal Accelerator 2025

---

*Створено з допомогою AI для швидкої розробки мобільної гри за 30 днів*