using UnityEngine;

namespace ProceduralWorld.Core
{
    /// <summary>
    /// Cria marcadores visuais no spawn para ajudar navegação
    /// Inclui uma torre de vigia, placa de direção e caminho para a vila
    /// </summary>
    public class SpawnMarker : MonoBehaviour
    {
        public static SpawnMarker Instance { get; private set; }
        
        [Header("Settings")]
        public bool createSpawnMarker = true;
        public Vector3 spawnPosition = new Vector3(0, 25, 0);
        public Vector3 villageDirection = new Vector3(25, 0, 25);
        
        [Header("Colors")]
        public Color woodColor = new Color(0.4f, 0.26f, 0.13f);
        public Color stoneColor = new Color(0.5f, 0.5f, 0.55f);
        public Color signColor = new Color(0.6f, 0.45f, 0.25f);
        
        private GameObject markerContainer;
        
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        
        void Start()
        {
            if (createSpawnMarker)
            {
                Invoke("CreateMarkers", 0.2f);
            }
        }
        
        [ContextMenu("Create Spawn Markers")]
        public void CreateMarkers()
        {
            Debug.Log("📍 Criando marcadores no spawn...");
            
            // Limpa marcadores anteriores
            if (markerContainer != null)
            {
                Destroy(markerContainer);
            }
            
            markerContainer = new GameObject("SpawnMarkers");
            
            float groundHeight = GetTerrainHeight(spawnPosition);
            Vector3 groundPos = new Vector3(spawnPosition.x, groundHeight, spawnPosition.z);
            
            // Cria pequena torre de observação no spawn
            CreateWatchPost(groundPos + new Vector3(5, 0, -5));
            
            // Cria placa indicando direção da vila
            CreateDirectionSign(groundPos + new Vector3(3, 0, 3), villageDirection);
            
            // Cria caminho de pedras em direção à vila
            CreateStonePath(groundPos, villageDirection.normalized * 30f);
            
            // Cria algumas tochas no spawn
            CreateTorch(groundPos + new Vector3(-3, 0, 2));
            CreateTorch(groundPos + new Vector3(3, 0, -2));
            
            Debug.Log("✅ Marcadores de spawn criados!");
        }
        
        void CreateWatchPost(Vector3 position)
        {
            float height = GetTerrainHeight(position);
            position.y = height;
            
            GameObject post = new GameObject("WatchPost");
            post.transform.SetParent(markerContainer.transform);
            post.transform.position = position;
            
            Material stoneMat = CreateMaterial(stoneColor);
            Material woodMat = CreateMaterial(woodColor);
            
            // Base de pedra
            GameObject base1 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            base1.transform.SetParent(post.transform);
            base1.transform.localPosition = new Vector3(0, 0.5f, 0);
            base1.transform.localScale = new Vector3(3f, 1f, 3f);
            base1.GetComponent<Renderer>().material = stoneMat;
            
            // Pilares de madeira (4 cantos)
            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f * Mathf.Deg2Rad;
                Vector3 pillarPos = new Vector3(Mathf.Cos(angle) * 1f, 3f, Mathf.Sin(angle) * 1f);
                
                GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pillar.transform.SetParent(post.transform);
                pillar.transform.localPosition = pillarPos;
                pillar.transform.localScale = new Vector3(0.3f, 3f, 0.3f);
                pillar.GetComponent<Renderer>().material = woodMat;
            }
            
            // Plataforma superior
            GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.transform.SetParent(post.transform);
            platform.transform.localPosition = new Vector3(0, 6f, 0);
            platform.transform.localScale = new Vector3(3f, 0.3f, 3f);
            platform.GetComponent<Renderer>().material = woodMat;
            
            // Telhado cônico
            GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            roof.transform.SetParent(post.transform);
            roof.transform.localPosition = new Vector3(0, 8f, 0);
            roof.transform.localScale = new Vector3(3.5f, 2f, 3.5f);
            
            Material roofMat = CreateMaterial(new Color(0.6f, 0.3f, 0.15f));
            roof.GetComponent<Renderer>().material = roofMat;
            
            // Bandeira no topo
            CreateFlag(post.transform, new Vector3(0, 10.5f, 0));
            
            // Luz no topo
            GameObject lightObj = new GameObject("WatchLight");
            lightObj.transform.SetParent(post.transform);
            lightObj.transform.localPosition = new Vector3(0, 7f, 0);
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.9f, 0.7f);
            light.intensity = 2f;
            light.range = 20f;
        }
        
        void CreateFlag(Transform parent, Vector3 localPos)
        {
            GameObject flagPole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            flagPole.transform.SetParent(parent);
            flagPole.transform.localPosition = localPos;
            flagPole.transform.localScale = new Vector3(0.1f, 2f, 0.1f);
            flagPole.GetComponent<Renderer>().material = CreateMaterial(woodColor);
            
            GameObject flag = GameObject.CreatePrimitive(PrimitiveType.Cube);
            flag.transform.SetParent(parent);
            flag.transform.localPosition = localPos + new Vector3(0.6f, 1.5f, 0);
            flag.transform.localScale = new Vector3(1.2f, 0.8f, 0.05f);
            
            Material flagMat = CreateMaterial(new Color(0.8f, 0.2f, 0.3f)); // Vermelho
            flag.GetComponent<Renderer>().material = flagMat;
        }
        
        void CreateDirectionSign(Vector3 position, Vector3 direction)
        {
            float height = GetTerrainHeight(position);
            position.y = height;
            
            GameObject sign = new GameObject("DirectionSign");
            sign.transform.SetParent(markerContainer.transform);
            sign.transform.position = position;
            
            // Poste
            GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.transform.SetParent(sign.transform);
            pole.transform.localPosition = new Vector3(0, 1.5f, 0);
            pole.transform.localScale = new Vector3(0.2f, 1.5f, 0.2f);
            pole.GetComponent<Renderer>().material = CreateMaterial(woodColor);
            
            // Placa
            GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.transform.SetParent(sign.transform);
            board.transform.localPosition = new Vector3(0.8f, 2.8f, 0);
            board.transform.localScale = new Vector3(1.5f, 0.5f, 0.1f);
            
            // Aponta para a vila
            float angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            sign.transform.rotation = Quaternion.Euler(0, angle, 0);
            
            Material signMat = CreateMaterial(signColor);
            board.GetComponent<Renderer>().material = signMat;
            
            // Seta na placa
            GameObject arrow = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arrow.transform.SetParent(board.transform);
            arrow.transform.localPosition = new Vector3(0.5f, 0, 0.1f);
            arrow.transform.localScale = new Vector3(0.5f, 0.15f, 0.05f);
            arrow.transform.localRotation = Quaternion.Euler(0, 0, -30);
            
            Material arrowMat = CreateMaterial(new Color(0.2f, 0.15f, 0.1f));
            arrow.GetComponent<Renderer>().material = arrowMat;
        }
        
        void CreateStonePath(Vector3 start, Vector3 end)
        {
            GameObject pathContainer = new GameObject("StonePath");
            pathContainer.transform.SetParent(markerContainer.transform);
            
            Vector3 direction = (end - start).normalized;
            float totalDistance = Vector3.Distance(start, end);
            int numStones = Mathf.FloorToInt(totalDistance / 2f);
            
            Material stoneMat = CreateMaterial(stoneColor);
            
            for (int i = 0; i < numStones; i++)
            {
                float t = (float)i / numStones;
                Vector3 pos = Vector3.Lerp(start, end, t);
                
                // Offset aleatório lateral
                Vector3 perpendicular = Vector3.Cross(direction, Vector3.up);
                pos += perpendicular * Random.Range(-0.5f, 0.5f);
                
                float height = GetTerrainHeight(pos);
                pos.y = height + 0.05f;
                
                GameObject stone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                stone.name = "PathStone";
                stone.transform.SetParent(pathContainer.transform);
                stone.transform.position = pos;
                stone.transform.localScale = new Vector3(
                    Random.Range(0.6f, 1f),
                    0.1f,
                    Random.Range(0.6f, 1f)
                );
                stone.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
                stone.GetComponent<Renderer>().material = stoneMat;
            }
        }
        
        void CreateTorch(Vector3 position)
        {
            float height = GetTerrainHeight(position);
            position.y = height;
            
            GameObject torch = new GameObject("SpawnTorch");
            torch.transform.SetParent(markerContainer.transform);
            torch.transform.position = position;
            
            // Poste
            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            post.transform.SetParent(torch.transform);
            post.transform.localPosition = new Vector3(0, 1.5f, 0);
            post.transform.localScale = new Vector3(0.15f, 1.5f, 0.15f);
            post.GetComponent<Renderer>().material = CreateMaterial(woodColor);
            
            // Chama
            GameObject flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flame.name = "Flame";
            flame.transform.SetParent(torch.transform);
            flame.transform.localPosition = new Vector3(0, 3.2f, 0);
            flame.transform.localScale = new Vector3(0.4f, 0.6f, 0.4f);
            
            Material flameMat = new Material(Shader.Find("Standard"));
            flameMat.color = new Color(1f, 0.6f, 0.2f);
            flameMat.EnableKeyword("_EMISSION");
            flameMat.SetColor("_EmissionColor", new Color(1f, 0.5f, 0.1f) * 3f);
            flame.GetComponent<Renderer>().material = flameMat;
            
            Destroy(flame.GetComponent<Collider>());
            
            // Luz
            Light light = torch.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.7f, 0.4f);
            light.intensity = 2f;
            light.range = 15f;
            torch.transform.position = position + Vector3.up * 3.2f;
        }
        
        Material CreateMaterial(Color color)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            return mat;
        }
        
        float GetTerrainHeight(Vector3 pos)
        {
            RaycastHit hit;
            if (Physics.Raycast(pos + Vector3.up * 100f, Vector3.down, out hit, 200f))
            {
                return hit.point.y;
            }
            
            // Fallback
            return Mathf.PerlinNoise(pos.x * 0.02f, pos.z * 0.02f) * 25f + 8f;
        }
        
        void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(spawnPosition, 3f);
            
            Gizmos.color = Color.green;
            Gizmos.DrawLine(spawnPosition, spawnPosition + villageDirection);
        }
    }
}
