using UnityEngine;
using ProceduralWorld.Biomes;

namespace ProceduralWorld.Climate
{
    /// <summary>
    /// Gerencia o sistema de clima dinâmico
    /// Controla ciclo dia/noite, estações e condições meteorológicas
    /// </summary>
    public class ClimateManager : MonoBehaviour
    {
        public static ClimateManager Instance { get; private set; }
        
        [Header("Time Settings")]
        public float gameTimeScale = 300f; // 1 segundo real = 5 minutos no jogo (ciclo dia/noite mais rápido)
        public float currentGameHour = 8f; // Hora atual (0-24) - começa de manhã
        public int currentDay = 1;
        
        [Header("Season Settings")]
        public Season currentSeason = Season.Spring;
        public int daysPerSeason = 5;  // Estações mudam a cada 5 dias de jogo
        
        [Header("Weather Settings")]
        public WeatherType currentWeather = WeatherType.Clear;
        [Range(0, 1)] public float weatherIntensity = 0f;
        public float weatherChangeCooldown = 60f; // segundos de jogo - clima muda a cada 1 minuto
        
        [Header("Environment References")]
        public Light sunLight;
        public Material skyboxMaterial;
        
        [Header("Current State (Read Only)")]
        [SerializeField] private TimeOfDay currentTimeOfDay;
        [SerializeField] private float currentTemperature;
        [SerializeField] private WeatherColors currentColors;
        
        private SeasonData[] seasons;
        private float lastWeatherChange;
        private float targetFogDensity;
        
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                InitializeSeasons();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        void Start()
        {
            if (sunLight == null)
            {
                // Tenta encontrar luz direcional
                sunLight = FindDirectionalLight();
            }
            
            UpdateEnvironment();
        }
        
        Light FindDirectionalLight()
        {
            foreach (Light light in FindObjectsOfType<Light>())
            {
                if (light.type == LightType.Directional)
                    return light;
            }
            
            // Cria uma se não existir
            GameObject sunObj = new GameObject("Sun");
            Light sun = sunObj.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            sunObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            return sun;
        }
        
        void InitializeSeasons()
        {
            seasons = new SeasonData[]
            {
                new SeasonData(Season.Spring),
                new SeasonData(Season.Summer),
                new SeasonData(Season.Autumn),
                new SeasonData(Season.Winter)
            };
        }
        
        void Update()
        {
            UpdateTime();
            UpdateWeather();
            UpdateEnvironment();
        }
        
        void UpdateTime()
        {
            // Avança o tempo do jogo
            float deltaGameTime = Time.deltaTime * gameTimeScale / 3600f; // Converte para horas
            currentGameHour += deltaGameTime;
            
            // Novo dia
            if (currentGameHour >= 24f)
            {
                currentGameHour -= 24f;
                currentDay++;
                
                // Nova estação
                if (currentDay > daysPerSeason)
                {
                    currentDay = 1;
                    currentSeason = (Season)(((int)currentSeason + 1) % 4);
                }
            }
            
            // Atualiza período do dia
            currentTimeOfDay = GetTimeOfDay(currentGameHour);
        }
        
        TimeOfDay GetTimeOfDay(float hour)
        {
            SeasonData season = GetCurrentSeasonData();
            
            if (hour < season.dawnHour - 1f) return TimeOfDay.Night;
            if (hour < season.dawnHour + 1f) return TimeOfDay.Dawn;
            if (hour < 12f) return TimeOfDay.Morning;
            if (hour < 14f) return TimeOfDay.Noon;
            if (hour < season.duskHour - 2f) return TimeOfDay.Afternoon;
            if (hour < season.duskHour) return TimeOfDay.Sunset;
            if (hour < 22f) return TimeOfDay.Evening;
            return TimeOfDay.Night;
        }
        
        void UpdateWeather()
        {
            float gameTime = currentDay * 24f + currentGameHour;
            
            // Verifica se pode mudar o clima
            if (gameTime - lastWeatherChange > weatherChangeCooldown / 3600f)
            {
                lastWeatherChange = gameTime;
                TryChangeWeather();
            }
            
            // Gradualmente ajusta intensidade
            if (currentWeather == WeatherType.Clear)
            {
                weatherIntensity = Mathf.MoveTowards(weatherIntensity, 0f, Time.deltaTime * 0.1f);
            }
        }
        
        void TryChangeWeather()
        {
            SeasonData season = GetCurrentSeasonData();
            float roll = Random.value;
            
            // Se já está com clima ruim, chance de melhorar
            if (currentWeather != WeatherType.Clear)
            {
                if (roll < 0.4f)
                {
                    SetWeather(WeatherType.Clear);
                    return;
                }
            }
            
            // Chance de chuva
            if (roll < season.rainChance)
            {
                // Chance de tempestade durante chuva
                if (Random.value < season.stormChance / season.rainChance)
                    SetWeather(WeatherType.Storm);
                else
                    SetWeather(WeatherType.Rain);
                return;
            }
            
            // Chance de neve (se temperatura permitir)
            if (currentTemperature < 5f && roll < season.snowChance)
            {
                if (Random.value < 0.3f)
                    SetWeather(WeatherType.Blizzard);
                else
                    SetWeather(WeatherType.Snow);
                return;
            }
            
            // Chance de neblina
            if (roll < season.fogChance && (currentTimeOfDay == TimeOfDay.Dawn || currentTimeOfDay == TimeOfDay.Night))
            {
                SetWeather(WeatherType.Fog);
                return;
            }
            
            // Céu limpo ou nublado
            if (roll < 0.3f)
                SetWeather(WeatherType.Cloudy);
        }
        
        public void SetWeather(WeatherType weather, float intensity = -1f)
        {
            currentWeather = weather;
            
            if (intensity < 0)
            {
                // Intensidade aleatória baseada no clima
                switch (weather)
                {
                    case WeatherType.Clear:
                        weatherIntensity = 0f;
                        break;
                    case WeatherType.Cloudy:
                        weatherIntensity = Random.Range(0.2f, 0.5f);
                        break;
                    case WeatherType.Rain:
                        weatherIntensity = Random.Range(0.3f, 0.8f);
                        break;
                    case WeatherType.Storm:
                        weatherIntensity = Random.Range(0.7f, 1f);
                        break;
                    case WeatherType.Snow:
                        weatherIntensity = Random.Range(0.3f, 0.7f);
                        break;
                    case WeatherType.Fog:
                        weatherIntensity = Random.Range(0.5f, 0.9f);
                        break;
                    default:
                        weatherIntensity = Random.Range(0.4f, 0.8f);
                        break;
                }
            }
            else
            {
                weatherIntensity = intensity;
            }
        }
        
        void UpdateEnvironment()
        {
            SeasonData season = GetCurrentSeasonData();
            
            // Calcula temperatura atual
            float baseTemp = season.baseTemperature;
            float hourFactor = Mathf.Sin((currentGameHour - 6f) * Mathf.PI / 12f); // Pico às 14h
            currentTemperature = baseTemp + hourFactor * season.temperatureVariation * 0.5f;
            
            // Obtém cores para o clima/hora atual
            currentColors = WeatherColors.GetForWeather(currentWeather, currentTimeOfDay);
            
            // Aplica cores ao ambiente
            ApplyEnvironmentColors();
            
            // Atualiza rotação do sol
            UpdateSunPosition();
        }
        
        void ApplyEnvironmentColors()
        {
            if (currentColors == null) return;
            
            // Luz do sol
            if (sunLight != null)
            {
                sunLight.color = currentColors.sunColor;
                sunLight.intensity = currentColors.sunIntensity;
            }
            
            // Luz ambiente
            RenderSettings.ambientLight = currentColors.ambientColor;
            RenderSettings.ambientSkyColor = currentColors.skyColor;
            
            // Neblina
            RenderSettings.fog = currentColors.fogDensity > 0.005f;
            if (RenderSettings.fog)
            {
                targetFogDensity = currentColors.fogDensity * weatherIntensity;
                RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, targetFogDensity, Time.deltaTime);
                RenderSettings.fogColor = currentColors.fogColor;
            }
            
            // Skybox (se disponível)
            if (skyboxMaterial != null)
            {
                skyboxMaterial.SetColor("_Tint", currentColors.skyColor);
            }
            else
            {
                Camera.main.backgroundColor = currentColors.skyColor;
            }
        }
        
        void UpdateSunPosition()
        {
            if (sunLight == null) return;
            
            SeasonData season = GetCurrentSeasonData();
            
            // Calcula ângulo do sol baseado na hora
            float dayProgress = (currentGameHour - season.dawnHour) / (season.duskHour - season.dawnHour);
            dayProgress = Mathf.Clamp01(dayProgress);
            
            // Sol nasce no leste, se põe no oeste
            float sunAngle = Mathf.Lerp(-80f, 260f, dayProgress);
            float sunHeight = Mathf.Sin(dayProgress * Mathf.PI) * 70f + 10f;
            
            // À noite, lua
            if (currentTimeOfDay == TimeOfDay.Night || currentTimeOfDay == TimeOfDay.Evening)
            {
                float nightProgress = currentGameHour > 20f ? (currentGameHour - 20f) / 10f : (currentGameHour + 4f) / 10f;
                sunAngle = Mathf.Lerp(-80f, 260f, nightProgress);
                sunHeight = Mathf.Sin(nightProgress * Mathf.PI) * 50f + 10f;
            }
            
            sunLight.transform.rotation = Quaternion.Euler(sunHeight, sunAngle, 0f);
        }
        
        public SeasonData GetCurrentSeasonData()
        {
            return seasons[(int)currentSeason];
        }
        
        /// <summary>
        /// Obtém a temperatura em uma posição do mundo (considera bioma)
        /// </summary>
        public float GetTemperatureAt(Vector3 worldPos)
        {
            float baseTemp = currentTemperature;
            
            // Modifica baseado no bioma
            if (BiomeManager.Instance != null)
            {
                float biomeTemp = BiomeManager.Instance.GetTemperature(worldPos.x, worldPos.z);
                baseTemp = Mathf.Lerp(baseTemp - 10f, baseTemp + 10f, biomeTemp);
            }
            
            // Altitude reduz temperatura
            baseTemp -= worldPos.y * 0.3f;
            
            return baseTemp;
        }
        
        /// <summary>
        /// Verifica se deveria nevar em uma posição
        /// </summary>
        public bool ShouldSnowAt(Vector3 worldPos)
        {
            if (currentWeather != WeatherType.Snow && currentWeather != WeatherType.Blizzard)
                return false;
            
            return GetTemperatureAt(worldPos) < 2f;
        }
        
        /// <summary>
        /// Verifica se deveria chover em uma posição
        /// </summary>
        public bool ShouldRainAt(Vector3 worldPos)
        {
            if (currentWeather != WeatherType.Rain && currentWeather != WeatherType.Storm)
                return false;
            
            // Não chove em desertos
            if (BiomeManager.Instance != null)
            {
                float humidity = BiomeManager.Instance.GetHumidity(worldPos.x, worldPos.z);
                return humidity > 0.2f;
            }
            
            return true;
        }
    }
}
