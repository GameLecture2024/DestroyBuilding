using UnityEngine;
using UnityEditor;

public class BuildingRubbleGenerator : EditorWindow
{
    [MenuItem("Tools/건물 잔해 생성 (Generate Building Rubble)")]
    public static void GenerateRubble()
    {
        // 1. 최상위 부모 오브젝트 생성 및 Undo(실행 취소) 등록
        GameObject root = new GameObject("Building_Rubble_Layout");
        Undo.RegisterCreatedObjectUndo(root, "Create Building Rubble");

        // 2. 무너진 콘크리트 슬래브 (기울어진 대형 바닥/벽체 판)
        CreatePrimitive(PrimitiveType.Cube, "Collapsed_Slab_Main", root.transform,
            new Vector3(0f, 1.2f, 0f), new Vector3(22f, 0f, -18f), new Vector3(6f, 0.4f, 5f), new Color(0.55f, 0.55f, 0.53f));

        CreatePrimitive(PrimitiveType.Cube, "Collapsed_Slab_Sub", root.transform,
            new Vector3(-2.5f, 0.6f, 1.8f), new Vector3(-15f, 35f, 25f), new Vector3(4f, 0.35f, 3.5f), new Color(0.5f, 0.5f, 0.48f));

        // 3. 부러진 기둥 (하단부 잔존 기둥 & 쓰러진 기둥)
        CreatePrimitive(PrimitiveType.Cube, "Broken_Pillar_Base", root.transform,
            new Vector3(2.2f, 1.0f, -1.5f), new Vector3(0f, 5f, 0f), new Vector3(0.8f, 2.0f, 0.8f), new Color(0.45f, 0.45f, 0.45f));

        CreatePrimitive(PrimitiveType.Cube, "Fallen_Pillar", root.transform,
            new Vector3(3.5f, 0.5f, 0.5f), new Vector3(78f, 40f, 12f), new Vector3(0.75f, 4.5f, 0.75f), new Color(0.48f, 0.48f, 0.46f));

        // 4. 부러진 기둥 및 슬래브 끝에서 삐져나온 철근 (얇은 실린더 조합)
        Vector3[] rebarPositions = {
            new Vector3(2.0f, 2.2f, -1.3f),
            new Vector3(2.4f, 2.1f, -1.7f),
            new Vector3(2.1f, 2.3f, -1.6f),
            new Vector3(-2.6f, 2.1f, -1.8f),
            new Vector3(-2.3f, 2.2f, -1.5f)
        };
        Vector3[] rebarRotations = {
            new Vector3(15f, 0f, -10f),
            new Vector3(-20f, 15f, 25f),
            new Vector3(5f, -10f, -30f),
            new Vector3(35f, 20f, -15f),
            new Vector3(25f, -15f, -25f)
        };

        for (int i = 0; i < rebarPositions.Length; i++)
        {
            CreatePrimitive(PrimitiveType.Cylinder, $"Exposed_Rebar_{i}", root.transform,
                rebarPositions[i], rebarRotations[i], new Vector3(0.04f, 0.6f, 0.04f), new Color(0.35f, 0.18f, 0.12f));
        }

        // 5. 무작위 콘크리트 파편 및 잔해 더미 (Cube와 Sphere 변형 조합)
        Random.InitState(42); // 일관된 레이아웃 유지를 위한 시드 고정
        for (int i = 0; i < 45; i++)
        {
            // 중심부에 더 많이 모이도록 반경 계산
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Random.Range(0.2f, 4.8f);
            float posX = Mathf.Cos(angle) * radius;
            float posZ = Mathf.Sin(angle) * radius;
            float posY = Random.Range(0.1f, 0.7f);

            // 바위/콘크리트 덩어리 느낌을 주기 위해 Cube와 Sphere를 7:3 비율로 섞음
            PrimitiveType debrisType = (i % 3 == 0) ? PrimitiveType.Sphere : PrimitiveType.Cube;
            
            Vector3 randomRot = new Vector3(Random.Range(0f, 360f), Random.Range(0f, 360f), Random.Range(0f, 360f));
            Vector3 randomScale = new Vector3(
                Random.Range(0.25f, 1.1f),
                Random.Range(0.15f, 0.65f),
                Random.Range(0.25f, 1.1f)
            );

            // 명암 차이를 주어 입체감 강조
            float grayShade = Random.Range(0.35f, 0.62f);
            Color debrisColor = new Color(grayShade, grayShade, grayShade * 0.96f);

            CreatePrimitive(debrisType, $"Debris_Chunk_{i}", root.transform,
                new Vector3(posX, posY, posZ), randomRot, randomScale, debrisColor);
        }

        // 6. 생성된 잔해 오브젝트를 에디터에서 자동 선택하고 포커스 이동
        Selection.activeGameObject = root;
        if (SceneView.lastActiveSceneView != null)
        {
            SceneView.lastActiveSceneView.FrameSelected();
        }
    }

    // 기본 3D 오브젝트 생성 및 트랜스폼/색상 세팅 헬퍼 함수
    private static void CreatePrimitive(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent);
        obj.transform.localPosition = pos;
        obj.transform.localEulerAngles = rot;
        obj.transform.localScale = scale;

        // 에디터 상에서 씬 뷰 가시성을 높이기 위한 임시 머티리얼 색상 적용
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            // URP(Universal Render Pipeline) 프로젝트인 경우 아래 셰이더로 자동 대체
            if (mat.shader == null || mat.shader.name == "Hidden/InternalErrorShader")
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            }
            mat.color = color;
            renderer.sharedMaterial = mat;
        }
    }
}
