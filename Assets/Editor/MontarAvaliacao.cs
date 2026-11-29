using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ferramenta de EDITOR (não vai para o jogo): monta as cenas da avaliação pelo menu "Avaliação" da Unity.
// Só ADICIONA coisas: se a cena já tem um objeto "Cenario", ela é pulada. Depois de rodar, este arquivo pode ser apagado.
public static class MontarAvaliacao
{
    const string PASTA = "Assets/Scenes/Cenas Atividade/";
    const string MENU = "Assets/Scenes/Menu Inicial.unity";
    const string PREFAB_PLAYER = "Assets/Prefabs/augusto_2.prefab";
    const string PREFAB_ITEM = "Assets/Prefabs/Item.prefab";
    const string PREFAB_PAUSA = "Assets/Prefabs/Canvas.prefab";
    const string FBX_AUGUSTO = "Assets/3D/Augusto/fbx/augusto_2.fbx";
    const string FBX_MESA = "Assets/3D/mesa.fbx";
    const string FBX_CADEIRA = "Assets/3D/cadeira.fbx";
    const string CONTROLLER = "Assets/3D/Augusto/Augustinho.controller";
    const string MIXER = "Assets/Mixer Principal.mixer";
    const string MUSICA = "Assets/Musica/Juhani Junkala [Retro Game Music Pack] ";

    static readonly string[] ORDEM_BUILD = { "3D", "Terreno", "Camera", "Colisao", "Fisica", "Estrutura", "IA" };

    // ------------------------------------------------------------------ MENU

    [MenuItem("Avaliação/Montar tudo")]
    public static void MontarTudo()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; // pede para salvar a cena aberta
        Selection.activeObject = null; // limpa a seleção: o Inspector não tenta desenhar objetos que vão ser trocados

        CorrigirAnimacoes();
        TirarPlayerDataDoPrefab();

        MontarCena("Camera", "Level 1", new Vector3(0, 0.2f, -6),
            "WASD: andar (relativo à câmera)   |   Mouse: girar a câmera (orbital)   |   ESC: pausa", CenaCamera);
        MontarCena("Terreno", "Level 2", new Vector3(0, 0.2f, 0),
            "Explore o terreno   |   WASD + mouse   |   ESC: pausa", CenaTerreno);
        MontarCena("Colisao", "Level 3", new Vector3(0, 0.2f, -8),
            "Encoste nos itens: OnCollision + tag \"Item\"   |   Ande na direção deles: SphereCast\nE: repelir   R: atrair (OverlapSphere)   |   Gizmos aparecem na aba Scene", CenaColisao);
        MontarCena("Fisica", "Level 1", new Vector3(0, 0.2f, -6),
            "Empurre: cadeiras (centro de massa), porta (Hinge Joint) e saco (Spring Joint)\nE: repulsão   R: atração", CenaFisica);
        MontarCena("Estrutura", "Level 2", new Vector3(0, 0.2f, -6),
            "G: evento Gritar (cubos ficam vermelhos)   |   U: UnityEvent (apaga a lâmpada)\nSpawner usa Pooling   |   Herança: veja o Console", CenaEstrutura);
        MontarCena("IA", "Level 3", new Vector3(0, 0.2f, -12),
            "O inimigo patrulha (verde) e persegue quando você chega perto (vermelho)", CenaIA);

        Finalizar();
    }

    // Não mexe em animações, no prefab do Player nem nas cenas já montadas.
    [MenuItem("Avaliação/Montar só o que falta (Estrutura, IA, Build, menu e pausa)")]
    public static void MontarSoOQueFalta()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Selection.activeObject = null;

        MontarCena("Estrutura", "Level 2", new Vector3(0, 0.2f, -6),
            "G: evento Gritar (cubos ficam vermelhos)   |   U: UnityEvent (apaga a lâmpada)\nSpawner usa Pooling   |   Herança: veja o Console", CenaEstrutura);
        MontarCena("IA", "Level 3", new Vector3(0, 0.2f, -12),
            "O inimigo patrulha (verde) e persegue quando você chega perto (vermelho)", CenaIA);

        Finalizar();
    }

    static void Finalizar()
    {
        AtualizarBuild(); // primeiro o Build, que é simples e essencial
        try { AjustarMenuEPausa(); }
        catch (System.Exception e) { Debug.LogError("[Avaliação] ERRO no menu/pausa: " + e); }

        EditorSceneManager.OpenScene(MENU);
        Debug.Log("<b>[Avaliação]</b> Pronto! Confira os avisos acima, se houver.");
    }

    [MenuItem("Avaliação/Só corrigir animações do Augusto")]
    public static void CorrigirAnimacoes()
    {
        Selection.activeObject = null; // evita erro do Inspector durante o reimport
        string[] fbx = {
            "Assets/3D/Augusto/fbx/Breathing Idle.fbx",
            "Assets/3D/Augusto/fbx/Walking.fbx",
            "Assets/3D/Augusto/fbx/Running.fbx",
        };

        foreach (string caminho in fbx)
        {
            var imp = AssetImporter.GetAtPath(caminho) as ModelImporter;
            if (imp == null) { Debug.LogWarning("[Avaliação] Não achei " + caminho); continue; }

            // Generic só funciona com ossos de nomes iguais. Humanoid redireciona do esqueleto do Mixamo para o do Augusto.
            imp.animationType = ModelImporterAnimationType.Human;
            imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            imp.SaveAndReimport();

            var clips = imp.clipAnimations.Length > 0 ? imp.clipAnimations : imp.defaultClipAnimations;
            foreach (var c in clips)
            {
                c.loopTime = true;              // repete a animação
                c.lockRootRotation = true;      // Bake Into Pose: a animação não gira o personagem
                c.lockRootHeightY = true;       // nem sobe/desce
                c.lockRootPositionXZ = true;    // nem anda sozinha (quem move é o script)
                c.keepOriginalOrientation = true;
                c.keepOriginalPositionY = true;
                c.keepOriginalPositionXZ = true;
            }
            imp.clipAnimations = clips;
            imp.SaveAndReimport();

            var avatar = AssetDatabase.LoadAllAssetsAtPath(caminho).OfType<Avatar>().FirstOrDefault();
            if (avatar == null || !avatar.isValid || !avatar.isHuman)
                Debug.LogError("[Avaliação] O avatar de " + caminho + " não ficou válido. Selecione o fbx > Rig > Configure... e corrija os ossos em vermelho.");
        }

        RefazerBlendTree();
    }

    // ------------------------------------------------------------------ ANIMAÇÃO

    static AnimationClip Clip(string caminho) =>
        AssetDatabase.LoadAllAssetsAtPath(caminho).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));

    static void RefazerBlendTree()
    {
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(CONTROLLER);
        if (ctrl == null) { Debug.LogWarning("[Avaliação] Controller não encontrado."); return; }

        if (!ctrl.parameters.Any(p => p.name == "Velocidade"))
            ctrl.AddParameter("Velocidade", AnimatorControllerParameterType.Float);

        var sm = ctrl.layers[0].stateMachine;
        BlendTree arvore = null; AnimatorState estado = null;
        foreach (var cs in sm.states)
            if (cs.state.motion is BlendTree bt) { arvore = bt; estado = cs.state; break; }
        if (arvore == null) estado = ctrl.CreateBlendTreeInController("Locomocao", out arvore, 0);

        var idle = Clip("Assets/3D/Augusto/fbx/Breathing Idle.fbx");
        var walk = Clip("Assets/3D/Augusto/fbx/Walking.fbx");
        var run = Clip("Assets/3D/Augusto/fbx/Running.fbx");

        arvore.blendType = BlendTreeType.Simple1D;
        arvore.blendParameter = "Velocidade";
        arvore.useAutomaticThresholds = false;
        arvore.children = new ChildMotion[0];
        if (idle) arvore.AddChild(idle, 0f);   // parado
        if (walk) arvore.AddChild(walk, 0.5f); // metade da velocidade
        if (run) arvore.AddChild(run, 1f);     // velocidade máxima
        sm.defaultState = estado;

        EditorUtility.SetDirty(arvore);
        EditorUtility.SetDirty(ctrl);
        AssetDatabase.SaveAssets();
    }

    static void TirarPlayerDataDoPrefab()
    {
        // Com PlayerData ligado, o player é teletransportado para a posição salva em todas as cenas.
        var raiz = PrefabUtility.LoadPrefabContents(PREFAB_PLAYER);
        var p = raiz.GetComponent<Player>();
        if (p != null) p.playerData = null;
        var anim = raiz.GetComponent<Animator>();
        if (anim != null) anim.applyRootMotion = false;
        PrefabUtility.SaveAsPrefabAsset(raiz, PREFAB_PLAYER);
        PrefabUtility.UnloadPrefabContents(raiz);
    }

    // ------------------------------------------------------------------ CENAS

    static void MontarCena(string nome, string musica, Vector3 posPlayer, string dica,
                           System.Action<Transform, Player> conteudo)
    {
        string caminho = PASTA + nome + ".unity";
        Scene cena;
        if (File.Exists(caminho)) cena = EditorSceneManager.OpenScene(caminho);
        else
        {
            cena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(cena, caminho);
        }

        if (Achar("Cenario") != null) { Debug.Log("[Avaliação] " + nome + " já tem 'Cenario', pulei."); return; }

        try
        {
            var cenario = new GameObject("Cenario").transform;
            Player player = ColocarPlayer(posPlayer);
            conteudo(cenario, player);
            ColocarPausa();
            ColocarMusica(musica);
            ColocarDica(dica);

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("[Avaliação] Cena montada: " + nome);
        }
        catch (System.Exception e)
        {
            // não salva a cena pela metade; registra o erro e segue para a próxima
            Debug.LogError("[Avaliação] ERRO ao montar " + nome + ": " + e);
        }
    }

    static void CenaCamera(Transform c, Player p)
    {
        Chao(c, 30); Paredes(c, 30);
        Prim(PrimitiveType.Cube, "Obstaculo", c, new Vector3(5, 1, 3), new Vector3(2, 2, 2), Mat("Azul"));
        Prim(PrimitiveType.Cube, "Obstaculo", c, new Vector3(-6, 1, 6), new Vector3(3, 2, 1), Mat("Verde"));
        var rampa = Prim(PrimitiveType.Cube, "Rampa", c, new Vector3(-6, 0.5f, -4), new Vector3(3, 0.2f, 6), Mat("Marrom"));
        rampa.transform.rotation = Quaternion.Euler(-12, 0, 0);
        Colisor(Modelo(FBX_MESA, c, new Vector3(3, 0, 8), 0.8f));
        Colisor(Modelo(FBX_CADEIRA, c, new Vector3(4.5f, 0, 8), 1f));
    }

    static void CenaTerreno(Transform c, Player p)
    {
        var dados = AssetDatabase.LoadAssetAtPath<TerrainData>("Assets/New Terrain.asset");
        if (dados == null)
        {
            dados = new TerrainData { heightmapResolution = 513, size = new Vector3(200, 50, 200) };
            AssetDatabase.CreateAsset(dados, "Assets/Terreno.asset");
        }
        var terreno = Terrain.CreateTerrainGameObject(dados);
        terreno.name = "Terreno";
        terreno.transform.SetParent(c);
        terreno.transform.position = new Vector3(-dados.size.x / 2, 0, -dados.size.z / 2); // centro do terreno no (0,0,0)

        float altura = dados.GetInterpolatedHeight(0.5f, 0.5f);
        p.transform.position = new Vector3(0, altura + 0.3f, 0);
        Colisor(Modelo(FBX_MESA, c, new Vector3(6, altura, 6), 0.8f));
        Colisor(Modelo(FBX_CADEIRA, c, new Vector3(7.5f, altura, 6), 1f));
    }

    static void CenaColisao(Transform c, Player p)
    {
        Chao(c, 24); Paredes(c, 24);
        for (int i = 0; i < 12; i++)
        {
            float ang = i * Mathf.PI * 2 / 12;
            Item(c, new Vector3(Mathf.Cos(ang) * 5, 0.3f, Mathf.Sin(ang) * 5), i);
        }
        Texto3D(c, "Colete os itens", new Vector3(0, 2.5f, 0));
    }

    static void CenaFisica(Transform c, Player p)
    {
        Chao(c, 30); Paredes(c, 30);

        // Centro de massa: duas cadeiras iguais, só uma com o script
        var normal = Modelo(FBX_CADEIRA, c, new Vector3(-6, 0, 4), 1f);
        Corpo(normal, 3);
        var joao = Modelo(FBX_CADEIRA, c, new Vector3(-3.5f, 0, 4), 1f);
        Corpo(joao, 3);
        var cm = joao.AddComponent<CentroDeMassa>();
        Bounds b = Limites(joao);
        cm.deslocamento = joao.transform.InverseTransformPoint(new Vector3(b.center.x, b.min.y + 0.05f, b.center.z)); // bem perto do chão
        Texto3D(c, "Sem centro de massa", new Vector3(-6, 2, 4));
        Texto3D(c, "Com centro de massa\n(volta de pé)", new Vector3(-3.5f, 2.2f, 4));

        // Hinge Joint configurado como componente (Inspector), sem script
        Prim(PrimitiveType.Cube, "Batente", c, new Vector3(1.9f, 1.15f, 4), new Vector3(0.2f, 2.3f, 0.3f), Mat("Marrom"));
        var porta = Prim(PrimitiveType.Cube, "Porta", c, new Vector3(2.55f, 1.1f, 4), new Vector3(1f, 2f, 0.1f), Mat("Marrom"));
        porta.AddComponent<Rigidbody>().mass = 5;
        var hinge = porta.AddComponent<HingeJoint>();
        hinge.anchor = new Vector3(-0.5f, 0, 0); // borda esquerda da porta (coordenada local)
        hinge.axis = Vector3.up;
        hinge.useLimits = true;
        hinge.limits = new JointLimits { min = -90, max = 90 };
        hinge.useSpring = true; // mola da dobradiça: a porta fecha sozinha
        hinge.spring = new JointSpring { spring = 20, damper = 2, targetPosition = 0 };
        Texto3D(c, "Hinge Joint", new Vector3(2.5f, 2.8f, 4));

        // Spring Joint configurado como componente (Inspector), sem script
        Prim(PrimitiveType.Cube, "Poste", c, new Vector3(7, 2.1f, 4), new Vector3(0.2f, 4.2f, 0.2f), Mat("Azul"));
        var suporte = Prim(PrimitiveType.Cube, "Suporte", c, new Vector3(6.4f, 4.2f, 4), new Vector3(1.4f, 0.2f, 0.4f), Mat("Azul"));
        var rbSuporte = suporte.AddComponent<Rigidbody>();
        rbSuporte.isKinematic = true; // parado no lugar, só serve de âncora
        var saco = Prim(PrimitiveType.Capsule, "Saco de pancada", c, new Vector3(6, 2.2f, 4), new Vector3(0.8f, 0.8f, 0.8f), Mat("Verde"));
        saco.AddComponent<Rigidbody>().mass = 2;
        var mola = saco.AddComponent<SpringJoint>();
        mola.connectedBody = rbSuporte;
        mola.anchor = new Vector3(0, 1, 0); // topo da cápsula
        mola.autoConfigureConnectedAnchor = true;
        mola.spring = 50;
        mola.damper = 2;
        mola.minDistance = 0;
        mola.maxDistance = 0.2f;
        Texto3D(c, "Spring Joint", new Vector3(6, 5, 4));

        // Atração e repulsão
        for (int i = 0; i < 6; i++) Item(c, new Vector3(-3 + i * 1.2f, 0.3f, -2), i);
        Texto3D(c, "E / R", new Vector3(0, 1.8f, -2));
    }

    static void CenaEstrutura(Transform c, Player p)
    {
        Chao(c, 30); Paredes(c, 30);

        // Pooling + Singleton
        var pm = new GameObject("PoolingManager").AddComponent<PoolingManager>();
        pm.transform.SetParent(c);
        pm.itemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_ITEM);
        pm.quantidadeInicial = 15;
        var spawner = new GameObject("Spawner (DemoPooling)").AddComponent<DemoPooling>();
        spawner.transform.SetParent(c);
        spawner.transform.position = new Vector3(0, 4, 7);
        spawner.raioSpawn = 2; spawner.tempoDeVida = 3;
        Texto3D(c, "Pooling: os mesmos 15 objetos\nsão reaproveitados", new Vector3(0, 7, 7));

        // Eventos + Singleton
        var eventos = new GameObject("Eventos (PlayerEvents)").AddComponent<PlayerEvents>();
        eventos.transform.SetParent(c);
        for (int i = 0; i < 3; i++)
            Prim(PrimitiveType.Cube, "Inimigo " + (i + 1), c, new Vector3(-7 + i * 1.6f, 0.5f, 3), Vector3.one, Mat("Azul"))
                .AddComponent<Inimigo>();
        Texto3D(c, "G: evento Gritar", new Vector3(-5.4f, 2, 3));

        var lampada = Prim(PrimitiveType.Sphere, "Lampada", c, new Vector3(6, 2, 3), Vector3.one * 0.6f, null);
        var luz = new GameObject("Luz").AddComponent<Light>();
        luz.transform.SetParent(lampada.transform, false);
        luz.type = LightType.Point; luz.color = Color.yellow; luz.range = 6; luz.intensity = 3;
        if (eventos.MeuOnClick == null) eventos.MeuOnClick = new UnityEvent(); // logo após o AddComponent o evento ainda não existe
        UnityEventTools.AddBoolPersistentListener(eventos.MeuOnClick, lampada.SetActive, false); // U apaga a lâmpada
        Texto3D(c, "U: UnityEvent", new Vector3(6, 3.3f, 3));

        // Herança
        var pai = new GameObject("Bicicleta (ObjetoPai)").AddComponent<ObjetoPai>();
        pai.transform.SetParent(c); pai.nome = "Bicicleta";
        var filho = new GameObject("Carro (ObjetoFilho)").AddComponent<ObjetoFilho>();
        filho.transform.SetParent(c); filho.nome = "Carro";
    }

    static void CenaIA(Transform c, Player p)
    {
        // Só o que está dentro de "Mundo" entra na NavMesh (player e inimigo ficam de fora)
        var mundo = new GameObject("Mundo").transform;
        mundo.SetParent(c);
        Chao(mundo, 40); Paredes(mundo, 40);
        Prim(PrimitiveType.Cube, "Obstaculo", mundo, new Vector3(5, 1, 5), new Vector3(3, 2, 3), Mat("Azul"));
        Prim(PrimitiveType.Cube, "Obstaculo", mundo, new Vector3(-6, 1, 4), new Vector3(2, 2, 5), Mat("Azul"));
        Prim(PrimitiveType.Cube, "Obstaculo", mundo, new Vector3(4, 1, -6), new Vector3(5, 2, 1), Mat("Azul"));
        Colisor(Modelo(FBX_MESA, mundo, new Vector3(-5, 0, -5), 0.8f));
        Colisor(Modelo(FBX_MESA, mundo, new Vector3(0, 0, 10), 0.8f));

        var surface = mundo.gameObject.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.Children;
        surface.BuildNavMesh();
        string caminhoNav = PASTA + "IA_NavMesh.asset";
        AssetDatabase.DeleteAsset(caminhoNav);
        AssetDatabase.CreateAsset(surface.navMeshData, caminhoNav); // salva o Bake como arquivo
        EditorUtility.SetDirty(surface);

        // Pontos de patrulha
        var pontos = new Transform[4];
        Vector3[] pos = { new(12, 0, 12), new(-12, 0, 12), new(-12, 0, -12), new(12, 0, -12) };
        for (int i = 0; i < 4; i++)
        {
            pontos[i] = new GameObject("Ponto" + (i + 1)).transform;
            pontos[i].SetParent(c);
            pontos[i].position = pos[i];
        }

        // Inimigo: Augusto + NavMeshAgent + máquina de estados
        var inimigo = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(FBX_AUGUSTO));
        inimigo.name = "Inimigo";
        inimigo.transform.SetParent(c);
        inimigo.transform.position = pos[0];
        var anim = Garantir<Animator>(inimigo);
        anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(CONTROLLER);
        anim.applyRootMotion = false;
        var agente = inimigo.AddComponent<NavMeshAgent>();
        agente.speed = 3.5f; agente.stoppingDistance = 0.5f; agente.radius = 0.3f; agente.height = 1.8f;
        var estados = inimigo.AddComponent<InimigoEstados>();
        estados.jogador = p.transform;
        estados.pontos = pontos;
        var animacao = inimigo.AddComponent<Animacao>();
        animacao.animator = anim; animacao.agente = agente; animacao.velocidadeMaxima = 3.5f;
    }

    // ------------------------------------------------------------------ PEÇAS COMUNS

    static Player ColocarPlayer(Vector3 pos)
    {
        Player p = Todos<Player>().FirstOrDefault();
        if (p == null)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_PLAYER));
            go.name = "Player";
            go.transform.position = pos;
            p = go.GetComponent<Player>();
        }

        Camera cam = Todos<Camera>().FirstOrDefault();
        if (cam == null)
        {
            cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            cam.tag = "MainCamera";
        }
        cam.transform.position = pos + new Vector3(0, 2, -5);

        p.cam = cam.transform;
        PrefabUtility.RecordPrefabInstancePropertyModifications(p);

        var orbital = Garantir<CameraOrbital>(cam.gameObject);
        Transform alvo = Todos<Transform>().FirstOrDefault(t => t.name == "AlvoCamera" && t.IsChildOf(p.transform));
        orbital.player = alvo != null ? alvo : p.transform;
        return p;
    }

    static void ColocarPausa()
    {
        if (!Todos<Pause>().Any())
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_PAUSA));
        if (!Todos<EventSystem>().Any())
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    static void ColocarMusica(string faixa)
    {
        if (Achar("Musica") != null) return;
        var src = new GameObject("Musica").AddComponent<AudioSource>();
        src.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(MUSICA + faixa + ".wav");
        src.loop = true; src.playOnAwake = true; src.volume = 0.5f;
        var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MIXER);
        if (mixer != null)
        {
            var grupos = mixer.FindMatchingGroups("Master");
            if (grupos.Length > 0) src.outputAudioMixerGroup = grupos[0]; // passa pelo mixer: o slider de volume funciona
        }
    }

    static void ColocarDica(string texto)
    {
        var canvasGo = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1; // fica atrás da pausa

        var txt = new GameObject("Dica", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        txt.transform.SetParent(canvasGo.transform, false);
        txt.text = texto; txt.fontSize = 18; txt.fontStyle = FontStyles.Bold;
        txt.color = Color.white; txt.alignment = TextAlignmentOptions.Top; txt.raycastTarget = false;
        var rt = txt.rectTransform;
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(1, 1); rt.pivot = new Vector2(0.5f, 1);
        rt.anchoredPosition = new Vector2(0, -10); rt.sizeDelta = new Vector2(-20, 80);
    }

    static void Chao(Transform pai, float tamanho) =>
        Prim(PrimitiveType.Plane, "Chao", pai, Vector3.zero, new Vector3(tamanho / 10, 1, tamanho / 10), Mat("Chao", new Color(0.55f, 0.6f, 0.55f)));

    static void Paredes(Transform pai, float tamanho)
    {
        float m = tamanho / 2;
        var mat = Mat("Parede", new Color(0.75f, 0.72f, 0.68f));
        Prim(PrimitiveType.Cube, "Parede", pai, new Vector3(0, 0.75f, m), new Vector3(tamanho, 1.5f, 0.5f), mat);
        Prim(PrimitiveType.Cube, "Parede", pai, new Vector3(0, 0.75f, -m), new Vector3(tamanho, 1.5f, 0.5f), mat);
        Prim(PrimitiveType.Cube, "Parede", pai, new Vector3(m, 0.75f, 0), new Vector3(0.5f, 1.5f, tamanho), mat);
        Prim(PrimitiveType.Cube, "Parede", pai, new Vector3(-m, 0.75f, 0), new Vector3(0.5f, 1.5f, tamanho), mat);
    }

    static void Item(Transform pai, Vector3 pos, int i)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_ITEM));
        go.transform.SetParent(pai);
        go.transform.position = pos;
        var dados = AssetDatabase.LoadAssetAtPath<ItemDataSO>(i % 2 == 0 ? "Assets/Itens/ItemData.asset" : "Assets/Itens/ItemData 1.asset");
        var itens = go.GetComponent<Itens>();
        if (itens != null && dados != null) { itens.itemData = dados; PrefabUtility.RecordPrefabInstancePropertyModifications(itens); }
    }

    static GameObject Prim(PrimitiveType tipo, string nome, Transform pai, Vector3 pos, Vector3 escala, Material mat)
    {
        var g = GameObject.CreatePrimitive(tipo);
        g.name = nome;
        g.transform.SetParent(pai);
        g.transform.position = pos;
        g.transform.localScale = escala;
        if (mat != null) g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
    }

    static GameObject Modelo(string caminho, Transform pai, Vector3 pos, float alturaDesejada)
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(caminho));
        g.transform.SetParent(pai);
        g.transform.position = pos;
        Bounds b = Limites(g);
        if (b.size.y > 0 && (b.size.y < alturaDesejada * 0.4f || b.size.y > alturaDesejada * 2.5f))
        {
            g.transform.localScale *= alturaDesejada / b.size.y; // corrige modelos muito grandes ou pequenos
            b = Limites(g);
        }
        g.transform.position += Vector3.up * (pos.y - b.min.y); // apoia no chão
        return g;
    }

    static void Colisor(GameObject g)
    {
        if (g.GetComponent<Collider>() != null) return;
        Bounds b = Limites(g);
        var box = g.AddComponent<BoxCollider>();
        box.center = g.transform.InverseTransformPoint(b.center);
        Vector3 t = g.transform.InverseTransformVector(b.size);
        box.size = new Vector3(Mathf.Abs(t.x), Mathf.Abs(t.y), Mathf.Abs(t.z));
    }

    static void Corpo(GameObject g, float massa)
    {
        Colisor(g);
        Garantir<Rigidbody>(g).mass = massa;
    }

    static void Texto3D(Transform pai, string texto, Vector3 pos)
    {
        var g = new GameObject("Texto");
        g.transform.SetParent(pai);
        g.transform.position = pos;
        var t = g.AddComponent<TextMeshPro>();
        t.text = texto; t.fontSize = 3; t.alignment = TextAlignmentOptions.Center; t.color = Color.white;
        t.rectTransform.sizeDelta = new Vector2(6, 2);
    }

    static Bounds Limites(GameObject g)
    {
        var rs = g.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return new Bounds(g.transform.position, Vector3.zero);
        Bounds b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    static Material Mat(string nome, Color? cor = null)
    {
        var existente = AssetDatabase.LoadAssetAtPath<Material>("Assets/Cores/" + nome + ".mat");
        if (existente != null) return existente;
        string caminho = "Assets/Cores/Auto " + nome + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(caminho);
        if (m != null) return m;
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        m = new Material(shader);
        Color c = cor ?? Color.gray;
        m.color = c;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        AssetDatabase.CreateAsset(m, caminho);
        return m;
    }

    static T Garantir<T>(GameObject g) where T : Component
    {
        var c = g.GetComponent<T>();
        if (c == null) c = g.AddComponent<T>();
        return c;
    }

    static List<T> Todos<T>() where T : Component =>
        SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToList();

    static Transform Achar(string nome) => Todos<Transform>().FirstOrDefault(t => t.name == nome);

    // ------------------------------------------------------------------ MENU E PAUSA

    static Toggle ToggleDe(GameObject raiz) =>
        raiz.GetComponentsInChildren<Toggle>(true).FirstOrDefault(t => t.GetComponentInParent<TMP_Dropdown>(true) == null); // ignora o toggle interno do dropdown

    static void Limpar(UnityEventBase e)
    {
        for (int i = e.GetPersistentEventCount() - 1; i >= 0; i--) UnityEventTools.RemovePersistentListener(e, i);
    }

    static SerializedProperty ChamadaCarregarCena(Button b)
    {
        var calls = new SerializedObject(b).FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
        for (int i = 0; i < calls.arraySize; i++)
        {
            var c = calls.GetArrayElementAtIndex(i);
            if (c.FindPropertyRelative("m_MethodName").stringValue == "CarregarCena") return c;
        }
        return null;
    }

    static string CenaDoBotao(Button b) => ChamadaCarregarCena(b)?.FindPropertyRelative("m_Arguments.m_StringArgument").stringValue;

    static void AjustarMenuEPausa()
    {
        var cena = EditorSceneManager.OpenScene(MENU);
        Transform painel = Achar("PainelConfig");

        // 1) liga os campos novos (toggle e slider) no menu
        if (painel != null)
        {
            foreach (var cfg in Todos<ConfigTela>()) { cfg.toggleTelaCheia = ToggleDe(painel.gameObject); EditorUtility.SetDirty(cfg); }
            foreach (var mix in Todos<MixerController>()) { mix.sliderVolume = painel.GetComponentInChildren<Slider>(true); EditorUtility.SetDirty(mix); }
        }
        else Debug.LogWarning("[Avaliação] Não achei 'PainelConfig' no menu.");

        // 2) botão da cena Estrutura (copia do botão IA)
        var botoes = Todos<Button>();
        var modelo = botoes.FirstOrDefault(b => CenaDoBotao(b) == "IA");
        if (!botoes.Any(b => CenaDoBotao(b) == "Estrutura") && modelo != null)
        {
            var novo = Object.Instantiate(modelo.gameObject, modelo.transform.parent);
            novo.name = "Estrutura";
            novo.transform.SetSiblingIndex(modelo.transform.GetSiblingIndex());
            var botao = novo.GetComponent<Button>();
            var so = new SerializedObject(botao);
            var chamada = so.FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
            for (int i = 0; i < chamada.arraySize; i++)
            {
                var c = chamada.GetArrayElementAtIndex(i);
                if (c.FindPropertyRelative("m_MethodName").stringValue == "CarregarCena")
                    c.FindPropertyRelative("m_Arguments.m_StringArgument").stringValue = "Estrutura";
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            var txt = novo.GetComponentInChildren<TMP_Text>(true);
            if (txt != null) txt.text = "Estrutura";
            if (modelo.transform.parent.GetComponent<LayoutGroup>() == null)
            {
                var rt = (RectTransform)novo.transform;
                rt.anchoredPosition -= new Vector2(0, rt.rect.height + 10);
                Debug.LogWarning("[Avaliação] Botão 'Estrutura' criado abaixo do botão IA. Ajuste a posição se ficou por cima de outro.");
            }
        }

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);

        // 3) copia o painel de configurações para o prefab de pausa
        if (painel != null) CopiarConfigParaPausa(painel.gameObject);
    }

    static void CopiarConfigParaPausa(GameObject painelMenu)
    {
        var raiz = PrefabUtility.LoadPrefabContents(PREFAB_PAUSA);
        try
        {
            if (raiz.GetComponentsInChildren<Transform>(true).Any(t => t.name == "PainelConfig"))
            { Debug.Log("[Avaliação] A pausa já tem PainelConfig, pulei."); return; }

            var copia = Object.Instantiate(painelMenu, raiz.transform);
            copia.name = "PainelConfig";
            copia.SetActive(false);
            copia.transform.SetAsLastSibling(); // desenhado por cima do painel de pausa
            foreach (var x in copia.GetComponentsInChildren<ConfigTela>(true)) Object.DestroyImmediate(x);
            foreach (var x in copia.GetComponentsInChildren<MixerController>(true)) Object.DestroyImmediate(x);
            foreach (var x in copia.GetComponentsInChildren<Menu>(true)) Object.DestroyImmediate(x);

            // os scripts ficam na raiz (sempre ativa), para o volume salvo ser aplicado ao abrir a cena
            var cfg = Garantir<ConfigTela>(raiz);
            var mix = Garantir<MixerController>(raiz);
            mix.meuMixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MIXER);
            cfg.dropdown = copia.GetComponentInChildren<TMP_Dropdown>(true);
            cfg.toggleTelaCheia = ToggleDe(copia);
            mix.sliderVolume = copia.GetComponentInChildren<Slider>(true);

            if (cfg.dropdown != null) { Limpar(cfg.dropdown.onValueChanged); UnityEventTools.AddPersistentListener<int>(cfg.dropdown.onValueChanged, cfg.MudarResolucao); }
            if (cfg.toggleTelaCheia != null) { Limpar(cfg.toggleTelaCheia.onValueChanged); UnityEventTools.AddPersistentListener<bool>(cfg.toggleTelaCheia.onValueChanged, cfg.AlternarTelaCheia); }
            if (mix.sliderVolume != null) { Limpar(mix.sliderVolume.onValueChanged); UnityEventTools.AddPersistentListener<float>(mix.sliderVolume.onValueChanged, mix.AlterarVolume); }
            foreach (var b in copia.GetComponentsInChildren<Button>(true))
            {
                if (b.GetComponentInParent<TMP_Dropdown>(true) != null) continue;
                Limpar(b.onClick);
                UnityEventTools.AddBoolPersistentListener(b.onClick, copia.SetActive, false); // botão do painel = fechar
            }

            // botão "Configurações" no painel de pausa, logo abaixo do "Continuar"
            var continuar = raiz.GetComponentsInChildren<Button>(true).FirstOrDefault(b => b.name == "Continuar");
            if (continuar != null)
            {
                var novo = Object.Instantiate(continuar.gameObject, continuar.transform.parent);
                novo.name = "Configuracoes";
                novo.transform.SetSiblingIndex(continuar.transform.GetSiblingIndex() + 1);
                var bt = novo.GetComponent<Button>();
                Limpar(bt.onClick);
                UnityEventTools.AddBoolPersistentListener(bt.onClick, copia.SetActive, true);
                var t = novo.GetComponentInChildren<TMP_Text>(true);
                if (t != null) t.text = "Configurações";
            }
            else Debug.LogWarning("[Avaliação] Não achei o botão 'Continuar' na pausa; crie o botão Configurações à mão.");

            PrefabUtility.SaveAsPrefabAsset(raiz, PREFAB_PAUSA);
        }
        finally { PrefabUtility.UnloadPrefabContents(raiz); }
    }

    // ------------------------------------------------------------------ BUILD

    static void AtualizarBuild()
    {
        var lista = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(MENU, true) };
        foreach (string nome in ORDEM_BUILD)
        {
            string caminho = PASTA + nome + ".unity";
            if (File.Exists(caminho)) lista.Add(new EditorBuildSettingsScene(caminho, true));
        }
        EditorBuildSettings.scenes = lista.ToArray();
    }
}
