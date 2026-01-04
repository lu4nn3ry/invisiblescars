# 🌍 Sistema de Mundo Procedural - InvisibleScars

Sistema de geração de terreno procedural estilo Genshin Impact para Unity.

## 📁 Estrutura de Pastas

```
Assets/Scripts/ProceduralTerrain/
├── Biomes/                  # Sistema de biomas
│   ├── BiomeTypes.cs       # Enum e dados de biomas (20+ tipos)
│   └── BiomeManager.cs     # Gerenciador baseado em temperatura/umidade
│
├── Climate/                 # Sistema de clima
│   ├── ClimateTypes.cs     # WeatherType, Season, TimeOfDay
│   └── ClimateManager.cs   # Ciclo dia/noite, estações, tempo dinâmico
│
├── Structures/              # Estruturas naturais
│   ├── NaturalStructures.cs # 25+ tipos (árvores, rochas, vegetação)
│   └── StructureGenerator.cs # Geração por bioma
│
├── Buildings/               # Edifícios e construções
│   ├── BuildingTypes.cs    # 40+ tipos de edifícios
│   └── BuildingGenerator.cs # Geração procedural de casas, lojas, etc
│
├── Cities/                  # Cidades e assentamentos
│   ├── CityTypes.cs        # SettlementType, Road
│   └── CityManager.cs      # Geração de mundo com vilas, cidades, estradas
│
└── Core/                    # Scripts principais
    ├── ProceduralTerrainGenerator.cs
    ├── TerrainChunk.cs
    └── ProceduralPlayerController.cs
```

## 🎯 Status de Implementação

1. ✅ **Core** - Sistema base de terreno e chunks
2. ✅ **Biomes** - 20+ biomas (terrestres e aquáticos)
   - Floresta Tropical, Temperada, Taiga
   - Savana, Pradaria, Deserto
   - Tundra, Alpino
   - Oceano, Costa, Pântano, Manguezal
3. ✅ **Climate** - Sistema completo
   - Ciclo dia/noite (24h com sol/lua)
   - 4 estações com cores e temperaturas
   - 10 tipos de clima (chuva, neve, neblina, tempestade)
4. ✅ **Structures** - Estruturas naturais
   - Árvores: Carvalho, Pinheiro, Palmeira, Cerejeira, Salgueiro
   - Rochas: Pequenas, Médias, Grandes, Cristais
   - Vegetação: Arbustos, Flores, Cogumelos, Cactos
   - Especiais: Cavernas, Santuários, Ruínas
5. ✅ **Buildings** - Edifícios procedurais
   - Residências: Casas, Mansões, Cabanas, Chalés
   - Comércios: Lojas, Tavernas, Ferreiros
   - Serviços: Poços, Moinhos, Celeiros
   - Religiosos: Igrejas, Templos, Catedrais
   - Defesa: Torres, Muralhas, Portões
6. ✅ **Cities** - Sistema de assentamentos
   - Tipos: Aldeias, Vilas, Cidades, Capitais
   - Especiais: Portos, Fortalezas, Mosteiros
   - Rede de estradas conectando assentamentos

## 📊 Progresso Detalhado

- [x] Terreno procedural básico
- [x] Sistema de chunks com carregamento dinâmico
- [x] Vegetação básica (árvores, flores, grama)
- [x] Sistema de biomas completo (20 tipos)
- [x] Sistema de climas (10 tipos de tempo)
- [x] Ciclo dia/noite
- [x] 4 estações do ano
- [x] Estruturas naturais variadas (25+ tipos)
- [x] Edifícios procedurais (40+ tipos)
- [x] Sistema de cidades e assentamentos
- [x] Rede de estradas entre assentamentos

## 🎮 Como Usar

### Inicialização Automática
O sistema é inicializado automaticamente pelo `Start3DProceduralSetup.cs` quando a cena Start3D é carregada.

### Uso Manual
```csharp
// Criar managers
var biomeManager = gameObject.AddComponent<BiomeManager>();
var climateManager = gameObject.AddComponent<ClimateManager>();
var structureGenerator = gameObject.AddComponent<StructureGenerator>();
var cityManager = gameObject.AddComponent<CityManager>();

// Gerar mundo
cityManager.GenerateWorld();

// Obter bioma em posição
BiomeData biome = BiomeManager.Instance.GetBiome(x, z, height);

// Obter clima atual
WeatherType weather = ClimateManager.Instance.currentWeather;
```

## 🏛️ Estilos Arquitetônicos

| Estilo | Bioma | Características |
|--------|-------|-----------------|
| Medieval | Temperada, Pradaria | Telhados de duas águas, madeira e pedra |
| Asian | Qualquer | Telhados curvos azuis, detalhes vermelhos |
| Nordic | Taiga, Tundra | Madeira escura, construções robustas |
| Desert | Deserto | Paredes claras, detalhes azuis |
| Tropical | Floresta Tropical | Estruturas abertas, materiais naturais |
| Elven | Florestas | Brancos e verdes, orgânico |
| Dwarven | Alpino | Pedra pesada, fortalezas |
