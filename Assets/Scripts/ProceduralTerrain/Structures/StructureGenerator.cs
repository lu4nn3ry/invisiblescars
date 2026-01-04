using UnityEngine;
using ProceduralWorld.Biomes;

namespace ProceduralWorld.Structures
{
    /// <summary>
    /// Gera estruturas naturais proceduralmente
    /// Árvores, rochas, vegetação e formações geológicas
    /// </summary>
    public class StructureGenerator : MonoBehaviour
    {
        public static StructureGenerator Instance { get; private set; }
        
        [Header("Generation Settings")]
        public int worldSeed = 12345;
        
        [Header("Tree Generation")]
        public bool generateTrees = true;
        [Range(0, 1)] public float globalTreeDensity = 0.5f;
        
        [Header("Rock Generation")]
        public bool generateRocks = true;
        [Range(0, 1)] public float globalRockDensity = 0.3f;
        
        [Header("Vegetation Generation")]
        public bool generateVegetation = true;
        [Range(0, 1)] public float globalVegetationDensity = 0.5f;
        
        [Header("Special Structures")]
        public bool generateSpecialStructures = true;
        [Range(0, 1)] public float specialStructureChance = 0.1f;
        
        // Cache de estruturas
        private NaturalStructureData[] treeTypes;
        private NaturalStructureData[] rockTypes;
        private NaturalStructureData[] vegetationTypes;
        private NaturalStructureData[] specialTypes;
        
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                InitializeStructures();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        void InitializeStructures()
        {
            treeTypes = new NaturalStructureData[]
            {
                new NaturalStructureData(NaturalStructureType.OakTree),
                new NaturalStructureData(NaturalStructureType.PineTree),
                new NaturalStructureData(NaturalStructureType.BirchTree),
                new NaturalStructureData(NaturalStructureType.PalmTree),
                new NaturalStructureData(NaturalStructureType.CherryTree),
                new NaturalStructureData(NaturalStructureType.WillowTree)
            };
            
            rockTypes = new NaturalStructureData[]
            {
                new NaturalStructureData(NaturalStructureType.SmallRock),
                new NaturalStructureData(NaturalStructureType.MediumRock),
                new NaturalStructureData(NaturalStructureType.LargeRock),
                new NaturalStructureData(NaturalStructureType.Boulder),
                new NaturalStructureData(NaturalStructureType.Crystal)
            };
            
            vegetationTypes = new NaturalStructureData[]
            {
                new NaturalStructureData(NaturalStructureType.Bush),
                new NaturalStructureData(NaturalStructureType.FlowerPatch),
                new NaturalStructureData(NaturalStructureType.GrassTuft),
                new NaturalStructureData(NaturalStructureType.Mushroom),
                new NaturalStructureData(NaturalStructureType.Fern),
                new NaturalStructureData(NaturalStructureType.Cactus)
            };
            
            specialTypes = new NaturalStructureData[]
            {
                new NaturalStructureData(NaturalStructureType.Cave),
                new NaturalStructureData(NaturalStructureType.Shrine),
                new NaturalStructureData(NaturalStructureType.AncientRuins),
                new NaturalStructureData(NaturalStructureType.GiantTree)
            };
        }
        
        /// <summary>
        /// Gera estruturas para um chunk
        /// </summary>
        public void GenerateStructuresForChunk(Transform chunkParent, Vector2Int chunkCoord, int chunkSize, 
            System.Func<float, float, float> getHeight, System.Func<float, float, Vector3> getNormal)
        {
            Random.InitState(worldSeed + chunkCoord.x * 10000 + chunkCoord.y);
            
            float worldX = chunkCoord.x * chunkSize;
            float worldZ = chunkCoord.y * chunkSize;
            
            // Obtém bioma do centro do chunk
            BiomeData biome = null;
            if (BiomeManager.Instance != null)
            {
                float centerHeight = getHeight(worldX + chunkSize / 2f, worldZ + chunkSize / 2f);
                biome = BiomeManager.Instance.GetBiome(worldX + chunkSize / 2f, worldZ + chunkSize / 2f, centerHeight);
            }
            
            // Gera árvores
            if (generateTrees)
            {
                float treeDensity = globalTreeDensity * (biome?.treeDensity ?? 0.2f);
                GenerateStructureType(chunkParent, chunkCoord, chunkSize, treeTypes, treeDensity, 
                    getHeight, getNormal, biome);
            }
            
            // Gera rochas
            if (generateRocks)
            {
                float rockDensity = globalRockDensity * (biome?.rockDensity ?? 0.1f);
                GenerateStructureType(chunkParent, chunkCoord, chunkSize, rockTypes, rockDensity, 
                    getHeight, getNormal, biome);
            }
            
            // Gera vegetação
            if (generateVegetation)
            {
                float vegDensity = globalVegetationDensity * (biome?.grassDensity ?? 0.3f);
                GenerateStructureType(chunkParent, chunkCoord, chunkSize, vegetationTypes, vegDensity, 
                    getHeight, getNormal, biome);
            }
            
            // Gera estruturas especiais (raras)
            if (generateSpecialStructures && Random.value < specialStructureChance)
            {
                GenerateStructureType(chunkParent, chunkCoord, chunkSize, specialTypes, 0.01f, 
                    getHeight, getNormal, biome);
            }
        }
        
        void GenerateStructureType(Transform parent, Vector2Int chunkCoord, int chunkSize,
            NaturalStructureData[] structures, float baseDensity,
            System.Func<float, float, float> getHeight, System.Func<float, float, Vector3> getNormal,
            BiomeData biome)
        {
            float worldX = chunkCoord.x * chunkSize;
            float worldZ = chunkCoord.y * chunkSize;
            
            int attempts = Mathf.RoundToInt(chunkSize * chunkSize * baseDensity * 0.1f);
            
            for (int i = 0; i < attempts; i++)
            {
                float localX = Random.Range(0f, chunkSize);
                float localZ = Random.Range(0f, chunkSize);
                float posX = worldX + localX;
                float posZ = worldZ + localZ;
                
                float height = getHeight(posX, posZ);
                Vector3 normal = getNormal(posX, posZ);
                float slope = Vector3.Angle(normal, Vector3.up);
                
                // Seleciona tipo de estrutura
                NaturalStructureData selectedStructure = null;
                float totalWeight = 0f;
                
                foreach (var structure in structures)
                {
                    // Verifica condições
                    if (height < structure.minHeight || height > structure.maxHeight) continue;
                    if (slope > structure.maxSlope) continue;
                    if (biome != null && !structure.CanSpawnInBiome(biome.type)) continue;
                    
                    totalWeight += structure.spawnChance;
                }
                
                if (totalWeight <= 0) continue;
                
                float roll = Random.Range(0f, totalWeight);
                float cumulative = 0f;
                
                foreach (var structure in structures)
                {
                    if (height < structure.minHeight || height > structure.maxHeight) continue;
                    if (slope > structure.maxSlope) continue;
                    if (biome != null && !structure.CanSpawnInBiome(biome.type)) continue;
                    
                    cumulative += structure.spawnChance;
                    if (roll <= cumulative)
                    {
                        selectedStructure = structure;
                        break;
                    }
                }
                
                if (selectedStructure != null)
                {
                    CreateStructure(parent, selectedStructure, new Vector3(localX, height, localZ), normal, biome);
                }
            }
        }
        
        void CreateStructure(Transform parent, NaturalStructureData data, Vector3 localPos, Vector3 normal, BiomeData biome)
        {
            GameObject structure = new GameObject(data.displayName);
            structure.transform.SetParent(parent);
            structure.transform.localPosition = localPos;
            
            // Rotação baseada na normal do terreno + aleatoriedade
            Quaternion terrainAlign = Quaternion.FromToRotation(Vector3.up, Vector3.Lerp(Vector3.up, normal, 0.3f));
            Quaternion randomRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            structure.transform.localRotation = terrainAlign * randomRotation;
            
            // Tamanho aleatório
            Vector3 size = new Vector3(
                Random.Range(data.minSize.x, data.maxSize.x),
                Random.Range(data.minSize.y, data.maxSize.y),
                Random.Range(data.minSize.z, data.maxSize.z)
            );
            
            // Cria mesh baseado no tipo
            switch (data.type)
            {
                case NaturalStructureType.OakTree:
                case NaturalStructureType.CherryTree:
                    CreateRoundTree(structure, size, data, biome);
                    break;
                    
                case NaturalStructureType.PineTree:
                    CreateConiferTree(structure, size, data, biome);
                    break;
                    
                case NaturalStructureType.PalmTree:
                    CreatePalmTree(structure, size, data, biome);
                    break;
                    
                case NaturalStructureType.SmallRock:
                case NaturalStructureType.MediumRock:
                case NaturalStructureType.LargeRock:
                case NaturalStructureType.Boulder:
                    CreateRock(structure, size, data);
                    break;
                    
                case NaturalStructureType.Crystal:
                    CreateCrystal(structure, size, data);
                    break;
                    
                case NaturalStructureType.Bush:
                    CreateBush(structure, size, data, biome);
                    break;
                    
                case NaturalStructureType.FlowerPatch:
                    CreateFlowers(structure, size, data);
                    break;
                    
                case NaturalStructureType.Mushroom:
                    CreateMushroom(structure, size, data);
                    break;
                    
                case NaturalStructureType.Cactus:
                    CreateCactus(structure, size, data);
                    break;
                    
                default:
                    CreateGenericStructure(structure, size, data);
                    break;
            }
        }
        
        void CreateRoundTree(GameObject parent, Vector3 size, NaturalStructureData data, BiomeData biome)
        {
            // Tronco
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(parent.transform);
            trunk.transform.localPosition = new Vector3(0, size.y * 0.25f, 0);
            trunk.transform.localScale = new Vector3(size.x * 0.15f, size.y * 0.25f, size.z * 0.15f);
            
            Material trunkMat = new Material(Shader.Find("Standard"));
            trunkMat.color = data.primaryColor;
            trunk.GetComponent<Renderer>().material = trunkMat;
            
            // Copa esférica
            GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            canopy.name = "Canopy";
            canopy.transform.SetParent(parent.transform);
            canopy.transform.localPosition = new Vector3(0, size.y * 0.6f, 0);
            canopy.transform.localScale = new Vector3(size.x, size.y * 0.5f, size.z);
            
            // Aplica cor de folhas (pode ser modificada pela estação)
            Color leafColor = data.secondaryColor;
            if (biome != null && Climate.ClimateManager.Instance != null)
            {
                Climate.SeasonData season = Climate.ClimateManager.Instance.GetCurrentSeasonData();
                leafColor = Color.Lerp(leafColor, leafColor * season.treeTint, 0.5f);
            }
            
            Material canopyMat = new Material(Shader.Find("Standard"));
            canopyMat.color = leafColor;
            canopy.GetComponent<Renderer>().material = canopyMat;
            
            // Remove colliders desnecessários
            Object.Destroy(canopy.GetComponent<Collider>());
        }
        
        void CreateConiferTree(GameObject parent, Vector3 size, NaturalStructureData data, BiomeData biome)
        {
            // Tronco
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(parent.transform);
            trunk.transform.localPosition = new Vector3(0, size.y * 0.2f, 0);
            trunk.transform.localScale = new Vector3(size.x * 0.1f, size.y * 0.2f, size.z * 0.1f);
            
            Material trunkMat = new Material(Shader.Find("Standard"));
            trunkMat.color = data.primaryColor;
            trunk.GetComponent<Renderer>().material = trunkMat;
            
            // Cones para as folhas
            for (int i = 0; i < 3; i++)
            {
                GameObject cone = CreateCone(parent.transform, $"Leaves_{i}");
                float yOffset = size.y * (0.35f + i * 0.2f);
                float coneScale = 1f - (i * 0.25f);
                cone.transform.localPosition = new Vector3(0, yOffset, 0);
                cone.transform.localScale = new Vector3(size.x * coneScale, size.y * 0.3f, size.z * coneScale);
                
                Material coneMat = new Material(Shader.Find("Standard"));
                coneMat.color = data.secondaryColor;
                cone.GetComponent<Renderer>().material = coneMat;
            }
        }
        
        void CreatePalmTree(GameObject parent, Vector3 size, NaturalStructureData data, BiomeData biome)
        {
            // Tronco curvo (usando cilindros)
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(parent.transform);
            trunk.transform.localPosition = new Vector3(0, size.y * 0.4f, 0);
            trunk.transform.localScale = new Vector3(size.x * 0.12f, size.y * 0.4f, size.z * 0.12f);
            trunk.transform.localRotation = Quaternion.Euler(Random.Range(-5f, 5f), 0, Random.Range(-5f, 5f));
            
            Material trunkMat = new Material(Shader.Find("Standard"));
            trunkMat.color = data.primaryColor;
            trunk.GetComponent<Renderer>().material = trunkMat;
            
            // Folhas (esferas achatadas)
            for (int i = 0; i < 5; i++)
            {
                GameObject leaf = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                leaf.name = $"Leaf_{i}";
                leaf.transform.SetParent(parent.transform);
                
                float angle = i * 72f;
                Vector3 offset = Quaternion.Euler(0, angle, 0) * new Vector3(size.x * 0.4f, 0, 0);
                leaf.transform.localPosition = new Vector3(offset.x, size.y * 0.85f, offset.z);
                leaf.transform.localRotation = Quaternion.Euler(45f, angle, 0);
                leaf.transform.localScale = new Vector3(0.2f, size.y * 0.2f, 0.2f);
                
                Material leafMat = new Material(Shader.Find("Standard"));
                leafMat.color = data.secondaryColor;
                leaf.GetComponent<Renderer>().material = leafMat;
                
                Object.Destroy(leaf.GetComponent<Collider>());
            }
        }
        
        void CreateRock(GameObject parent, Vector3 size, NaturalStructureData data)
        {
            // Rocha é uma esfera deformada
            GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Rock";
            rock.transform.SetParent(parent.transform);
            rock.transform.localPosition = new Vector3(0, size.y * 0.4f, 0);
            rock.transform.localScale = size;
            
            // Deforma um pouco
            rock.transform.localScale = new Vector3(
                size.x * Random.Range(0.8f, 1.2f),
                size.y * Random.Range(0.6f, 1f),
                size.z * Random.Range(0.8f, 1.2f)
            );
            
            Material rockMat = new Material(Shader.Find("Standard"));
            rockMat.color = data.primaryColor * Random.Range(0.8f, 1.1f);
            rockMat.SetFloat("_Glossiness", 0.1f);
            rock.GetComponent<Renderer>().material = rockMat;
        }
        
        void CreateCrystal(GameObject parent, Vector3 size, NaturalStructureData data)
        {
            // Cristais são prismas
            int numCrystals = Random.Range(3, 6);
            
            for (int i = 0; i < numCrystals; i++)
            {
                GameObject crystal = CreateCone(parent.transform, $"Crystal_{i}");
                
                float angle = i * (360f / numCrystals) + Random.Range(-20f, 20f);
                float distance = Random.Range(0f, size.x * 0.3f);
                Vector3 offset = Quaternion.Euler(0, angle, 0) * new Vector3(distance, 0, 0);
                
                crystal.transform.localPosition = new Vector3(offset.x, size.y * 0.3f * Random.Range(0.5f, 1f), offset.z);
                crystal.transform.localRotation = Quaternion.Euler(Random.Range(-15f, 15f), angle, Random.Range(-15f, 15f));
                crystal.transform.localScale = new Vector3(
                    size.x * Random.Range(0.2f, 0.4f),
                    size.y * Random.Range(0.5f, 1f),
                    size.z * Random.Range(0.2f, 0.4f)
                );
                
                Material crystalMat = new Material(Shader.Find("Standard"));
                crystalMat.color = Color.Lerp(data.primaryColor, data.secondaryColor, Random.value);
                crystalMat.SetFloat("_Glossiness", 0.9f);
                crystalMat.SetFloat("_Metallic", 0.3f);
                crystal.GetComponent<Renderer>().material = crystalMat;
            }
        }
        
        void CreateBush(GameObject parent, Vector3 size, NaturalStructureData data, BiomeData biome)
        {
            // Arbusto é um conjunto de esferas
            int numSpheres = Random.Range(3, 6);
            
            for (int i = 0; i < numSpheres; i++)
            {
                GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.name = $"Bush_{i}";
                sphere.transform.SetParent(parent.transform);
                
                Vector3 offset = new Vector3(
                    Random.Range(-size.x * 0.3f, size.x * 0.3f),
                    size.y * 0.3f + Random.Range(0, size.y * 0.3f),
                    Random.Range(-size.z * 0.3f, size.z * 0.3f)
                );
                
                sphere.transform.localPosition = offset;
                sphere.transform.localScale = Vector3.one * size.x * Random.Range(0.4f, 0.8f);
                
                Material bushMat = new Material(Shader.Find("Standard"));
                bushMat.color = data.primaryColor * Random.Range(0.9f, 1.1f);
                sphere.GetComponent<Renderer>().material = bushMat;
                
                Object.Destroy(sphere.GetComponent<Collider>());
            }
        }
        
        void CreateFlowers(GameObject parent, Vector3 size, NaturalStructureData data)
        {
            int numFlowers = Random.Range(5, 12);
            
            for (int i = 0; i < numFlowers; i++)
            {
                GameObject flower = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                flower.name = $"Flower_{i}";
                flower.transform.SetParent(parent.transform);
                
                Vector3 offset = new Vector3(
                    Random.Range(-size.x, size.x),
                    size.y * 0.5f,
                    Random.Range(-size.z, size.z)
                );
                
                flower.transform.localPosition = offset;
                flower.transform.localScale = Vector3.one * Random.Range(0.05f, 0.15f);
                
                Material flowerMat = new Material(Shader.Find("Standard"));
                // Cores variadas
                Color[] flowerColors = { data.primaryColor, data.secondaryColor, Color.white, new Color(0.8f, 0.4f, 0.8f) };
                flowerMat.color = flowerColors[Random.Range(0, flowerColors.Length)];
                flower.GetComponent<Renderer>().material = flowerMat;
                
                Object.Destroy(flower.GetComponent<Collider>());
            }
        }
        
        void CreateMushroom(GameObject parent, Vector3 size, NaturalStructureData data)
        {
            // Caule
            GameObject stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stem.name = "Stem";
            stem.transform.SetParent(parent.transform);
            stem.transform.localPosition = new Vector3(0, size.y * 0.25f, 0);
            stem.transform.localScale = new Vector3(size.x * 0.3f, size.y * 0.25f, size.z * 0.3f);
            
            Material stemMat = new Material(Shader.Find("Standard"));
            stemMat.color = data.primaryColor;
            stem.GetComponent<Renderer>().material = stemMat;
            
            // Chapéu
            GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            cap.name = "Cap";
            cap.transform.SetParent(parent.transform);
            cap.transform.localPosition = new Vector3(0, size.y * 0.6f, 0);
            cap.transform.localScale = new Vector3(size.x, size.y * 0.4f, size.z);
            
            Material capMat = new Material(Shader.Find("Standard"));
            capMat.color = data.secondaryColor;
            cap.GetComponent<Renderer>().material = capMat;
            
            Object.Destroy(cap.GetComponent<Collider>());
        }
        
        void CreateCactus(GameObject parent, Vector3 size, NaturalStructureData data)
        {
            // Corpo principal
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(parent.transform);
            body.transform.localPosition = new Vector3(0, size.y * 0.5f, 0);
            body.transform.localScale = new Vector3(size.x, size.y * 0.5f, size.z);
            
            Material cactusMat = new Material(Shader.Find("Standard"));
            cactusMat.color = data.primaryColor;
            body.GetComponent<Renderer>().material = cactusMat;
            
            // Braços opcionais
            if (size.y > 1.5f && Random.value > 0.5f)
            {
                for (int i = 0; i < 2; i++)
                {
                    GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                    arm.name = $"Arm_{i}";
                    arm.transform.SetParent(parent.transform);
                    
                    float side = i == 0 ? -1f : 1f;
                    arm.transform.localPosition = new Vector3(side * size.x * 0.4f, size.y * 0.5f, 0);
                    arm.transform.localRotation = Quaternion.Euler(0, 0, side * -30f);
                    arm.transform.localScale = new Vector3(size.x * 0.5f, size.y * 0.2f, size.z * 0.5f);
                    
                    arm.GetComponent<Renderer>().material = cactusMat;
                }
            }
        }
        
        void CreateGenericStructure(GameObject parent, Vector3 size, NaturalStructureData data)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.transform.SetParent(parent.transform);
            obj.transform.localPosition = new Vector3(0, size.y * 0.5f, 0);
            obj.transform.localScale = size;
            
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = data.primaryColor;
            obj.GetComponent<Renderer>().material = mat;
        }
        
        GameObject CreateCone(Transform parent, string name)
        {
            // Cria um cone simples usando mesh procedural
            GameObject cone = new GameObject(name);
            cone.transform.SetParent(parent);
            
            MeshFilter mf = cone.AddComponent<MeshFilter>();
            MeshRenderer mr = cone.AddComponent<MeshRenderer>();
            
            Mesh mesh = new Mesh();
            
            int segments = 8;
            Vector3[] vertices = new Vector3[segments + 2];
            int[] triangles = new int[segments * 6];
            
            // Base center
            vertices[0] = Vector3.zero;
            // Top
            vertices[segments + 1] = Vector3.up;
            
            // Base vertices
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                vertices[i + 1] = new Vector3(Mathf.Cos(angle) * 0.5f, 0, Mathf.Sin(angle) * 0.5f);
            }
            
            // Triangles
            int ti = 0;
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                
                // Base
                triangles[ti++] = 0;
                triangles[ti++] = i + 1;
                triangles[ti++] = next + 1;
                
                // Side
                triangles[ti++] = i + 1;
                triangles[ti++] = segments + 1;
                triangles[ti++] = next + 1;
            }
            
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            
            mf.mesh = mesh;
            
            return cone;
        }
    }
}
