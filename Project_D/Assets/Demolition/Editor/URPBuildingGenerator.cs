using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

public class URPBuildingGenerator : EditorWindow
{
    [MenuItem("Tools/URP 건물 자동 생성 (URP PBR Building)")]
    public static void BuildURPModernBuilding()
    {
        // 1. URP Lit 셰이더 로드
        Shader urpLitShader = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLitShader == null)
        {
            EditorUtility.DisplayDialog(
                "URP 셰이더 오류",
                "'Universal Render Pipeline/Lit' 셰이더를 찾을 수 없습니다.\n현재 프로젝트에 Universal RP 패키지가 설치 및 활성화되어 있는지 확인해 주세요.",
                "확인"
            );
            return;
        }

        // 2. 루트 오브젝트 생성
        GameObject root = new GameObject("URP_ModernBuilding");
        root.transform.position = Vector3.zero;
        Undo.RegisterCreatedObjectUndo(root, "Create URP Modern Building");

        // 3. URP 전용 PBR 머티리얼 4종 생성
        // ① 노출 콘크리트 (무광, 거친 표면)
        Material matConcrete = CreateURPMaterial(
            urpLitShader,
            "URP_Mat_Concrete",
            new Color(0.46f, 0.46f, 0.47f, 1.0f),
            metallic: 0.0f,
            smoothness: 0.15f,
            isTransparent: false,
            emissionColor: null
        );

        // ② 건축용 반투명 유리 (높은 매끄러움, URP Transparent 설정)
        Material matGlass = CreateURPMaterial(
            urpLitShader,
            "URP_Mat_Glass",
            new Color(0.68f, 0.82f, 0.88f, 0.35f),
            metallic: 0.1f,
            smoothness: 0.95f,
            isTransparent: true,
            emissionColor: null
        );

        // ③ 알루미늄/강철 금속 프레임 (높은 금속성, 은은한 반광)
        Material matMetal = CreateURPMaterial(
            urpLitShader,
            "URP_Mat_MetalFrame",
            new Color(0.16f, 0.17f, 0.19f, 1.0f),
            metallic: 0.88f,
            smoothness: 0.68f,
            isTransparent: false,
            emissionColor: null
        );

        // ④ 실내 천장 조명 패널 (URP Emission 발광 효과)
        Material matEmission = CreateURPMaterial(
            urpLitShader,
            "URP_Mat_CeilingLight",
            new Color(1.0f, 0.95f, 0.85f, 1.0f),
            metallic: 0.0f,
            smoothness: 0.5f,
            isTransparent: false,
            emissionColor: new Color(1.0f, 0.92f, 0.78f) * 1.8f
        );

        // 4. 기본 3D 오브젝트로 건물 조립
        // 1층 구조
        CreatePart(PrimitiveType.Cube, "1F_Base", new Vector3(0f, 0.25f, 0f), new Vector3(12f, 0.5f, 10f), matConcrete, root.transform);
        CreatePart(PrimitiveType.Cube, "1F_Core", new Vector3(0f, 2.0f, 0f), new Vector3(8f, 3.0f, 6f), matConcrete, root.transform);
        CreatePart(PrimitiveType.Cube, "1F_FrontGlass", new Vector3(0f, 2.0f, 4.2f), new Vector3(11f, 3.0f, 0.15f), matGlass, root.transform);
        CreatePart(PrimitiveType.Cube, "1F_GlassFrame_Top", new Vector3(0f, 3.45f, 4.2f), new Vector3(11.1f, 0.12f, 0.22f), matMetal, root.transform);
        CreatePart(PrimitiveType.Cube, "1F_GlassFrame_Bottom", new Vector3(0f, 0.55f, 4.2f), new Vector3(11.1f, 0.12f, 0.22f), matMetal, root.transform);
        CreatePart(PrimitiveType.Cube, "1F_LightStrip", new Vector3(0f, 3.45f, 3.3f), new Vector3(9f, 0.08f, 0.4f), matEmission, root.transform);

        // 2층 구조
        CreatePart(PrimitiveType.Cube, "2F_Slab", new Vector3(0f, 3.75f, 0f), new Vector3(12.5f, 0.5f, 10.5f), matConcrete, root.transform);
        CreatePart(PrimitiveType.Cube, "2F_LeftWall", new Vector3(-3.5f, 5.5f, 0f), new Vector3(4f, 3.0f, 9f), matConcrete, root.transform);
        CreatePart(PrimitiveType.Cube, "2F_RightGlass", new Vector3(2.5f, 5.5f, 0f), new Vector3(6f, 3.0f, 8.8f), matGlass, root.transform);
        CreatePart(PrimitiveType.Cube, "2F_LightStrip", new Vector3(2.5f, 6.95f, 0f), new Vector3(4.5f, 0.08f, 6f), matEmission, root.transform);

        // 3층 옥상 슬래브 및 난간
        CreatePart(PrimitiveType.Cube, "3F_RoofSlab", new Vector3(0f, 7.25f, 0f), new Vector3(12.5f, 0.5f, 10.5f), matConcrete, root.transform);
        CreatePart(PrimitiveType.Cube, "Roof_Parapet_Front", new Vector3(0f, 8.0f, 5.1f), new Vector3(12.5f, 1.0f, 0.3f), matConcrete, root.transform);
        CreatePart(PrimitiveType.Cube, "Roof_Parapet_Back", new Vector3(0f, 8.0f, -5.1f), new Vector3(12.5f, 1.0f, 0.3f), matConcrete, root.transform);
        CreatePart(PrimitiveType.Cube, "Roof_Parapet_Left", new Vector3(-6.1f, 8.0f, 0f), new Vector3(0.3f, 1.0f, 10.5f), matConcrete, root.transform);
        CreatePart(PrimitiveType.Cube, "Roof_Parapet_Right", new Vector3(6.1f, 8.0f, 0f), new Vector3(0.3f, 1.0f, 10.5f), matConcrete, root.transform);

        // 외부 금속 기둥 2개
        CreatePart(PrimitiveType.Cylinder, "Pillar_Left", new Vector3(-5.5f, 3.75f, 4.8f), new Vector3(0.4f, 3.5f, 0.4f), matMetal, root.transform);
        CreatePart(PrimitiveType.Cylinder, "Pillar_Right", new Vector3(5.5f, 3.75f, 4.8f), new Vector3(0.4f, 3.5f, 0.4f), matMetal, root.transform);

        // 5. Reflection Probe 추가 (URP 유리/금속 반사 품질 향상)
        GameObject probeObj = new GameObject("URP_Building_ReflectionProbe");
        probeObj.transform.SetParent(root.transform);
        probeObj.transform.position = new Vector3(0f, 4f, 0f);
        ReflectionProbe probe = probeObj.AddComponent<ReflectionProbe>();
        probe.mode = ReflectionProbeMode.Realtime;
        probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
        probe.size = new Vector3(22f, 16f, 22f);

        Selection.activeGameObject = root;
        Debug.Log("[URP] PBR 건물이 성공적으로 생성되었습니다! (Assets/URP_BuildingMaterials 폴더 확인)");
    }

    private static Material CreateURPMaterial(
        Shader urpShader,
        string matName,
        Color baseColor,
        float metallic,
        float smoothness,
        bool isTransparent,
        Color? emissionColor)
    {
        Material mat = new Material(urpShader);
        mat.name = matName;

        // URP Lit 기본 프로퍼티 설정
        mat.SetColor("_BaseColor", baseColor);
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Smoothness", smoothness);
        mat.SetFloat("_EnvironmentReflections", 1.0f);
        mat.SetFloat("_SpecularHighlights", 1.0f);

        if (isTransparent)
        {
            // URP Surface Type: Transparent (1.0f), Blending Mode: Alpha (0.0f)
            mat.SetFloat("_Surface", 1.0f);
            mat.SetFloat("_Blend", 0.0f);
            mat.SetFloat("_AlphaClip", 0.0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            mat.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0.0f);
            mat.SetFloat("_ReceiveShadows", 1.0f);

            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = (int)RenderQueue.Transparent;
        }
        else
        {
            // URP Surface Type: Opaque (0.0f)
            mat.SetFloat("_Surface", 0.0f);
            mat.SetFloat("_ZWrite", 1.0f);
            mat.SetOverrideTag("RenderType", "Opaque");
            mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Geometry;
        }

        if (emissionColor.HasValue)
        {
            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            mat.SetColor("_EmissionColor", emissionColor.Value);
        }

        // 프로젝트 폴더에 URP 머티리얼 에셋 저장
        string folderPath = "Assets/URP_BuildingMaterials";
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            AssetDatabase.CreateFolder("Assets", "URP_BuildingMaterials");
        }

        string assetPath = $"{folderPath}/{matName}.mat";
        AssetDatabase.DeleteAsset(assetPath);
        AssetDatabase.CreateAsset(mat, assetPath);
        return mat;
    }

    private static void CreatePart(PrimitiveType type, string partName, Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = partName;
        obj.transform.SetParent(parent);
        obj.transform.localPosition = pos;
        obj.transform.localScale = scale;
        obj.GetComponent<MeshRenderer>().sharedMaterial = mat;
    }
}
