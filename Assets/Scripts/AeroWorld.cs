using UnityEngine;

/// <summary>Procedural, self-contained Frutiger Aero environment. No imported art or packages required.</summary>
public static class AeroWorld
{
    private static Material white, pearl, aqua, deep, blue, cyan, green, lime, glass, black, screen, silver;
    private static readonly Color softAqua = new Color(.39f, .91f, .95f);

    public static void Build()
    {
        SetupMaterials();
        SetupLighting();
        BuildAtrium();
        BuildAquariumHall();
        BuildPlayer();
    }

    private static Material Mat(string name, Color color, float smooth = .55f, float metal = .05f, bool emission = false)
    {
        var m = new Material(Shader.Find("Standard")) { name = name, color = color };
        m.SetFloat("_Glossiness", smooth);
        m.SetFloat("_Metallic", metal);
        if (emission) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", color * 1.3f); }
        return m;
    }
    private static void SetupMaterials()
    {
        white = Mat("Porcelain / cool white", new Color(.83f, .98f, 1f), .78f);
        pearl = Mat("Pearlescent shell", new Color(.52f, .83f, .91f), .82f, .16f);
        aqua = Mat("Lagoon glass", new Color(.02f, .67f, .79f), .86f, .16f);
        deep = Mat("Deep ocean", new Color(.012f, .12f, .27f), .52f);
        blue = Mat("Aero blue", new Color(.025f, .34f, .76f), .72f, .08f);
        cyan = Mat("Luminous cyan", new Color(.16f, .88f, 1f), .65f, .08f, true);
        green = Mat("Leaf green", new Color(.035f, .45f, .23f), .42f);
        lime = Mat("Fresh lime", new Color(.37f, .83f, .34f), .44f);
        glass = Mat("Translucent aqua", new Color(.15f, .78f, .89f, .27f), .92f, .08f);
        glass.SetFloat("_Mode", 3); glass.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); glass.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); glass.SetInt("_ZWrite", 0); glass.DisableKeyword("_ALPHATEST_ON"); glass.EnableKeyword("_ALPHABLEND_ON"); glass.DisableKeyword("_ALPHAPREMULTIPLY_ON"); glass.renderQueue = 3000;
        black = Mat("Midnight screen", new Color(.015f, .06f, .12f), .75f);
        screen = Mat("Animated display glow", new Color(.02f, .56f, .82f), .8f, .05f, true);
        silver = Mat("Brushed silver", new Color(.35f, .62f, .68f), .8f, .65f);
    }
    private static void SetupLighting()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.38f, .75f, .9f);
        RenderSettings.ambientEquatorColor = new Color(.24f, .52f, .62f);
        RenderSettings.ambientGroundColor = new Color(.07f, .18f, .3f);
        RenderSettings.fog = true; RenderSettings.fogColor = new Color(.35f, .78f, .86f); RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogDensity = .009f;
        var sun = new GameObject("Soft daylight").AddComponent<Light>();
        sun.type = LightType.Directional; sun.color = new Color(.73f, .93f, 1f); sun.intensity = 1.05f; sun.transform.rotation = Quaternion.Euler(42, -28, 0);
        var lights = new[] { new Vector3(0, 6.2f, -4), new Vector3(0, 6.2f, 7), new Vector3(-7, 5.7f, 1), new Vector3(7, 5.6f, 12), new Vector3(0, 5.5f, 21) };
        foreach (var p in lights) { var go = new GameObject("Aqua softbox"); go.transform.position = p; var l = go.AddComponent<Light>(); l.type = LightType.Point; l.range = 13; l.intensity = 1.35f; l.color = new Color(.42f, .89f, 1f); }
    }
    private static GameObject Cube(string name, Vector3 pos, Vector3 size, Material mat, Transform parent = null)
    {
        var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = name; o.transform.SetParent(parent); o.transform.position = pos; o.transform.localScale = size; o.GetComponent<Renderer>().sharedMaterial = mat; return o;
    }
    private static GameObject Sphere(string name, Vector3 pos, Vector3 size, Material mat, Transform parent = null)
    {
        var o = GameObject.CreatePrimitive(PrimitiveType.Sphere); o.name = name; o.transform.SetParent(parent); o.transform.position = pos; o.transform.localScale = size; o.GetComponent<Renderer>().sharedMaterial = mat; return o;
    }
    private static GameObject Cylinder(string name, Vector3 pos, Vector3 size, Material mat, Transform parent = null)
    {
        var o = GameObject.CreatePrimitive(PrimitiveType.Cylinder); o.name = name; o.transform.SetParent(parent); o.transform.position = pos; o.transform.localScale = size; o.GetComponent<Renderer>().sharedMaterial = mat; return o;
    }
    private static void BuildAtrium()
    {
        Cube("Continuous reflective floor", new Vector3(0, -.22f, 5), new Vector3(22, .4f, 38), pearl);
        Cube("Atrium ceiling", new Vector3(0, 8.15f, 4), new Vector3(22, .5f, 24), white);
        Cube("West wall", new Vector3(-11.1f, 4, 4), new Vector3(.5f, 8, 24), white);
        Cube("East wall", new Vector3(11.1f, 4, 4), new Vector3(.5f, 8, 24), white);
        Cube("Back wall", new Vector3(0, 4, 16), new Vector3(22, 8, .5f), white);
        // Sunlit panorama and planted window bays
        for (int i = 0; i < 4; i++)
        {
            float z = -4.2f + i * 5.0f;
            Cube("Panoramic lagoon window", new Vector3(-10.78f, 4.1f, z), new Vector3(.1f, 6.3f, 4.55f), aqua);
            Cube("Window mullion", new Vector3(-10.65f, 4.1f, z + 2.3f), new Vector3(.16f, 6.4f, .12f), white);
            for (int k = 0; k < 3; k++) Fish(new Vector3(-10.48f, 2.4f + k * .8f, z - .9f + k * .7f), .55f + .12f * k);
        }
        // Sky-light strips and ceiling halo sculptures
        for (int i = 0; i < 3; i++) Cube("Skylight / luminous inset", new Vector3(-5.7f + i * 5.7f, 7.88f, -1 + i * 4), new Vector3(4.6f, .06f, 3.5f), cyan);
        Ring("Atrium halo", new Vector3(0, 7.05f, 2), 2.8f, .075f, cyan, new Vector3(90, 0, 0));
        Ring("Orbit halo", new Vector3(0, 7.3f, 2), 2.25f, .045f, white, new Vector3(90, 0, 28));
        // Curved stepped island / reflecting pool
        for (int i = 0; i < 4; i++)
        {
            var step = Cylinder("Circular pool terrace", new Vector3(-4.4f, -.02f + i * .16f, 1.2f), new Vector3(1, .34f, 1), i % 2 == 0 ? white : pearl);
            step.transform.localScale = new Vector3(8.2f - i * .72f, .24f, 4.4f - i * .43f);
        }
        var pool = Cylinder("Calm shallow water", new Vector3(-4.4f, .73f, 1.2f), new Vector3(1, .06f, 1), aqua); pool.transform.localScale = new Vector3(6.4f, .08f, 3.1f);
        Cube("Floating wayfinding line", new Vector3(7, .025f, 6), new Vector3(.09f, .035f, 17), cyan);
        // Welcome screen
        var panel = Cube("Welcome info screen", new Vector3(7.7f, 3.65f, -4.7f), new Vector3(.16f, 3.7f, 5.2f), screen);
        panel.transform.rotation = Quaternion.Euler(0, -90, 0); panel.AddComponent<AeroInteractable>().title = "LIVING WATER";
        panel.GetComponent<AeroInteractable>().message = "Sunday, 24°  •  Breathe in. Let the light move through you. The reef gallery is open.";
        Cube("Screen glass surround", new Vector3(7.82f, 3.65f, -4.7f), new Vector3(.22f, 4.1f, 5.6f), white).transform.rotation = Quaternion.Euler(0, -90, 0);
        // Seating islands
        for (int i = 0; i < 3; i++)
        {
            float z = 0 + i * 3.2f;
            Cube("Sofa base", new Vector3(3.3f, .5f, z), new Vector3(3.2f, .56f, 2.2f), aqua);
            Cube("Sofa back", new Vector3(3.3f, 1.15f, z + .92f), new Vector3(3.1f, 1.1f, .35f), white);
            for (int c = 0; c < 3; c++) Cube("Soft cushion", new Vector3(2.25f + c * 1.0f, .86f, z - .12f), new Vector3(.85f, .22f, 1.4f), c == 1 ? white : pearl);
        }
        Cube("Glass coffee table", new Vector3(3.1f, .36f, 3.3f), new Vector3(2.6f, .18f, 1.25f), glass);
        Plant(new Vector3(7.9f, .05f, 2.8f), 2.8f);
        Plant(new Vector3(7.9f, .05f, 8.8f), 3.5f);
        // Bright aqua cylindrical planted aquariums
        Aquarium(new Vector3(8.8f, 3.5f, 10.6f), 1.25f, 5.4f);
        Aquarium(new Vector3(-7.6f, 3.1f, 12.5f), 1.1f, 4.9f);
        BuildStaircase();
        InfoPillar(new Vector3(0, 0, -1.3f));
    }
    private static void BuildStaircase()
    {
        // Low, broad floating steps give the rear end a destination without blocking navigation.
        for (int i = 0; i < 11; i++)
        {
            float z = 12.4f + i * .42f;
            float y = .14f + i * .18f;
            Cube("Sculptural floating stair", new Vector3(-2.5f, y, z), new Vector3(4.2f, .22f, .62f), i % 2 == 0 ? white : pearl);
            Cube("Step edge light", new Vector3(-2.5f, y - .1f, z - .28f), new Vector3(3.6f, .035f, .035f), cyan);
        }
        Cube("Upper landing", new Vector3(-2.5f, 2.1f, 17.4f), new Vector3(6f, .3f, 3.1f), white);
        Ring("Rear portal", new Vector3(0, 4.6f, 15.65f), 2.3f, .09f, cyan, Vector3.zero);
    }
    private static void BuildAquariumHall()
    {
        Cube("Gallery floor", new Vector3(0, -.2f, 23), new Vector3(22, .4f, 18), deep);
        Cube("Gallery ceiling", new Vector3(0, 8f, 23), new Vector3(22, .45f, 18), blue);
        Cube("Gallery left wall", new Vector3(-11, 4, 23), new Vector3(.5f, 8, 18), deep);
        Cube("Gallery right wall", new Vector3(11, 4, 23), new Vector3(.5f, 8, 18), blue);
        Cube("Gallery end wall", new Vector3(0, 4, 32), new Vector3(22, 8, .5f), deep);
        for (int i = 0; i < 5; i++)
        {
            float z = 17.5f + i * 3.1f;
            Cube("Immersive ocean screen", new Vector3(-10.7f, 4.1f, z), new Vector3(.1f, 6.8f, 2.8f), i % 2 == 0 ? aqua : blue);
            for (int f = 0; f < 3; f++) Fish(new Vector3(-10.55f, 2.7f + f * .9f, z - .7f + f * .55f), .52f + .1f * f);
            Ring("Ceiling tide ring", new Vector3(0, 7.2f, z), 1.1f + (i % 2) * .35f, .055f, i % 2 == 0 ? cyan : lime, new Vector3(90, 0, 0));
        }
        for (int i = 0; i < 4; i++)
        {
            float z = 19 + i * 3.2f;
            Cube("Blue visitor chair", new Vector3(5.7f, .65f, z), new Vector3(1.7f, .4f, 1.35f), blue);
            Cube("Seat back", new Vector3(5.7f, 1.45f, z + .48f), new Vector3(1.6f, 1.25f, .35f), blue);
            Cube("Green seat inset", new Vector3(5.7f, .88f, z - .02f), new Vector3(1.22f, .14f, 1.05f), green);
            for (int leg = 0; leg < 4; leg++)
            {
                float x = (leg % 2 == 0 ? -1 : 1) * .58f;
                float zz = (leg < 2 ? -.42f : .42f);
                var foot = Cylinder("Polished chair leg", new Vector3(5.7f + x, .25f, z + zz), new Vector3(.045f, .62f, .045f), silver);
                foot.transform.rotation = Quaternion.Euler(0, 0, x * -13);
            }
        }
        Aquarium(new Vector3(8.5f, 3.9f, 20), 1.35f, 6.3f);
        Plant(new Vector3(8.7f, .05f, 26), 2.7f);
        var exhibit = Cube("Reef guide touch screen", new Vector3(8.4f, 3f, 29.5f), new Vector3(.2f, 2.7f, 4.1f), screen);
        exhibit.transform.rotation = Quaternion.Euler(0, -90, 0);
        var interact = exhibit.AddComponent<AeroInteractable>(); interact.title = "THE BLUE PLANET"; interact.message = "70% of our planet is ocean. Move quietly, look closely, and meet the tiny architects of the reef.";
        Cube("Reef guide frame", new Vector3(8.55f, 3f, 29.5f), new Vector3(.25f, 3.1f, 4.5f), white).transform.rotation = Quaternion.Euler(0, -90, 0);
        Cube("End-window glow", new Vector3(0, 4, 31.72f), new Vector3(10, 5.8f, .08f), aqua);
        for (int i = 0; i < 8; i++) Fish(new Vector3(-3.5f + i * 1.0f, 2.3f + (i % 3) * .7f, 31.58f), .55f);
    }
    private static void Aquarium(Vector3 pos, float radius, float height)
    {
        var body = Cylinder("Tall living water column", pos, new Vector3(radius * 2, height, radius * 2), glass);
        body.GetComponent<Collider>().enabled = false;
        Cylinder("Aquarium luminous plinth", new Vector3(pos.x, .13f, pos.z), new Vector3(radius * 2.2f, .26f, radius * 2.2f), white);
        Cylinder("Aquarium crown", new Vector3(pos.x, height + .22f, pos.z), new Vector3(radius * 2.05f, .12f, radius * 2.05f), cyan);
        for (int i = 0; i < 5; i++)
        {
            float a = i * 1.256f;
            Vector3 p = pos + new Vector3(Mathf.Sin(a) * radius * .37f, -height * .38f + i * .31f, Mathf.Cos(a) * radius * .37f);
            Plant(p, 1.7f + .3f * (i % 2));
        }
        for (int i = 0; i < 3; i++) Sphere("Floating air bubble", pos + new Vector3(Mathf.Sin(i * 2.2f) * radius * .5f, (i - 1) * .85f, .1f), Vector3.one * (.19f + i * .09f), glass);
    }
    private static void Plant(Vector3 basePos, float height)
    {
        Cylinder("Glossy planter", basePos + Vector3.up * .2f, new Vector3(.86f, .42f, .86f), white);
        for (int i = 0; i < 7; i++)
        {
            float a = i * 2.399f;
            float h = height * (.55f + .08f * (i % 5));
            Vector3 leafPos = basePos + new Vector3(Mathf.Cos(a) * h * .17f, .42f + h * .52f, Mathf.Sin(a) * h * .17f);
            var leaf = Sphere("Sculpted tropical leaf", leafPos, new Vector3(.24f, h * .68f, .12f), i % 3 == 0 ? lime : green);
            leaf.transform.rotation = Quaternion.Euler(Mathf.Sin(a) * 27f, -a * Mathf.Rad2Deg, Mathf.Cos(a) * 32f);
        }
    }
    private static void Fish(Vector3 pos, float size)
    {
        var body = Sphere("Little reef fish", pos, new Vector3(size, size * .53f, size * .34f), lime);
        var tail = Sphere("Fish tail", pos + new Vector3(-size * .53f, 0, 0), new Vector3(size * .38f, size * .4f, size * .09f), white);
        tail.transform.rotation = Quaternion.Euler(0, 0, 35);
        Sphere("Fish eye", pos + new Vector3(size * .28f, size * .08f, -size * .17f), Vector3.one * size * .075f, deep);
        body.GetComponent<Collider>().enabled = false; tail.GetComponent<Collider>().enabled = false;
    }
    private static void InfoPillar(Vector3 pos)
    {
        Cube("Curved reception desk", new Vector3(-1.9f, .75f, -5.4f), new Vector3(5.8f, 1.5f, 1.25f), blue);
        Cube("Desk pearl countertop", new Vector3(-1.9f, 1.55f, -5.4f), new Vector3(6.1f, .16f, 1.45f), white);
        var terminal = Cube("Reception touch terminal", new Vector3(-2.1f, 2.15f, -5.25f), new Vector3(1.15f, .9f, .16f), screen);
        terminal.transform.rotation = Quaternion.Euler(15, 0, 0);
        terminal.AddComponent<AeroInteractable>().title = "WELCOME TO AERO DREAM";
        terminal.GetComponent<AeroInteractable>().message = "A quiet little place between sky and sea. Wander at your own pace; there is nowhere you need to be.";
        var bezel = Cube("Terminal ceramic rim", new Vector3(-2.1f, 2.15f, -5.37f), new Vector3(1.3f, 1.03f, .09f), white);
        bezel.transform.rotation = Quaternion.Euler(15, 0, 0);
        var welcome = bezel.AddComponent<AeroInteractable>(); welcome.title = "WELCOME TO AERO DREAM";
        welcome.message = "A quiet little place between sky and sea. Wander at your own pace; there is nowhere you need to be.";
    }
    private static void Ring(string name, Vector3 pos, float radius, float thickness, Material mat, Vector3 rotation)
    {
        // A fine, smooth torus mesh rather than a faceted primitive.
        const int major = 72, minor = 8;
        var vertices = new Vector3[(major + 1) * (minor + 1)]; var normals = new Vector3[vertices.Length]; var uv = new Vector2[vertices.Length]; var triangles = new int[major * minor * 6];
        for (int i = 0; i <= major; i++) for (int j = 0; j <= minor; j++)
        {
            float u = i * Mathf.PI * 2 / major, v = j * Mathf.PI * 2 / minor;
            Vector3 n = new Vector3(Mathf.Cos(u) * Mathf.Cos(v), Mathf.Sin(v), Mathf.Sin(u) * Mathf.Cos(v));
            int index = i * (minor + 1) + j; vertices[index] = new Vector3(Mathf.Cos(u) * (radius + thickness * Mathf.Cos(v)), thickness * Mathf.Sin(v), Mathf.Sin(u) * (radius + thickness * Mathf.Cos(v))); normals[index] = n; uv[index] = new Vector2((float)i / major, (float)j / minor);
            if (i < major && j < minor) { int a = index, b = index + minor + 1; int t = (i * minor + j) * 6; triangles[t] = a; triangles[t + 1] = b; triangles[t + 2] = a + 1; triangles[t + 3] = a + 1; triangles[t + 4] = b; triangles[t + 5] = b + 1; }
        }
        var mesh = new Mesh { name = name + " mesh", vertices = vertices, normals = normals, uv = uv, triangles = triangles };
        var go = new GameObject(name); go.transform.position = pos; go.transform.rotation = Quaternion.Euler(rotation); go.AddComponent<MeshFilter>().sharedMesh = mesh; go.AddComponent<MeshRenderer>().sharedMaterial = mat;
    }
    private static void BuildPlayer()
    {
        var player = new GameObject("Wanderer"); player.transform.position = new Vector3(0, .08f, -9.2f);
        var cc = player.AddComponent<CharacterController>(); cc.height = 1.8f; cc.radius = .32f; cc.center = new Vector3(0, .9f, 0); cc.stepOffset = .35f; cc.slopeLimit = 50;
        player.AddComponent<AeroWalkController>();
        var camObject = new GameObject("Player camera"); camObject.transform.SetParent(player.transform); camObject.transform.localPosition = new Vector3(0, 1.62f, 0);
        var cam = camObject.AddComponent<Camera>(); cam.fieldOfView = 76; cam.nearClipPlane = .05f; cam.farClipPlane = 100; cam.clearFlags = CameraClearFlags.Skybox;
        camObject.AddComponent<AudioListener>(); camObject.AddComponent<AeroHUD>();
    }
}
