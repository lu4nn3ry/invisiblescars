using UnityEngine;

namespace ProceduralWorld.Climate
{
    /// <summary>
    /// Tipos de clima/tempo que podem ocorrer
    /// </summary>
    public enum WeatherType
    {
        Clear,          // Céu limpo
        Cloudy,         // Nublado
        Overcast,       // Encoberto
        Rain,           // Chuva
        Storm,          // Tempestade
        Snow,           // Neve
        Blizzard,       // Nevasca
        Fog,            // Neblina
        Sandstorm,      // Tempestade de areia
        Hail            // Granizo
    }
    
    /// <summary>
    /// Estações do ano
    /// </summary>
    public enum Season
    {
        Spring,     // Primavera
        Summer,     // Verão
        Autumn,     // Outono
        Winter      // Inverno
    }
    
    /// <summary>
    /// Período do dia
    /// </summary>
    public enum TimeOfDay
    {
        Dawn,       // Amanhecer (5-7h)
        Morning,    // Manhã (7-12h)
        Noon,       // Meio-dia (12-14h)
        Afternoon,  // Tarde (14-17h)
        Sunset,     // Pôr do sol (17-19h)
        Evening,    // Noite (19-22h)
        Night,      // Madrugada (22-5h)
    }
    
    /// <summary>
    /// Configuração de cores para diferentes condições climáticas
    /// </summary>
    [System.Serializable]
    public class WeatherColors
    {
        public Color skyColor = new Color(0.5f, 0.7f, 1f);
        public Color ambientColor = new Color(0.8f, 0.8f, 0.85f);
        public Color sunColor = Color.white;
        public Color fogColor = new Color(0.7f, 0.75f, 0.8f);
        public float fogDensity = 0.01f;
        public float sunIntensity = 1f;
        
        public static WeatherColors GetForWeather(WeatherType weather, TimeOfDay time)
        {
            WeatherColors colors = new WeatherColors();
            
            // Base por período do dia
            switch (time)
            {
                case TimeOfDay.Dawn:
                    colors.skyColor = new Color(1f, 0.7f, 0.5f);
                    colors.sunColor = new Color(1f, 0.8f, 0.6f);
                    colors.ambientColor = new Color(0.7f, 0.6f, 0.5f);
                    colors.sunIntensity = 0.6f;
                    break;
                case TimeOfDay.Morning:
                    colors.skyColor = new Color(0.6f, 0.8f, 1f);
                    colors.sunColor = new Color(1f, 0.95f, 0.9f);
                    colors.ambientColor = new Color(0.75f, 0.75f, 0.8f);
                    colors.sunIntensity = 0.9f;
                    break;
                case TimeOfDay.Noon:
                    colors.skyColor = new Color(0.5f, 0.75f, 1f);
                    colors.sunColor = Color.white;
                    colors.ambientColor = new Color(0.85f, 0.85f, 0.9f);
                    colors.sunIntensity = 1.2f;
                    break;
                case TimeOfDay.Afternoon:
                    colors.skyColor = new Color(0.55f, 0.75f, 0.95f);
                    colors.sunColor = new Color(1f, 0.98f, 0.95f);
                    colors.ambientColor = new Color(0.8f, 0.8f, 0.85f);
                    colors.sunIntensity = 1f;
                    break;
                case TimeOfDay.Sunset:
                    colors.skyColor = new Color(1f, 0.5f, 0.3f);
                    colors.sunColor = new Color(1f, 0.6f, 0.3f);
                    colors.ambientColor = new Color(0.8f, 0.5f, 0.4f);
                    colors.sunIntensity = 0.7f;
                    break;
                case TimeOfDay.Evening:
                    colors.skyColor = new Color(0.2f, 0.2f, 0.4f);
                    colors.sunColor = new Color(0.4f, 0.4f, 0.6f);
                    colors.ambientColor = new Color(0.3f, 0.3f, 0.4f);
                    colors.sunIntensity = 0.2f;
                    break;
                case TimeOfDay.Night:
                    colors.skyColor = new Color(0.05f, 0.05f, 0.15f);
                    colors.sunColor = new Color(0.3f, 0.35f, 0.5f); // Luz da lua
                    colors.ambientColor = new Color(0.15f, 0.15f, 0.25f);
                    colors.sunIntensity = 0.1f;
                    break;
            }
            
            // Modificações por clima
            switch (weather)
            {
                case WeatherType.Cloudy:
                    colors.skyColor = Color.Lerp(colors.skyColor, new Color(0.6f, 0.65f, 0.7f), 0.5f);
                    colors.sunIntensity *= 0.7f;
                    break;
                case WeatherType.Overcast:
                    colors.skyColor = new Color(0.5f, 0.52f, 0.55f);
                    colors.sunIntensity *= 0.4f;
                    colors.fogDensity = 0.02f;
                    break;
                case WeatherType.Rain:
                    colors.skyColor = new Color(0.4f, 0.45f, 0.5f);
                    colors.fogColor = new Color(0.5f, 0.55f, 0.6f);
                    colors.sunIntensity *= 0.3f;
                    colors.fogDensity = 0.03f;
                    break;
                case WeatherType.Storm:
                    colors.skyColor = new Color(0.25f, 0.28f, 0.35f);
                    colors.ambientColor = new Color(0.3f, 0.3f, 0.35f);
                    colors.sunIntensity *= 0.15f;
                    colors.fogDensity = 0.04f;
                    break;
                case WeatherType.Snow:
                    colors.skyColor = new Color(0.7f, 0.75f, 0.8f);
                    colors.fogColor = new Color(0.9f, 0.92f, 0.95f);
                    colors.sunIntensity *= 0.6f;
                    colors.fogDensity = 0.025f;
                    break;
                case WeatherType.Fog:
                    colors.fogColor = new Color(0.75f, 0.78f, 0.8f);
                    colors.fogDensity = 0.08f;
                    colors.sunIntensity *= 0.5f;
                    break;
                case WeatherType.Sandstorm:
                    colors.skyColor = new Color(0.8f, 0.7f, 0.5f);
                    colors.fogColor = new Color(0.85f, 0.75f, 0.55f);
                    colors.fogDensity = 0.1f;
                    colors.sunIntensity *= 0.4f;
                    break;
            }
            
            return colors;
        }
    }
    
    /// <summary>
    /// Dados de configuração para uma estação
    /// </summary>
    [System.Serializable]
    public class SeasonData
    {
        public Season season;
        public string displayName;
        
        [Header("Temperature")]
        [Range(-20, 45)] public float baseTemperature = 20f;
        [Range(0, 20)] public float temperatureVariation = 10f;
        
        [Header("Weather Probabilities")]
        [Range(0, 1)] public float rainChance = 0.2f;
        [Range(0, 1)] public float snowChance = 0f;
        [Range(0, 1)] public float stormChance = 0.05f;
        [Range(0, 1)] public float fogChance = 0.1f;
        
        [Header("Day Length")]
        [Range(6, 18)] public float dawnHour = 6f;
        [Range(16, 22)] public float duskHour = 18f;
        
        [Header("Vegetation")]
        public Color grassTint = Color.white;
        public Color treeTint = Color.white;
        [Range(0, 1)] public float leafDensity = 1f;
        
        public SeasonData(Season s)
        {
            season = s;
            SetDefaults();
        }
        
        void SetDefaults()
        {
            switch (season)
            {
                case Season.Spring:
                    displayName = "Primavera";
                    baseTemperature = 18f;
                    temperatureVariation = 8f;
                    rainChance = 0.35f;
                    snowChance = 0.02f;
                    stormChance = 0.1f;
                    fogChance = 0.15f;
                    dawnHour = 5.5f;
                    duskHour = 18.5f;
                    grassTint = new Color(0.8f, 1f, 0.7f);
                    treeTint = new Color(0.7f, 1f, 0.6f);
                    leafDensity = 0.8f;
                    break;
                    
                case Season.Summer:
                    displayName = "Verão";
                    baseTemperature = 28f;
                    temperatureVariation = 8f;
                    rainChance = 0.15f;
                    snowChance = 0f;
                    stormChance = 0.1f;
                    fogChance = 0.05f;
                    dawnHour = 5f;
                    duskHour = 20f;
                    grassTint = new Color(0.9f, 1f, 0.6f);
                    treeTint = new Color(0.4f, 0.8f, 0.3f);
                    leafDensity = 1f;
                    break;
                    
                case Season.Autumn:
                    displayName = "Outono";
                    baseTemperature = 15f;
                    temperatureVariation = 10f;
                    rainChance = 0.3f;
                    snowChance = 0.05f;
                    stormChance = 0.08f;
                    fogChance = 0.2f;
                    dawnHour = 6.5f;
                    duskHour = 17.5f;
                    grassTint = new Color(1f, 0.9f, 0.6f);
                    treeTint = new Color(1f, 0.6f, 0.2f);
                    leafDensity = 0.6f;
                    break;
                    
                case Season.Winter:
                    displayName = "Inverno";
                    baseTemperature = 5f;
                    temperatureVariation = 12f;
                    rainChance = 0.25f;
                    snowChance = 0.4f;
                    stormChance = 0.05f;
                    fogChance = 0.25f;
                    dawnHour = 7.5f;
                    duskHour = 16.5f;
                    grassTint = new Color(0.7f, 0.8f, 0.7f);
                    treeTint = new Color(0.5f, 0.5f, 0.4f);
                    leafDensity = 0.1f;
                    break;
            }
        }
    }
}
