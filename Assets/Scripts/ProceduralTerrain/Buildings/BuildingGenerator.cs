using UnityEngine;
using System.Collections.Generic;

namespace ProceduralWorld.Buildings
{
    /// <summary>
    /// Gera edifícios proceduralmente
    /// Cria casas, lojas, igrejas e outras estruturas
    /// </summary>
    public class BuildingGenerator : MonoBehaviour
    {
        public static BuildingGenerator Instance { get; private set; }
        
        [Header("Generation Settings")]
        public int worldSeed = 12345;
        public ArchitecturalStyle defaultStyle = ArchitecturalStyle.Medieval;
        
        [Header("Building Quality")]
        [Range(4, 32)] public int wallSegments = 8;
        [Range(0, 1)] public float detailLevel = 0.5f;
        
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// Cria um edifício em uma posição
        /// </summary>
        public GameObject CreateBuilding(BuildingData data, Vector3 position, Quaternion rotation)
        {
            GameObject building = new GameObject(data.displayName);
            building.transform.position = position;
            building.transform.rotation = rotation;
            
            // Determina tamanho
            Vector3 size = new Vector3(
                Random.Range(data.minSize.x, data.maxSize.x),
                Random.Range(data.minSize.y, data.maxSize.y),
                Random.Range(data.minSize.z, data.maxSize.z)
            );
            
            int floors = Random.Range(data.minFloors, data.maxFloors + 1);
            
            // Cria componentes do edifício baseado no tipo
            switch (data.type)
            {
                case BuildingType.SmallHouse:
                case BuildingType.MediumHouse:
                case BuildingType.LargeHouse:
                case BuildingType.Cottage:
                    CreateHouse(building, data, size, floors);
                    break;
                    
                case BuildingType.Hut:
                case BuildingType.Cabin:
                    CreateCabin(building, data, size);
                    break;
                    
                case BuildingType.Shop:
                case BuildingType.Tavern:
                case BuildingType.Blacksmith:
                    CreateShop(building, data, size, floors);
                    break;
                    
                case BuildingType.Inn:
                    CreateInn(building, data, size, floors);
                    break;
                    
                case BuildingType.Church:
                case BuildingType.Temple:
                    CreateReligiousBuilding(building, data, size);
                    break;
                    
                case BuildingType.WatchTower:
                    CreateTower(building, data, size);
                    break;
                    
                case BuildingType.Windmill:
                    CreateWindmill(building, data, size);
                    break;
                    
                case BuildingType.WaterWell:
                    CreateWell(building, data, size);
                    break;
                    
                case BuildingType.Fountain:
                    CreateFountain(building, data, size);
                    break;
                    
                default:
                    CreateGenericBuilding(building, data, size, floors);
                    break;
            }
            
            return building;
        }
        
        void CreateHouse(GameObject parent, BuildingData data, Vector3 size, int floors)
        {
            float floorHeight = size.y / floors;
            
            // Base/Fundação
            CreateFoundation(parent, data, size);
            
            // Paredes por andar
            for (int floor = 0; floor < floors; floor++)
            {
                float yOffset = floor * floorHeight;
                CreateWalls(parent, data, new Vector3(size.x, floorHeight, size.z), yOffset);
                
                // Janelas
                if (detailLevel > 0.3f)
                {
                    CreateWindows(parent, data, new Vector3(size.x, floorHeight, size.z), yOffset);
                }
            }
            
            // Porta
            CreateDoor(parent, data, size);
            
            // Telhado
            CreateRoof(parent, data, size, floors * floorHeight);
            
            // Chaminé (opcional)
            if (Random.value > 0.5f && detailLevel > 0.5f)
            {
                CreateChimney(parent, data, size, floors * floorHeight);
            }
        }
        
        void CreateCabin(GameObject parent, BuildingData data, Vector3 size)
        {
            // Cabana simples com telhado cônico ou plano
            CreateWalls(parent, data, size, 0);
            CreateDoor(parent, data, size);
            
            // Telhado simples
            GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Roof";
            roof.transform.SetParent(parent.transform);
            roof.transform.localPosition = new Vector3(0, size.y + 0.5f, 0);
            roof.transform.localScale = new Vector3(size.x * 1.2f, 1f, size.z * 1.2f);
            roof.transform.localRotation = Quaternion.Euler(0, 45, 0);
            
            ApplyMaterial(roof, data.roofColor);
        }
        
        void CreateShop(GameObject parent, BuildingData data, Vector3 size, int floors)
        {
            CreateHouse(parent, data, size, floors);
            
            // Adiciona toldo na frente
            if (detailLevel > 0.4f)
            {
                GameObject awning = GameObject.CreatePrimitive(PrimitiveType.Cube);
                awning.name = "Awning";
                awning.transform.SetParent(parent.transform);
                awning.transform.localPosition = new Vector3(0, size.y / floors * 0.7f, size.z / 2 + 0.5f);
                awning.transform.localScale = new Vector3(size.x * 0.6f, 0.1f, 1.5f);
                awning.transform.localRotation = Quaternion.Euler(15, 0, 0);
                
                // Cor do toldo variada
                Color awningColor = new Color(
                    Random.Range(0.3f, 0.8f),
                    Random.Range(0.2f, 0.6f),
                    Random.Range(0.1f, 0.4f)
                );
                ApplyMaterial(awning, awningColor);
            }
            
            // Placa
            if (detailLevel > 0.6f)
            {
                CreateSign(parent, data, size);
            }
        }
        
        void CreateInn(GameObject parent, BuildingData data, Vector3 size, int floors)
        {
            CreateHouse(parent, data, size, floors);
            
            // Varanda no segundo andar
            if (floors >= 2 && detailLevel > 0.5f)
            {
                float floorHeight = size.y / floors;
                
                GameObject balcony = GameObject.CreatePrimitive(PrimitiveType.Cube);
                balcony.name = "Balcony";
                balcony.transform.SetParent(parent.transform);
                balcony.transform.localPosition = new Vector3(0, floorHeight, size.z / 2 + 1f);
                balcony.transform.localScale = new Vector3(size.x * 0.5f, 0.2f, 2f);
                
                ApplyMaterial(balcony, data.trimColor);
                
                // Grades
                CreateBalconyRailing(parent, data, new Vector3(size.x * 0.5f, 1f, 2f), 
                    new Vector3(0, floorHeight + 0.5f, size.z / 2 + 1f));
            }
            
            // Placa de estalagem
            CreateSign(parent, data, size, "Inn");
        }
        
        void CreateReligiousBuilding(GameObject parent, BuildingData data, Vector3 size)
        {
            // Nave principal
            CreateWalls(parent, data, size, 0);
            
            // Torre/campanário
            Vector3 towerSize = new Vector3(size.x * 0.3f, size.y * 1.5f, size.z * 0.3f);
            GameObject tower = new GameObject("Tower");
            tower.transform.SetParent(parent.transform);
            tower.transform.localPosition = new Vector3(0, 0, -size.z / 2 + towerSize.z / 2);
            
            CreateWalls(tower, data, towerSize, 0);
            CreateSpire(tower, data, towerSize);
            
            // Telhado principal
            CreateRoof(parent, data, size, size.y, RoofType.Gabled);
            
            // Porta grande
            CreateDoor(parent, data, size, 1.5f);
            
            // Vitrais
            if (detailLevel > 0.5f)
            {
                CreateStainedGlassWindows(parent, data, size);
            }
        }
        
        void CreateTower(GameObject parent, BuildingData data, Vector3 size)
        {
            // Base circular/quadrada
            CreateCylindricalWalls(parent, data, size);
            
            // Plataforma no topo
            GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            platform.name = "Platform";
            platform.transform.SetParent(parent.transform);
            platform.transform.localPosition = new Vector3(0, size.y, 0);
            platform.transform.localScale = new Vector3(size.x * 1.3f, 0.3f, size.z * 1.3f);
            
            ApplyMaterial(platform, data.wallColor * 0.9f);
            
            // Ameias
            if (detailLevel > 0.4f)
            {
                CreateBattlements(parent, data, size);
            }
            
            // Porta
            CreateDoor(parent, data, new Vector3(size.x, size.y * 0.3f, size.z), 0.8f);
        }
        
        void CreateWindmill(GameObject parent, BuildingData data, Vector3 size)
        {
            // Base octogonal/cilíndrica
            CreateCylindricalWalls(parent, data, size);
            
            // Telhado cônico
            CreateConicalRoof(parent, data, size);
            
            // Pás do moinho
            GameObject axle = new GameObject("WindmillAxle");
            axle.transform.SetParent(parent.transform);
            axle.transform.localPosition = new Vector3(0, size.y * 0.7f, size.z / 2 + 0.5f);
            
            // Animação das pás
            var rotator = axle.AddComponent<SimpleRotator>();
            rotator.rotationSpeed = new Vector3(0, 0, 20f);
            
            // Cria 4 pás
            for (int i = 0; i < 4; i++)
            {
                GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
                blade.name = $"Blade_{i}";
                blade.transform.SetParent(axle.transform);
                blade.transform.localRotation = Quaternion.Euler(0, 0, i * 90);
                blade.transform.localPosition = Quaternion.Euler(0, 0, i * 90) * new Vector3(0, size.y * 0.4f, 0);
                blade.transform.localScale = new Vector3(0.3f, size.y * 0.8f, 0.1f);
                
                ApplyMaterial(blade, data.trimColor);
            }
            
            CreateDoor(parent, data, size);
        }
        
        void CreateWell(GameObject parent, BuildingData data, Vector3 size)
        {
            // Base circular
            GameObject baseRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseRing.name = "WellBase";
            baseRing.transform.SetParent(parent.transform);
            baseRing.transform.localPosition = new Vector3(0, size.y / 2, 0);
            baseRing.transform.localScale = new Vector3(size.x, size.y / 2, size.z);
            
            ApplyMaterial(baseRing, data.wallColor);
            
            // Interior escuro (água)
            GameObject water = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            water.name = "Water";
            water.transform.SetParent(parent.transform);
            water.transform.localPosition = new Vector3(0, 0.1f, 0);
            water.transform.localScale = new Vector3(size.x * 0.8f, 0.1f, size.z * 0.8f);
            
            ApplyMaterial(water, new Color(0.1f, 0.2f, 0.3f));
            
            // Estrutura de madeira (telhado + corda)
            if (detailLevel > 0.3f)
            {
                // Postes
                for (int i = 0; i < 2; i++)
                {
                    GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    post.name = $"Post_{i}";
                    post.transform.SetParent(parent.transform);
                    float side = i == 0 ? -1 : 1;
                    post.transform.localPosition = new Vector3(side * size.x / 2, size.y * 1.2f, 0);
                    post.transform.localScale = new Vector3(0.2f, size.y, 0.2f);
                    
                    ApplyMaterial(post, data.trimColor);
                }
                
                // Trave
                GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                beam.name = "Beam";
                beam.transform.SetParent(parent.transform);
                beam.transform.localPosition = new Vector3(0, size.y * 2.2f, 0);
                beam.transform.localRotation = Quaternion.Euler(0, 0, 90);
                beam.transform.localScale = new Vector3(0.15f, size.x * 0.8f, 0.15f);
                
                ApplyMaterial(beam, data.trimColor);
            }
        }
        
        void CreateFountain(GameObject parent, BuildingData data, Vector3 size)
        {
            // Bacia
            GameObject basin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            basin.name = "Basin";
            basin.transform.SetParent(parent.transform);
            basin.transform.localPosition = new Vector3(0, size.y * 0.3f, 0);
            basin.transform.localScale = new Vector3(size.x, size.y * 0.3f, size.z);
            
            ApplyMaterial(basin, data.wallColor);
            
            // Água
            GameObject water = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            water.name = "Water";
            water.transform.SetParent(parent.transform);
            water.transform.localPosition = new Vector3(0, size.y * 0.35f, 0);
            water.transform.localScale = new Vector3(size.x * 0.9f, 0.05f, size.z * 0.9f);
            
            ApplyMaterial(water, new Color(0.3f, 0.5f, 0.7f, 0.8f), true);
            
            // Pilar central
            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = "Pillar";
            pillar.transform.SetParent(parent.transform);
            pillar.transform.localPosition = new Vector3(0, size.y * 0.8f, 0);
            pillar.transform.localScale = new Vector3(size.x * 0.2f, size.y * 0.5f, size.z * 0.2f);
            
            ApplyMaterial(pillar, data.wallColor * 0.95f);
            
            // Topo decorativo
            GameObject top = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            top.name = "TopDecoration";
            top.transform.SetParent(parent.transform);
            top.transform.localPosition = new Vector3(0, size.y * 1.3f, 0);
            top.transform.localScale = new Vector3(size.x * 0.3f, size.y * 0.2f, size.z * 0.3f);
            
            ApplyMaterial(top, data.trimColor);
        }
        
        void CreateGenericBuilding(GameObject parent, BuildingData data, Vector3 size, int floors)
        {
            CreateHouse(parent, data, size, floors);
        }
        
        // Métodos auxiliares
        
        void CreateFoundation(GameObject parent, BuildingData data, Vector3 size)
        {
            GameObject foundation = GameObject.CreatePrimitive(PrimitiveType.Cube);
            foundation.name = "Foundation";
            foundation.transform.SetParent(parent.transform);
            foundation.transform.localPosition = new Vector3(0, 0.15f, 0);
            foundation.transform.localScale = new Vector3(size.x + 0.4f, 0.3f, size.z + 0.4f);
            
            ApplyMaterial(foundation, data.wallColor * 0.7f);
        }
        
        void CreateWalls(GameObject parent, BuildingData data, Vector3 size, float yOffset)
        {
            GameObject walls = GameObject.CreatePrimitive(PrimitiveType.Cube);
            walls.name = "Walls";
            walls.transform.SetParent(parent.transform);
            walls.transform.localPosition = new Vector3(0, yOffset + size.y / 2 + 0.3f, 0);
            walls.transform.localScale = size;
            
            ApplyMaterial(walls, data.wallColor);
        }
        
        void CreateCylindricalWalls(GameObject parent, BuildingData data, Vector3 size)
        {
            GameObject walls = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            walls.name = "Walls";
            walls.transform.SetParent(parent.transform);
            walls.transform.localPosition = new Vector3(0, size.y / 2, 0);
            walls.transform.localScale = new Vector3(size.x, size.y / 2, size.z);
            
            ApplyMaterial(walls, data.wallColor);
        }
        
        void CreateWindows(GameObject parent, BuildingData data, Vector3 size, float yOffset)
        {
            int windowsPerSide = Mathf.Max(1, Mathf.RoundToInt(size.x / 3));
            
            for (int side = 0; side < 4; side++)
            {
                for (int i = 0; i < windowsPerSide; i++)
                {
                    GameObject window = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    window.name = $"Window_{side}_{i}";
                    window.transform.SetParent(parent.transform);
                    
                    float spacing = size.x / (windowsPerSide + 1);
                    Vector3 pos = Vector3.zero;
                    Vector3 scale = new Vector3(0.8f, 1.2f, 0.1f);
                    
                    switch (side)
                    {
                        case 0: // Frente
                            pos = new Vector3(-size.x/2 + spacing * (i+1), yOffset + size.y/2 + 0.3f, size.z/2 + 0.05f);
                            break;
                        case 1: // Trás
                            pos = new Vector3(-size.x/2 + spacing * (i+1), yOffset + size.y/2 + 0.3f, -size.z/2 - 0.05f);
                            break;
                        case 2: // Direita
                            pos = new Vector3(size.x/2 + 0.05f, yOffset + size.y/2 + 0.3f, -size.z/2 + spacing * (i+1));
                            scale = new Vector3(0.1f, 1.2f, 0.8f);
                            break;
                        case 3: // Esquerda
                            pos = new Vector3(-size.x/2 - 0.05f, yOffset + size.y/2 + 0.3f, -size.z/2 + spacing * (i+1));
                            scale = new Vector3(0.1f, 1.2f, 0.8f);
                            break;
                    }
                    
                    window.transform.localPosition = pos;
                    window.transform.localScale = scale;
                    
                    // Vidro com transparência
                    ApplyMaterial(window, new Color(0.6f, 0.7f, 0.9f, 0.5f), true);
                }
            }
        }
        
        void CreateDoor(GameObject parent, BuildingData data, Vector3 size, float scale = 1f)
        {
            GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "Door";
            door.transform.SetParent(parent.transform);
            door.transform.localPosition = new Vector3(0, 1.2f * scale + 0.3f, size.z / 2 + 0.05f);
            door.transform.localScale = new Vector3(1.2f * scale, 2.4f * scale, 0.15f);
            
            ApplyMaterial(door, data.doorColor);
            
            // Moldura
            if (detailLevel > 0.5f)
            {
                GameObject frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
                frame.name = "DoorFrame";
                frame.transform.SetParent(parent.transform);
                frame.transform.localPosition = new Vector3(0, 1.2f * scale + 0.3f, size.z / 2 + 0.08f);
                frame.transform.localScale = new Vector3(1.5f * scale, 2.7f * scale, 0.1f);
                
                ApplyMaterial(frame, data.trimColor);
            }
        }
        
        enum RoofType { Flat, Gabled, Hipped, Conical }
        
        void CreateRoof(GameObject parent, BuildingData data, Vector3 size, float yOffset, RoofType type = RoofType.Gabled)
        {
            GameObject roof = new GameObject("Roof");
            roof.transform.SetParent(parent.transform);
            roof.transform.localPosition = new Vector3(0, yOffset + 0.3f, 0);
            
            switch (type)
            {
                case RoofType.Gabled:
                    // Telhado de duas águas usando cubos rotacionados
                    for (int i = 0; i < 2; i++)
                    {
                        GameObject roofPart = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        roofPart.name = $"RoofPart_{i}";
                        roofPart.transform.SetParent(roof.transform);
                        
                        float side = i == 0 ? -1 : 1;
                        float roofWidth = size.x * 0.6f;
                        float roofAngle = 35f;
                        
                        roofPart.transform.localPosition = new Vector3(side * size.x * 0.2f, size.y * 0.15f, 0);
                        roofPart.transform.localRotation = Quaternion.Euler(0, 0, side * roofAngle);
                        roofPart.transform.localScale = new Vector3(roofWidth, 0.2f, size.z * 1.1f);
                        
                        ApplyMaterial(roofPart, data.roofColor);
                    }
                    break;
                    
                case RoofType.Flat:
                    GameObject flatRoof = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    flatRoof.transform.SetParent(roof.transform);
                    flatRoof.transform.localScale = new Vector3(size.x * 1.1f, 0.3f, size.z * 1.1f);
                    ApplyMaterial(flatRoof, data.roofColor);
                    break;
            }
        }
        
        void CreateConicalRoof(GameObject parent, BuildingData data, Vector3 size)
        {
            // Usa cone procedural
            GameObject roof = CreateCone();
            roof.name = "ConicalRoof";
            roof.transform.SetParent(parent.transform);
            roof.transform.localPosition = new Vector3(0, size.y + size.y * 0.3f, 0);
            roof.transform.localScale = new Vector3(size.x * 1.2f, size.y * 0.6f, size.z * 1.2f);
            
            ApplyMaterial(roof, data.roofColor);
        }
        
        void CreateSpire(GameObject parent, BuildingData data, Vector3 size)
        {
            GameObject spire = CreateCone();
            spire.name = "Spire";
            spire.transform.SetParent(parent.transform);
            spire.transform.localPosition = new Vector3(0, size.y + size.y * 0.5f, 0);
            spire.transform.localScale = new Vector3(size.x * 0.8f, size.y * 1f, size.z * 0.8f);
            
            ApplyMaterial(spire, data.roofColor);
        }
        
        void CreateChimney(GameObject parent, BuildingData data, Vector3 size, float roofHeight)
        {
            GameObject chimney = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chimney.name = "Chimney";
            chimney.transform.SetParent(parent.transform);
            chimney.transform.localPosition = new Vector3(
                size.x * 0.3f * (Random.value > 0.5f ? 1 : -1),
                roofHeight + 1f,
                size.z * 0.2f * (Random.value > 0.5f ? 1 : -1)
            );
            chimney.transform.localScale = new Vector3(0.8f, 2f, 0.8f);
            
            ApplyMaterial(chimney, data.wallColor * 0.5f);
        }
        
        void CreateSign(GameObject parent, BuildingData data, Vector3 size, string text = "")
        {
            GameObject sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sign.name = "Sign";
            sign.transform.SetParent(parent.transform);
            sign.transform.localPosition = new Vector3(size.x / 2 + 0.8f, size.y * 0.6f, size.z / 2);
            sign.transform.localRotation = Quaternion.Euler(0, 90, 0);
            sign.transform.localScale = new Vector3(1.5f, 1f, 0.1f);
            
            ApplyMaterial(sign, data.trimColor);
            
            // Poste do sinal
            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            post.name = "SignPost";
            post.transform.SetParent(parent.transform);
            post.transform.localPosition = new Vector3(size.x / 2 + 0.8f, size.y * 0.3f, size.z / 2);
            post.transform.localScale = new Vector3(0.1f, size.y * 0.3f, 0.1f);
            
            ApplyMaterial(post, data.trimColor * 0.8f);
        }
        
        void CreateStainedGlassWindows(GameObject parent, BuildingData data, Vector3 size)
        {
            // Janela circular grande
            GameObject window = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            window.name = "StainedGlass";
            window.transform.SetParent(parent.transform);
            window.transform.localPosition = new Vector3(0, size.y * 0.7f, size.z / 2 + 0.05f);
            window.transform.localRotation = Quaternion.Euler(90, 0, 0);
            window.transform.localScale = new Vector3(size.x * 0.4f, 0.1f, size.x * 0.4f);
            
            // Cores variadas para vitral
            Color[] colors = { 
                new Color(0.8f, 0.2f, 0.2f, 0.7f),
                new Color(0.2f, 0.4f, 0.8f, 0.7f),
                new Color(0.8f, 0.7f, 0.2f, 0.7f)
            };
            ApplyMaterial(window, colors[Random.Range(0, colors.Length)], true);
        }
        
        void CreateBattlements(GameObject parent, BuildingData data, Vector3 size)
        {
            int count = 8;
            for (int i = 0; i < count; i++)
            {
                float angle = i * 360f / count;
                Vector3 offset = Quaternion.Euler(0, angle, 0) * new Vector3(size.x / 2, 0, 0);
                
                GameObject merlon = GameObject.CreatePrimitive(PrimitiveType.Cube);
                merlon.name = $"Merlon_{i}";
                merlon.transform.SetParent(parent.transform);
                merlon.transform.localPosition = new Vector3(offset.x, size.y + 0.5f, offset.z);
                merlon.transform.localScale = new Vector3(0.5f, 1f, 0.5f);
                
                ApplyMaterial(merlon, data.wallColor * 0.9f);
            }
        }
        
        void CreateBalconyRailing(GameObject parent, BuildingData data, Vector3 size, Vector3 position)
        {
            // Grade simples
            GameObject railing = GameObject.CreatePrimitive(PrimitiveType.Cube);
            railing.name = "Railing";
            railing.transform.SetParent(parent.transform);
            railing.transform.localPosition = position + new Vector3(0, size.y / 2, size.z / 2);
            railing.transform.localScale = new Vector3(size.x, 0.1f, 0.1f);
            
            ApplyMaterial(railing, data.trimColor);
        }
        
        void ApplyMaterial(GameObject obj, Color color, bool transparent = false)
        {
            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = color;
                
                if (transparent)
                {
                    mat.SetFloat("_Mode", 3);
                    mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    mat.SetInt("_ZWrite", 0);
                    mat.DisableKeyword("_ALPHATEST_ON");
                    mat.EnableKeyword("_ALPHABLEND_ON");
                    mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                    mat.renderQueue = 3000;
                }
                
                renderer.material = mat;
            }
        }
        
        GameObject CreateCone()
        {
            GameObject cone = new GameObject("Cone");
            MeshFilter mf = cone.AddComponent<MeshFilter>();
            MeshRenderer mr = cone.AddComponent<MeshRenderer>();
            
            Mesh mesh = new Mesh();
            int segments = 12;
            
            Vector3[] vertices = new Vector3[segments + 2];
            int[] triangles = new int[segments * 6];
            
            vertices[0] = Vector3.zero;
            vertices[segments + 1] = Vector3.up;
            
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                vertices[i + 1] = new Vector3(Mathf.Cos(angle) * 0.5f, 0, Mathf.Sin(angle) * 0.5f);
            }
            
            int ti = 0;
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                
                triangles[ti++] = 0;
                triangles[ti++] = next + 1;
                triangles[ti++] = i + 1;
                
                triangles[ti++] = i + 1;
                triangles[ti++] = next + 1;
                triangles[ti++] = segments + 1;
            }
            
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            
            mf.mesh = mesh;
            
            return cone;
        }
    }
    
    /// <summary>
    /// Componente auxiliar para rotação simples
    /// </summary>
    public class SimpleRotator : MonoBehaviour
    {
        public Vector3 rotationSpeed = new Vector3(0, 30, 0);
        
        void Update()
        {
            transform.Rotate(rotationSpeed * Time.deltaTime);
        }
    }
}
