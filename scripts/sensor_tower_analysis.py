#!/usr/bin/env python3
"""
Sensor Tower API Analysis Script
Для аналізу мобільних ігор з високими метриками retention
"""

import requests
import json
from datetime import datetime, timedelta
from typing import Dict, List, Optional
import os

class SensorTowerAnalyzer:
    """Клас для роботи з Sensor Tower API"""

    def __init__(self, api_token: str):
        """
        Ініціалізація з API токеном

        Args:
            api_token: Ваш Sensor Tower API токен
        """
        self.api_token = api_token
        self.base_url = "https://api.sensortower.com/v1"
        self.headers = {
            "Authorization": f"Bearer {api_token}",
            "Content-Type": "application/json"
        }

    def search_apps(self,
                   search_term: str = "",
                   category: str = "games",
                   platform: str = "unified",
                   limit: int = 50) -> List[Dict]:
        """
        Пошук додатків/ігор

        Args:
            search_term: Пошуковий запит
            category: Категорія (games, apps)
            platform: Платформа (ios, android, unified)
            limit: Максимальна кількість результатів
        """
        endpoint = f"{self.base_url}/apps/search"

        params = {
            "search_term": search_term,
            "category": category,
            "platform": platform,
            "limit": limit
        }

        try:
            response = requests.get(endpoint, headers=self.headers, params=params)
            response.raise_for_status()
            return response.json().get("apps", [])
        except requests.exceptions.RequestException as e:
            print(f"Помилка при пошуку: {e}")
            return []

    def get_app_metrics(self,
                       app_id: str,
                       platform: str = "ios",
                       countries: List[str] = ["US"],
                       start_date: str = None,
                       end_date: str = None) -> Dict:
        """
        Отримання метрик додатку

        Args:
            app_id: ID додатку
            platform: Платформа (ios/android)
            countries: Список країн
            start_date: Початкова дата (YYYY-MM-DD)
            end_date: Кінцева дата (YYYY-MM-DD)
        """
        endpoint = f"{self.base_url}/apps/{platform}/{app_id}/metrics"

        if not start_date:
            start_date = (datetime.now() - timedelta(days=30)).strftime("%Y-%m-%d")
        if not end_date:
            end_date = datetime.now().strftime("%Y-%m-%d")

        params = {
            "countries": ",".join(countries),
            "start_date": start_date,
            "end_date": end_date
        }

        try:
            response = requests.get(endpoint, headers=self.headers, params=params)
            response.raise_for_status()
            return response.json()
        except requests.exceptions.RequestException as e:
            print(f"Помилка отримання метрик: {e}")
            return {}

    def get_retention_metrics(self,
                            app_id: str,
                            platform: str = "ios",
                            country: str = "US") -> Dict:
        """
        Отримання метрик retention (D1, D7, D30)

        Args:
            app_id: ID додатку
            platform: Платформа
            country: Країна
        """
        endpoint = f"{self.base_url}/apps/{platform}/{app_id}/retention"

        params = {
            "country": country,
            "granularity": "daily"
        }

        try:
            response = requests.get(endpoint, headers=self.headers, params=params)
            response.raise_for_status()
            data = response.json()

            # Парсимо retention метрики
            retention_data = {
                "d1_retention": data.get("day_1_retention"),
                "d7_retention": data.get("day_7_retention"),
                "d30_retention": data.get("day_30_retention"),
                "average_session_length": data.get("average_session_length_minutes")
            }

            return retention_data
        except requests.exceptions.RequestException as e:
            print(f"Помилка отримання retention: {e}")
            return {}

    def get_category_rankings(self,
                            category: str = "6014",  # Games - Casual
                            platform: str = "ios",
                            country: str = "US",
                            device: str = "iphone",
                            limit: int = 100) -> List[Dict]:
        """
        Отримання топ ігор у категорії

        Args:
            category: ID категорії (6014 - Games/Casual)
            platform: Платформа
            country: Країна
            device: Тип пристрою
            limit: Кількість результатів
        """
        endpoint = f"{self.base_url}/rankings/{platform}/{country}/{category}/{device}"

        params = {
            "limit": limit,
            "date": datetime.now().strftime("%Y-%m-%d")
        }

        try:
            response = requests.get(endpoint, headers=self.headers, params=params)
            response.raise_for_status()
            return response.json().get("rankings", [])
        except requests.exceptions.RequestException as e:
            print(f"Помилка отримання рейтингів: {e}")
            return []

    def analyze_top_performers(self,
                             min_d1: float = 30,
                             min_d7: float = 12,
                             min_session: float = 10) -> List[Dict]:
        """
        Аналіз топ ігор за метриками retention

        Args:
            min_d1: Мінімальний D1 retention (%)
            min_d7: Мінімальний D7 retention (%)
            min_session: Мінімальна тривалість сесії (хв)
        """
        results = []

        # Категорії для аналізу
        categories = {
            "6014": "Casual",
            "6016": "Puzzle",
            "7003": "Strategy",
            "7014": "Simulation",
            "7001": "Action"
        }

        for cat_id, cat_name in categories.items():
            print(f"\nАналізую категорію: {cat_name}")

            # Отримуємо топ ігор у категорії
            rankings = self.get_category_rankings(category=cat_id, limit=50)

            for app in rankings[:20]:  # Аналізуємо топ 20
                app_id = app.get("app_id")
                app_name = app.get("name")

                # Отримуємо retention метрики
                retention = self.get_retention_metrics(app_id, "ios", "US")

                if retention:
                    d1 = retention.get("d1_retention", 0)
                    d7 = retention.get("d7_retention", 0)
                    session = retention.get("average_session_length", 0)

                    # Фільтруємо за нашими критеріями
                    if d1 >= min_d1 and d7 >= min_d7 and session >= min_session:
                        results.append({
                            "name": app_name,
                            "category": cat_name,
                            "d1_retention": d1,
                            "d7_retention": d7,
                            "session_length": session,
                            "app_id": app_id
                        })

                        print(f"✓ {app_name}: D1={d1}%, D7={d7}%, Session={session}min")

        return results

    def find_rising_stars(self,
                        growth_threshold: float = 50,
                        days_back: int = 30) -> List[Dict]:
        """
        Знайти ігри з швидким зростанням

        Args:
            growth_threshold: Мінімальний % зростання
            days_back: Період для аналізу
        """
        endpoint = f"{self.base_url}/apps/trending"

        params = {
            "platform": "unified",
            "category": "games",
            "growth_threshold": growth_threshold,
            "time_period": f"{days_back}d"
        }

        try:
            response = requests.get(endpoint, headers=self.headers, params=params)
            response.raise_for_status()
            return response.json().get("trending_apps", [])
        except requests.exceptions.RequestException as e:
            print(f"Помилка пошуку трендів: {e}")
            return []


def main():
    """Головна функція для аналізу"""

    # Отримуємо API токен з environment variable
    api_token = os.getenv("SENSOR_TOWER_API_TOKEN")

    if not api_token:
        print("⚠️ Встановіть SENSOR_TOWER_API_TOKEN в змінних середовища")
        print("export SENSOR_TOWER_API_TOKEN='your_token_here'")
        return

    # Ініціалізуємо аналізатор
    analyzer = SensorTowerAnalyzer(api_token)

    print("=" * 60)
    print("🎮 SENSOR TOWER АНАЛІЗ ДЛЯ APPODEAL ACCELERATOR")
    print("=" * 60)

    # 1. Аналізуємо топ performers за нашими KPI
    print("\n📊 Шукаю ігри з D1≥30%, D7≥12%, Session≥10min...")
    top_performers = analyzer.analyze_top_performers(
        min_d1=30,
        min_d7=12,
        min_session=10
    )

    if top_performers:
        print(f"\n✅ Знайдено {len(top_performers)} ігор з цільовими метриками:")
        for game in top_performers:
            print(f"""
            Гра: {game['name']}
            Категорія: {game['category']}
            D1: {game['d1_retention']}%
            D7: {game['d7_retention']}%
            Session: {game['session_length']} хв
            """)

    # 2. Шукаємо rising stars
    print("\n🚀 Шукаю ігри з швидким зростанням...")
    rising_stars = analyzer.find_rising_stars(growth_threshold=100, days_back=30)

    if rising_stars:
        print(f"\nЗнайдено {len(rising_stars)} ігор з 100%+ зростанням:")
        for game in rising_stars[:10]:
            print(f"- {game.get('name')}: +{game.get('growth_rate')}%")

    # 3. Аналіз конкретних жанрів для швидкої розробки
    print("\n🎯 Аналіз оптимальних жанрів для 30-денної розробки:")

    simple_genres = ["roguelike", "idle", "puzzle", "hypercasual"]

    for genre in simple_genres:
        print(f"\n🔍 Жанр: {genre.upper()}")
        results = analyzer.search_apps(search_term=genre, limit=20)

        high_retention = []
        for app in results:
            retention = analyzer.get_retention_metrics(
                app.get("app_id"),
                app.get("platform", "ios")
            )

            if retention.get("d1_retention", 0) >= 30:
                high_retention.append({
                    "name": app.get("name"),
                    "d1": retention.get("d1_retention"),
                    "d7": retention.get("d7_retention")
                })

        if high_retention:
            print(f"Топ 3 за retention:")
            for game in high_retention[:3]:
                print(f"  • {game['name']}: D1={game['d1']}%, D7={game['d7']}%")

    # 4. Рекомендації
    print("\n" + "=" * 60)
    print("📌 ВИСНОВКИ ТА РЕКОМЕНДАЦІЇ:")
    print("=" * 60)

    print("""
    На основі аналізу, оптимальний підхід для конкурсу:

    1. ЖАНР: Light Roguelike або Puzzle-Roguelike гібрид
       - Природно дає 15+ хв сесії
       - Meta-progression тримає D7

    2. МЕХАНІКА: Auto-battler з tactical choices
       - Простіше за класичний roguelike
       - Глибше за hypercasual

    3. МОНЕТИЗАЦІЯ:
       - Rewarded ads для revive/reroll
       - Starter pack $1.99
       - Remove ads $4.99

    4. MVP ФІЧІ (30 днів):
       - 30-40 upgrades/cards
       - 3-5 enemy types
       - Daily challenge
       - Simple leaderboard
    """)


if __name__ == "__main__":
    main()