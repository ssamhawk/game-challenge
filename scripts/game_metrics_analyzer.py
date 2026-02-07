#!/usr/bin/env python3
"""
Детальний аналізатор метрик для мобільних ігор
Фокус на пошуку ігор-еталонів для Appodeal Accelerator
"""

import requests
import json
import pandas as pd
from datetime import datetime, timedelta
from typing import Dict, List, Tuple
import os

class GameMetricsAnalyzer:
    """Розширений аналіз метрик для конкурсу"""

    def __init__(self, api_token: str):
        self.api_token = api_token
        self.base_url = "https://api.sensortower.com/v1"
        self.headers = {
            "Authorization": f"Bearer {api_token}",
            "Content-Type": "application/json"
        }

    def analyze_game_patterns(self, app_ids: List[str]) -> pd.DataFrame:
        """
        Детальний аналіз патернів успішних ігор

        Args:
            app_ids: Список ID ігор для аналізу
        """
        data = []

        for app_id in app_ids:
            # Отримуємо всі метрики
            metrics = self._get_full_metrics(app_id)

            if metrics:
                data.append(metrics)

        df = pd.DataFrame(data)
        return df

    def _get_full_metrics(self, app_id: str) -> Dict:
        """Отримати повний набір метрик для гри"""

        # Основні метрики
        endpoint = f"{self.base_url}/apps/ios/{app_id}/metrics"

        try:
            response = requests.get(endpoint, headers=self.headers)
            response.raise_for_status()
            data = response.json()

            metrics = {
                "app_id": app_id,
                "name": data.get("app_name"),
                "d1_retention": data.get("retention", {}).get("day_1"),
                "d7_retention": data.get("retention", {}).get("day_7"),
                "d30_retention": data.get("retention", {}).get("day_30"),
                "avg_session_length": data.get("engagement", {}).get("avg_session_length_minutes"),
                "sessions_per_day": data.get("engagement", {}).get("sessions_per_day"),
                "arpdau": data.get("monetization", {}).get("arpdau"),
                "conversion_rate": data.get("monetization", {}).get("conversion_rate"),
                "downloads": data.get("downloads", {}).get("total_downloads"),
                "revenue": data.get("revenue", {}).get("total_revenue")
            }

            return metrics

        except Exception as e:
            print(f"Помилка для {app_id}: {e}")
            return {}

    def find_optimal_mechanics(self) -> Dict:
        """
        Знайти оптимальні механіки на основі топ performers
        """

        # Категорії механік для аналізу
        mechanics = {
            "roguelike": ["slay the spire", "hades", "dead cells", "vampire survivors"],
            "idle": ["idle heroes", "afk arena", "idle miner tycoon"],
            "puzzle": ["candy crush", "royal match", "project makeover"],
            "merge": ["merge dragons", "merge mansion", "evermerge"],
            "hypercasual": ["helix jump", "stack ball", "jelly shift"]
        }

        results = {}

        for mechanic, games in mechanics.items():
            print(f"\n🎮 Аналізую механіку: {mechanic.upper()}")

            mechanic_data = []

            for game_name in games:
                # Пошук гри
                search_endpoint = f"{self.base_url}/apps/search"
                params = {"search_term": game_name, "platform": "unified"}

                try:
                    response = requests.get(search_endpoint, headers=self.headers, params=params)
                    response.raise_for_status()
                    apps = response.json().get("apps", [])

                    if apps:
                        app = apps[0]
                        metrics = self._get_full_metrics(app["app_id"])
                        if metrics:
                            mechanic_data.append(metrics)

                except Exception as e:
                    continue

            if mechanic_data:
                # Рахуємо середні метрики
                df = pd.DataFrame(mechanic_data)

                results[mechanic] = {
                    "avg_d1": df["d1_retention"].mean(),
                    "avg_d7": df["d7_retention"].mean(),
                    "avg_session": df["avg_session_length"].mean(),
                    "avg_sessions_per_day": df["sessions_per_day"].mean(),
                    "sample_size": len(df)
                }

        return results

    def generate_game_concept(self, target_metrics: Dict) -> Dict:
        """
        Генерація концепції гри на основі цільових метрик

        Args:
            target_metrics: Цільові показники (D1, D7, session_length)
        """

        # Аналізуємо які механіки найкраще підходять
        mechanics_analysis = self.find_optimal_mechanics()

        # Фільтруємо механіки за цільовими метриками
        suitable_mechanics = []

        for mechanic, metrics in mechanics_analysis.items():
            if (metrics["avg_d1"] >= target_metrics.get("d1", 30) and
                metrics["avg_d7"] >= target_metrics.get("d7", 12) and
                metrics["avg_session"] >= target_metrics.get("session", 10)):

                suitable_mechanics.append({
                    "mechanic": mechanic,
                    "score": (metrics["avg_d1"] * 0.3 +
                             metrics["avg_d7"] * 0.4 +
                             metrics["avg_session"] * 0.3)
                })

        # Сортуємо за скором
        suitable_mechanics.sort(key=lambda x: x["score"], reverse=True)

        if suitable_mechanics:
            best_mechanic = suitable_mechanics[0]["mechanic"]

            # Генеруємо концепцію на основі кращої механіки
            concept = self._create_concept(best_mechanic, mechanics_analysis[best_mechanic])
            return concept

        return {"error": "Не знайдено підходящих механік"}

    def _create_concept(self, mechanic: str, metrics: Dict) -> Dict:
        """Створити детальну концепцію гри"""

        concepts = {
            "roguelike": {
                "name": "Dungeon Rush: Daily Challenge",
                "core_loop": "Quick 5-min roguelike runs with auto-battle",
                "features": [
                    "Auto-battle з tactical pauses",
                    "50+ upgrades з синергіями",
                    "Daily challenge mode",
                    "Meta-progression (permanent upgrades)",
                    "Simple 1-button control"
                ],
                "monetization": [
                    "Rewarded ads: extra life",
                    "Rewarded ads: reroll shop",
                    "IAP: Starter pack $1.99",
                    "IAP: Remove ads $4.99",
                    "IAP: Premium currency для unlocks"
                ],
                "development_priority": [
                    "Week 1: Core combat loop + 10 enemies",
                    "Week 2: 30 upgrades + synergies",
                    "Week 3: Meta progression + daily mode",
                    "Week 4: Polish + monetization"
                ]
            },
            "idle": {
                "name": "Idle Arena: Auto Legends",
                "core_loop": "Idle progression + active 90-sec arena battles",
                "features": [
                    "Idle gold generation",
                    "Active PvE arena battles",
                    "Hero collection (15 heroes)",
                    "Equipment crafting",
                    "Guild/clan system (fake)"
                ],
                "monetization": [
                    "Rewarded ads: 2x idle rewards",
                    "Rewarded ads: extra arena ticket",
                    "IAP: VIP subscription $4.99/month",
                    "IAP: Hero packs",
                    "IAP: Speed-up timers"
                ],
                "development_priority": [
                    "Week 1: Idle economy + UI",
                    "Week 2: Battle system + 5 heroes",
                    "Week 3: Progression + equipment",
                    "Week 4: Polish + fake multiplayer"
                ]
            },
            "puzzle": {
                "name": "Puzzle Quest: Daily Brain",
                "core_loop": "Daily puzzle + streak system + collection",
                "features": [
                    "Unique daily puzzles",
                    "Streak rewards",
                    "Hint system",
                    "Collection meta-game",
                    "Social sharing"
                ],
                "monetization": [
                    "Rewarded ads: hints",
                    "Rewarded ads: skip puzzle",
                    "IAP: Premium hints pack",
                    "IAP: Unlock all collections",
                    "IAP: Remove ads"
                ],
                "development_priority": [
                    "Week 1: Core puzzle mechanic",
                    "Week 2: 100 puzzle variations",
                    "Week 3: Meta systems + streaks",
                    "Week 4: Polish + social features"
                ]
            }
        }

        if mechanic in concepts:
            concept = concepts[mechanic]
            concept["expected_metrics"] = {
                "d1": f"{metrics['avg_d1']:.1f}%",
                "d7": f"{metrics['avg_d7']:.1f}%",
                "session": f"{metrics['avg_session']:.1f} min",
                "sessions_per_day": f"{metrics['avg_sessions_per_day']:.1f}"
            }
            return concept

        return {"error": f"Концепція для {mechanic} не знайдена"}


def main():
    """Головна функція аналізу"""

    api_token = os.getenv("SENSOR_TOWER_API_TOKEN")

    if not api_token:
        print("⚠️ Встановіть SENSOR_TOWER_API_TOKEN")
        return

    analyzer = GameMetricsAnalyzer(api_token)

    print("=" * 70)
    print("🎯 ДЕТАЛЬНИЙ АНАЛІЗ ДЛЯ APPODEAL ACCELERATOR")
    print("=" * 70)

    # Цільові метрики для publishing
    target_metrics = {
        "d1": 40,  # ≥40% для publishing
        "d7": 13,  # ≥13% для publishing
        "session": 15  # ≥15 хв для publishing
    }

    print(f"""
    📊 Цільові метрики для publishing:
    • D1 Retention: ≥{target_metrics['d1']}%
    • D7 Retention: ≥{target_metrics['d7']}%
    • Session Length: ≥{target_metrics['session']} хв
    """)

    # Генеруємо оптимальну концепцію
    print("\n🚀 Генерую оптимальну концепцію гри...")
    concept = analyzer.generate_game_concept(target_metrics)

    if "error" not in concept:
        print(f"""
    ✅ РЕКОМЕНДОВАНА КОНЦЕПЦІЯ:

    Назва: {concept['name']}
    Core Loop: {concept['core_loop']}

    📱 Основні фічі:""")
        for feature in concept['features']:
            print(f"    • {feature}")

        print("\n    💰 Монетизація:")
        for mon in concept['monetization']:
            print(f"    • {mon}")

        print("\n    📅 План розробки (30 днів):")
        for priority in concept['development_priority']:
            print(f"    • {priority}")

        print(f"""
    📈 Очікувані метрики:
    • D1: {concept['expected_metrics']['d1']}
    • D7: {concept['expected_metrics']['d7']}
    • Session: {concept['expected_metrics']['session']}
    • Sessions/Day: {concept['expected_metrics']['sessions_per_day']}
        """)

    # Додаткові рекомендації
    print("""
    ⚡ КРИТИЧНІ ФАКТОРИ УСПІХУ:

    1. FTUE (First Time User Experience):
       • Перша перемога за 30 секунд
       • Ніяких текстових туторіалів
       • Візуальні підказки only

    2. Session Length Hacks:
       • "Just one more" механіка
       • Near-miss психологія
       • Progressive difficulty

    3. Retention Boosters:
       • Daily login rewards
       • Streak system
       • Time-limited events (fake)

    4. Monetization Balance:
       • NO forced ads перші 2 дні
       • Rewarded ads only
       • First purchase за $0.99-1.99

    5. UA Readiness:
       • Icon A/B test ready
       • Screenshots оптимізовані
       • Store listing ASO
    """)


if __name__ == "__main__":
    main()